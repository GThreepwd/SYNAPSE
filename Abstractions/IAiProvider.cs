using SYNAPSE.Models;

namespace SYNAPSE.Abstractions;

public interface IAiProvider
{
  string Name { get; }

  Task<AiResponse> GenerateAsync(string systemPrompt, IReadOnlyList<AiMessage> messages, CancellationToken cancellationToken = default);
}
