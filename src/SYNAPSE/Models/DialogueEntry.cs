namespace SYNAPSE.Models;

public sealed record DialogueEntry(
  int Sequence,
  int Round,
  DateTimeOffset Timestamp,
  string Provider,
  string Model,
  string Content,
  int? InputTokens,
  int? OutputTokens,
  double DurationSeconds)
{
  public int? TotalTokens => InputTokens + OutputTokens;
}
