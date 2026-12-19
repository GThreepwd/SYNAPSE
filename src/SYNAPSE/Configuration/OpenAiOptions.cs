namespace SYNAPSE.Configuration;

public sealed class OpenAiOptions
{
  public const string SectionName = "OpenAI";

  public string ApiKey { get; set; } = string.Empty;

  public string Model { get; set; } = "gpt-5.4-mini";

  public int MaxOutputTokens { get; set; } = 4096;

  /// <summary>Optionale Denktiefe für die Responses API. Leer verwendet den Modellstandard.</summary>
  public string? ReasoningEffort { get; set; }

  public int TimeoutSeconds { get; set; } = 180;
}
