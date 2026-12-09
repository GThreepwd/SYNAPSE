using SYNAPSE.Abstractions;

namespace SYNAPSE.Models;

public sealed class DialogueParticipant
{
  public DialogueParticipant(IAiProvider provider, string systemPrompt)
  {
    Provider = provider;
    SystemPrompt = systemPrompt;
  }

  public IAiProvider Provider { get; }

  public string Name => Provider.Name;

  public string SystemPrompt { get; }

  public List<AiMessage> History { get; } = new();
}
