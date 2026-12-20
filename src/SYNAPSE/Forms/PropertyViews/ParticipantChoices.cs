using SYNAPSE.Models.Projects;

namespace SYNAPSE.Forms.PropertyViews;

internal static class ParticipantChoices
{
  internal static string[] Providers(SynapseProject project) =>
    new[] { "OpenAI", "Gemini" }.Concat(project.Participants.Select(p => p.Provider))
      .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

  internal static string[] Models(SynapseProject project, string provider) =>
    project.Participants.Where(p => string.Equals(provider, p.Provider, StringComparison.OrdinalIgnoreCase)
      && !string.IsNullOrWhiteSpace(p.Model)).Select(p => p.Model!).Distinct().ToArray();
}
