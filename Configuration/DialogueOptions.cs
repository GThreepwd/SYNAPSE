namespace SYNAPSE.Configuration;

public sealed class DialogueOptions
{
  public const string SectionName = "Dialogue";

  public int MaxRounds { get; set; } = 5;

  public int DelayBetweenMessagesSeconds { get; set; } = 6;

  public string InitialProvider { get; set; } = "OpenAI";

  public int MaxTotalTokens { get; set; } = 50000;

  public bool SaveTranscript { get; set; } = true;

  public string OutputDirectory { get; set; } = "Sessions";
}
