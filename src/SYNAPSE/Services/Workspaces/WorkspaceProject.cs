using SYNAPSE.Models.Projects;

namespace SYNAPSE.Services.Workspaces;

/// <summary>Ein Eintrag im Explorer. Bei Fehlern bleibt die erwartete ID erhalten.</summary>
public sealed record WorkspaceProject(Guid ProjectId, string FullPath, SynapseProject? Project, WorkspaceProjectStatus Status, string? Error = null);
