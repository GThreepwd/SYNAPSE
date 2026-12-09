namespace SYNAPSE.Configuration;

public sealed class GeminiOptions
{
  public const string SectionName = "Gemini";

  public string ApiKey { get; set; } = string.Empty;

  public string Model { get; set; } = "gemini-3.8-flash";

  public int MaxOutputTokens { get; set; } = 4096;

  public int TimeoutSeconds { get; set; } = 180;
}
