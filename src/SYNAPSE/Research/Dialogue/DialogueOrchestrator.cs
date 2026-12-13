using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using SYNAPSE.Abstractions;
using SYNAPSE.Configuration;
using SYNAPSE.Models;
using SYNAPSE.Research.Projects;
using SYNAPSE.Research.Reports;

using System.Diagnostics;

namespace SYNAPSE.Research.Dialogue;

/// <summary>Steuert den abwechselnden Forschungsdialog der KI-Teilnehmer.</summary>
public sealed class DialogueOrchestrator
{
  private readonly IAiProvider _openAi;
  private readonly IAiProvider _gemini;

  private readonly ResearchProjectContext _projectContext;
  private readonly PromptLoader _promptLoader;
  private readonly DialogueSessionWriter _sessionWriter;
  private readonly DialogueOptions _options;

  private readonly ILogger<DialogueOrchestrator> _logger;

  /// <summary>Wird nach dem Speichern einer neuen Dialognachricht ausgelöst.</summary>
  public event Action<DialogueEntry>? MessageReceived;

  /// <summary>Initialisiert die Dialogsteuerung mit Providern, Projektkontext und Sitzungsdiensten.</summary>
  public DialogueOrchestrator(
    [FromKeyedServices(AiProviderNames.OpenAI)] IAiProvider openAi,
    [FromKeyedServices(AiProviderNames.Gemini)] IAiProvider gemini,
    ResearchProjectContext projectContext,
    PromptLoader promptLoader,
    DialogueSessionWriter sessionWriter,
    IOptions<DialogueOptions> options,
    ILogger<DialogueOrchestrator> logger)
  {
    _openAi = openAi;
    _gemini = gemini;

    _projectContext = projectContext;
    _promptLoader = promptLoader;
    _sessionWriter = sessionWriter;
    _options = options.Value;
    _logger = logger;
  }

  /// <summary>Startet einen Dialog und bindet alle Ein- und Ausgaben an das zu Beginn gewählte Projekt.</summary>
  public Task<DialogueSession> RunAsync(CancellationToken cancellationToken = default)
    => RunCoreAsync(null, cancellationToken);

  /// <summary>Startet einen Dialog mit einer festen Momentaufnahme ausgewählter Experimentberichte.</summary>
  /// <param name="evidence">Bereits geladene Datengrundlage des aktiven Projekts.</param>
  /// <param name="cancellationToken">Ermöglicht den Abbruch.</param>
  public Task<DialogueSession> RunWithEvidenceAsync(ResearchEvidenceLoader.Evidence evidence, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(evidence);

    return RunCoreAsync(evidence, cancellationToken);
  }

  /// <summary>Führt den Dialog mit oder ohne zusätzliche Messberichte aus.</summary>
  private async Task<DialogueSession> RunCoreAsync(ResearchEvidenceLoader.Evidence? evidence, CancellationToken cancellationToken)
  {
    var project = _projectContext.RequireActiveProject();
    if (evidence != null && (evidence.ProjectId != project.Id ||
        !string.Equals(evidence.ProjectDirectory, project.ProjectDirectory, StringComparison.Ordinal)))
      throw new InvalidOperationException("Die Datengrundlage gehört zu einem anderen Projekt.");
    var participants = await CreateParticipantsAsync(project, cancellationToken);

    var initialMessage = await _promptLoader.LoadInitialMessageAsync(project, cancellationToken);

    var session = new DialogueSession
    {
      InitialProvider = participants[0].Name,
      InitialMessage = evidence == null ? initialMessage : PromptLoader.Combine(initialMessage, evidence.Content),
      MaxRounds = _options.MaxRounds,
      MaxTotalTokens = _options.MaxTotalTokens,

      SystemPrompts = participants.ToDictionary(
        participant => participant.Name,
        participant => participant.SystemPrompt)
    };

    var incomingMessage = initialMessage;

    _logger.LogInformation("Starting dialogue session {SessionId}", session.Id);

    try
    {
      await _sessionWriter.SaveAsync(session, project, cancellationToken);

      var maxMessages = (long)_options.MaxRounds * 2;

      for(long index = 0; index < maxMessages; index++)
      {
        cancellationToken.ThrowIfCancellationRequested();

        if(session.TotalTokens >= _options.MaxTotalTokens)
        {
          session.Status = "Stopped";
          session.StopReason = "Token limit reached.";
          break;
        }

        if(!session.HasCompleteTokenUsage)
        {
          session.Status = "Stopped";
          session.StopReason = "Token usage unavailable.";
          break;
        }

        var participant = participants[(int)(index % participants.Length)];

        var round = session.CompletedRounds + 1;

        // Beide Teilnehmer erhalten die Originaldaten bei ihrer jeweils ersten Anfrage.
        // Danach bleiben die Daten im individuellen Gesprächsverlauf erhalten.
        string request = evidence != null && participant.History.Count == 0
          ? PromptLoader.Combine(incomingMessage, evidence.Content)
          : incomingMessage;
        var (entry, response) = await GenerateEntryAsync(participant, session, round, request, cancellationToken);

        session.Entries.Add(entry);

        if(!response.IsComplete)
        {
          // Teilantwort inklusive Verbrauch sichern, aber nicht an den Partner weitergeben.
          session.Status = "Stopped";
          session.StopReason = $"Incomplete response from {participant.Name}: {response.FinishReason ?? "EMPTY_RESPONSE"}";
          await _sessionWriter.SaveAsync(session, project, CancellationToken.None);
          _logger.LogWarning("Dialogue stopped: {Reason}", session.StopReason);
          break;
        }

        incomingMessage = entry.Content;

        // Antwort auch bei einem zwischenzeitlichen Abbruch speichern.
        await _sessionWriter.SaveAsync(session, project, CancellationToken.None);

        MessageReceived?.Invoke(entry);

        _logger.LogInformation(
          "Session {SessionId}: Messages={Messages}, " +
          "TotalTokens={TotalTokens}",
          session.Id,
          session.MessageCount,
          session.TotalTokens);

        // Vor einer weiteren API-Anfrage die Abbruchbedingungen prüfen.
        if(session.TotalTokens >= _options.MaxTotalTokens)
        {
          session.Status = "Stopped";
          session.StopReason = "Token limit reached.";
          break;
        }

        if(!session.HasCompleteTokenUsage)
        {
          session.Status = "Stopped";
          session.StopReason = "Token usage unavailable.";
          break;
        }

        if(index + 1 < maxMessages && _options.DelayBetweenMessagesSeconds > 0)
          await Task.Delay(TimeSpan.FromSeconds(_options.DelayBetweenMessagesSeconds), cancellationToken);
      }

      if(session.Status == "Running")
      {
        session.Status = "Completed";
        session.StopReason = "Maximum rounds reached.";
      }
    }
    catch(OperationCanceledException) when(cancellationToken.IsCancellationRequested)
    {
      session.Status = "Cancelled";
      session.StopReason = "Cancelled by operator.";

      _logger.LogInformation("Dialogue session cancelled.");
    }
    catch(Exception ex)
    {
      session.Status = "Failed";
      session.StopReason = $"Dialogue error: {ex.GetType().Name}";

      _logger.LogError(ex, "Dialogue session failed.");
    }
    finally
    {
      session.CompletedAt = DateTimeOffset.UtcNow;

      await _sessionWriter.SaveAsync(session, project, CancellationToken.None);

      _logger.LogInformation("Dialogue session finished: {Status}", session.Status);
    }

    return session;
  }

  /// <summary>Erstellt beide Teilnehmer mit demselben Forschungsauftrag und individuellen Rollen-Prompts.</summary>
  private async Task<DialogueParticipant[]> CreateParticipantsAsync(ResearchProject project, CancellationToken cancellationToken)
  {
    cancellationToken.ThrowIfCancellationRequested();

    var research = await _promptLoader.LoadResearchAsync(project, cancellationToken);
    var openAiPrompt = PromptLoader.Combine(research, await _promptLoader.LoadParticipantAsync("OpenAI.md", cancellationToken));
    var geminiPrompt = PromptLoader.Combine(research, await _promptLoader.LoadParticipantAsync("Gemini.md", cancellationToken));

    var openAi = new DialogueParticipant(_openAi, openAiPrompt);
    var gemini = new DialogueParticipant(_gemini, geminiPrompt);

    return _options.InitialProvider switch
    {
      AiProviderNames.OpenAI => new[] { openAi, gemini },
      AiProviderNames.Gemini => new[] { gemini, openAi },
      _ => throw new InvalidOperationException($"Unknown initial provider: {_options.InitialProvider}")
    };
  }

  /// <summary>Sendet eine Anfrage und erfasst Antwort, Laufzeit und Tokenverbrauch.</summary>
  private async Task<(DialogueEntry Entry, AiResponse Response)> GenerateEntryAsync(DialogueParticipant participant, DialogueSession session, int round, string incomingMessage, CancellationToken cancellationToken)
  {
    participant.History.Add(new AiMessage(AiRole.User, incomingMessage));

    var stopwatch = Stopwatch.StartNew();

    var response = await participant.Provider.GenerateAsync(participant.SystemPrompt, participant.History, cancellationToken);

    stopwatch.Stop();

    if(response.IsComplete)
      participant.History.Add(new AiMessage(AiRole.Assistant, response.Content));

    // Bestehendes Entry-Modell beibehalten und Teilantworten ausdrücklich kennzeichnen.
    var content = response.IsComplete ? response.Content :
      $"[UNVOLLSTÄNDIGE ANTWORT: {response.FinishReason ?? "EMPTY_RESPONSE"}]\n\n" + response.Content;

    var entry = new DialogueEntry(
      Sequence: session.MessageCount + 1,
      Round: round,
      Timestamp: DateTimeOffset.UtcNow,
      Provider: participant.Name,
      Model: response.Model,
      Content: content,
      InputTokens: response.InputTokens,
      OutputTokens: response.OutputTokens,
      DurationSeconds: stopwatch.Elapsed.TotalSeconds);

    return (entry, response);
  }
}
