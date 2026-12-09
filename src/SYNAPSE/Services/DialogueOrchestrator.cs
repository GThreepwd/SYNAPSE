using System.Diagnostics;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using SYNAPSE.Abstractions;
using SYNAPSE.Configuration;
using SYNAPSE.Models;

namespace SYNAPSE.Services;

public sealed class DialogueOrchestrator
{
  private readonly IAiProvider _openAi;
  private readonly IAiProvider _gemini;

  private readonly PromptLoader _promptLoader;
  private readonly DialogueSessionWriter _sessionWriter;
  private readonly DialogueOptions _options;

  private readonly ILogger<DialogueOrchestrator> _logger;

  public event Action<DialogueEntry>? MessageReceived;

  public DialogueOrchestrator(
    [FromKeyedServices(AiProviderNames.OpenAI)] IAiProvider openAi,
    [FromKeyedServices(AiProviderNames.Gemini)] IAiProvider gemini,
    PromptLoader promptLoader,
    DialogueSessionWriter sessionWriter,
    IOptions<DialogueOptions> options,
    ILogger<DialogueOrchestrator> logger)
  {
    _openAi = openAi;
    _gemini = gemini;

    _promptLoader = promptLoader;
    _sessionWriter = sessionWriter;
    _options = options.Value;
    _logger = logger;
  }

  public async Task<DialogueSession> RunAsync(CancellationToken cancellationToken = default)
  {
    var participants = await CreateParticipantsAsync(cancellationToken);

    var initialMessage = await _promptLoader.LoadAsync("InitialMessage.md", cancellationToken);

    var session = new DialogueSession
    {
      InitialProvider = participants[0].Name,
      InitialMessage = initialMessage,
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
      await _sessionWriter.SaveAsync(session, cancellationToken);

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

        var entry = await GenerateEntryAsync(participant, session, round, incomingMessage, cancellationToken);

        session.Entries.Add(entry);

        incomingMessage = entry.Content;

        // Persist the response even if cancellation
        // was requested while receiving the result.
        await _sessionWriter.SaveAsync(session, CancellationToken.None);

        MessageReceived?.Invoke(entry);

        _logger.LogInformation(
          "Session {SessionId}: Messages={Messages}, " +
          "TotalTokens={TotalTokens}",
          session.Id,
          session.MessageCount,
          session.TotalTokens);

        // Stop before sending another API request.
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

      await _sessionWriter.SaveAsync(session, CancellationToken.None);

      _logger.LogInformation("Dialogue session finished: {Status}", session.Status);
    }

    return session;
  }

  private async Task<DialogueParticipant[]> CreateParticipantsAsync(CancellationToken cancellationToken)
  {
    cancellationToken.ThrowIfCancellationRequested();

    var openAiPrompt = await _promptLoader.LoadCombinedAsync("Research.md", "OpenAI.md");
    var geminiPrompt = await _promptLoader.LoadCombinedAsync("Research.md", "Gemini.md");

    var openAi = new DialogueParticipant(_openAi, openAiPrompt);
    var gemini = new DialogueParticipant(_gemini, geminiPrompt);

    return _options.InitialProvider switch
    {
      AiProviderNames.OpenAI => new[] { openAi, gemini },
      AiProviderNames.Gemini => new[] { gemini, openAi },
      _ => throw new InvalidOperationException($"Unknown initial provider: {_options.InitialProvider}")
    };
  }

  private async Task<DialogueEntry> GenerateEntryAsync(DialogueParticipant participant, DialogueSession session, int round, string incomingMessage, CancellationToken cancellationToken)
  {
    participant.History.Add(new AiMessage(AiRole.User, incomingMessage));

    var stopwatch = Stopwatch.StartNew();

    var response = await participant.Provider.GenerateAsync(participant.SystemPrompt, participant.History, cancellationToken);

    stopwatch.Stop();

    participant.History.Add(new AiMessage(AiRole.Assistant, response.Content));

    return new DialogueEntry(
      Sequence: session.MessageCount + 1,
      Round: round,
      Timestamp: DateTimeOffset.UtcNow,
      Provider: participant.Name,
      Model: response.Model,
      Content: response.Content,
      InputTokens: response.InputTokens,
      OutputTokens: response.OutputTokens,
      DurationSeconds: stopwatch.Elapsed.TotalSeconds);
  }
}
