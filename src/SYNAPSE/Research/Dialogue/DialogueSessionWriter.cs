using Microsoft.Extensions.Options;

using SYNAPSE.Configuration;
using SYNAPSE.Models;
using SYNAPSE.Research.Projects;

using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace SYNAPSE.Research.Dialogue;

/// <summary>Speichert Dialogsitzungen als JSON und Markdown im zugehörigen Forschungsprojekt.</summary>
public sealed class DialogueSessionWriter
{
  private readonly DialogueOptions _options;
  private readonly ResearchProjectContext _context;
  private readonly ConditionalWeakTable<DialogueSession, ResearchProject> _projects = new();

  private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

  /// <summary>Initialisiert die Sitzungsablage mit Konfiguration und Projektkontext.</summary>
  public DialogueSessionWriter(IOptions<DialogueOptions> options, ResearchProjectContext context)
  {
    _options = options.Value;
    _context = context;
  }

  /// <summary>Ermittelt den Ausgabeordner einer Sitzung anhand ihrer ursprünglichen Projektbindung.</summary>
  public string GetSessionDirectory(DialogueSession session)
  {
    var project = _projects.GetValue(session, _ => _context.RequireActiveProject());
    return ResearchPathResolver.ResolveWithin(project.DialoguePath, session.Id);
  }

  /// <summary>Speichert eine Sitzung im bereits gebundenen oder aktuell ausgewählten Projekt.</summary>
  public Task SaveAsync(DialogueSession session, CancellationToken cancellationToken = default)
    => SaveAsync(session, _projects.GetValue(session, _ => _context.RequireActiveProject()), cancellationToken);

  /// <summary>Bindet eine Sitzung an ihr ursprüngliches Projekt und speichert den aktuellen Stand.</summary>
  public async Task SaveAsync(DialogueSession session, ResearchProject project, CancellationToken cancellationToken = default)
  {
    var bound = _projects.GetValue(session, _ => project);

    if(!string.Equals(bound.ProjectDirectory, project.ProjectDirectory, StringComparison.Ordinal))
      throw new InvalidOperationException("Die Sitzung ist bereits an ein anderes Projekt gebunden.");

    if(!_options.SaveTranscript)
      return;

    var directory = GetSessionDirectory(session);

    Directory.CreateDirectory(directory);

    var json = JsonSerializer.Serialize(session, JsonOptions);

    await WriteFileAsync(Path.Combine(directory, "dialogue.json"), json, cancellationToken);

    var markdown = BuildMarkdown(session, bound);

    await WriteFileAsync(Path.Combine(directory, "dialogue.md"), markdown, cancellationToken);
  }

  /// <summary>Ersetzt eine Datei erst nach vollständigem Schreiben der temporären Datei.</summary>
  private static async Task WriteFileAsync(string path, string content, CancellationToken cancellationToken)
  {
    var temporaryPath = path + ".tmp";

    try
    {
      await File.WriteAllTextAsync(temporaryPath, content, Encoding.UTF8, cancellationToken);

      File.Move(temporaryPath, path, overwrite: true);
    }
    finally
    {
      if(File.Exists(temporaryPath))
        File.Delete(temporaryPath);
    }
  }

  /// <summary>Erstellt das lesbare Protokoll mit Projektbezug und Sitzungsstatistik.</summary>
  private static string BuildMarkdown(DialogueSession session, ResearchProject project)
  {
    var builder = new StringBuilder();

    builder.AppendLine("# SYNAPSE – Forschungsdialog");
    builder.AppendLine();

    builder.AppendLine($"- Projekt: `{project.Id}` (Version {project.Version})");
    builder.AppendLine($"- Session: `{session.Id}`");
    builder.AppendLine($"- Start: {session.StartedAt:O}");
    builder.AppendLine($"- Status: {session.Status}");

    builder.AppendLine($"- Teilnehmer beginnt: {session.InitialProvider}");
    builder.AppendLine($"- Dialogrunden: {session.CompletedRounds} / {session.MaxRounds}");

    builder.AppendLine($"- Nachrichten: {session.MessageCount}");
    builder.AppendLine($"- Input-Tokens: {session.TotalInputTokens:N0}");
    builder.AppendLine($"- Output-Tokens: {session.TotalOutputTokens:N0}");
    builder.AppendLine($"- Total-Tokens: {session.TotalTokens:N0}");

    builder.AppendLine($"- Dauer: {session.Duration:hh\\:mm\\:ss}");

    if(!session.HasCompleteTokenUsage)
      builder.AppendLine("- Hinweis: Tokeninformationen teilweise unbekannt.");

    if(session.CompletedAt.HasValue)
      builder.AppendLine($"- Ende: {session.CompletedAt.Value:O}");

    if(!string.IsNullOrWhiteSpace(session.StopReason))
      builder.AppendLine($"- Grund: {session.StopReason}");

    builder.AppendLine();
    builder.AppendLine("---");
    builder.AppendLine();
    builder.AppendLine("## Initiale Nachricht");
    builder.AppendLine();
    builder.AppendLine(session.InitialMessage);
    builder.AppendLine();

    foreach(var entry in session.Entries)
    {
      builder.AppendLine("---");
      builder.AppendLine();

      builder.AppendLine($"## Nachricht {entry.Sequence:D3} – {entry.Provider}");

      builder.AppendLine();

      builder.AppendLine(
        $"*Runde {entry.Round} | " +
        $"{entry.Timestamp:O} | " +
        $"{entry.Model} | " +
        $"{entry.DurationSeconds:F2} s | " +
        $"{entry.TotalTokens?.ToString("N0") ?? "?"} Tokens*");

      builder.AppendLine();
      builder.AppendLine(entry.Content);
      builder.AppendLine();
    }

    return builder.ToString();
  }
}
