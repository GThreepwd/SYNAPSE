namespace SYNAPSE.Models;

public sealed record AiResponse(
    string Content,
    string Model,
    int? InputTokens = null,
    int? OutputTokens = null
  )
{
  public int? TotalTokens => InputTokens + OutputTokens;
}
