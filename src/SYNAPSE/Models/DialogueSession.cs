namespace SYNAPSE.Models;

public sealed class DialogueSession
{
  public string Id { get; init; } = $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}";

  public DateTimeOffset StartedAt { get; init; } = DateTimeOffset.UtcNow;

  public DateTimeOffset? CompletedAt { get; set; }

  public string Status { get; set; } = "Running";

  public string? StopReason { get; set; }

  public string InitialProvider { get; init; } = string.Empty;

  public string InitialMessage { get; init; } = string.Empty;

  public int MaxRounds { get; init; }

  public int MaxTotalTokens { get; init; }

  public Dictionary<string, string> SystemPrompts { get; init; } = new();

  public List<DialogueEntry> Entries { get; } = new();

  public long TotalInputTokens => Entries.Sum(entry => (long)(entry.InputTokens ?? 0));

  public long TotalOutputTokens => Entries.Sum(entry => (long)(entry.OutputTokens ?? 0));

  public long TotalTokens => TotalInputTokens + TotalOutputTokens;

  public bool HasCompleteTokenUsage => Entries.All(entry => entry.TotalTokens.HasValue);

  public int MessageCount => Entries.Count;

  public int CompletedRounds => MessageCount / 2;

  public TimeSpan Duration => (CompletedAt ?? DateTimeOffset.UtcNow) - StartedAt;
}
