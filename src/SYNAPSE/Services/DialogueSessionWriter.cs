using System.Text;
using System.Text.Json;

using Microsoft.Extensions.Options;

using SYNAPSE.Configuration;
using SYNAPSE.Models;

namespace SYNAPSE.Services;

public sealed class DialogueSessionWriter
{
  private readonly DialogueOptions _options;

  private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

  public DialogueSessionWriter(IOptions<DialogueOptions> options)
  {
    _options = options.Value;
  }

  public string GetSessionDirectory(DialogueSession session)
  {
    return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, _options.OutputDirectory, session.Id));
  }

  public async Task SaveAsync(DialogueSession session, CancellationToken cancellationToken = default)
  {
    if(!_options.SaveTranscript)
      return;

    var directory = GetSessionDirectory(session);

    Directory.CreateDirectory(directory);

    var json = JsonSerializer.Serialize(session, JsonOptions);

    await WriteFileAsync(Path.Combine(directory, "dialogue.json"), json, cancellationToken);

    var markdown = BuildMarkdown(session);

    await WriteFileAsync(Path.Combine(directory, "dialogue.md"), markdown, cancellationToken);
  }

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

  private static string BuildMarkdown(DialogueSession session)
  {
    var builder = new StringBuilder();

    builder.AppendLine("# SYNAPSE – Forschungsdialog");
    builder.AppendLine();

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
