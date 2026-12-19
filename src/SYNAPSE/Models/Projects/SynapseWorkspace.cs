using System.Text.Json.Serialization;

namespace SYNAPSE.Models.Projects;

/// <summary>Gespeicherte Projektgruppe (.synws). Das Fensterlayout bleibt in WorkspaceSettings.</summary>
public sealed class SynapseWorkspace
{
  [JsonRequired]
  public int FormatVersion { get; init; } = 1;

  [JsonRequired]
  public Guid Id { get; init; } = Guid.NewGuid();

  public required string Name { get; set; }

  public Guid? ActiveProjectId { get; set; }

  public List<ProjectReference> Projects { get; init; } = new();

  [JsonIgnore]
  public ProjectReference? ActiveProject => Projects.FirstOrDefault(p => p.ProjectId == ActiveProjectId);

  public void Validate()
  {
    if(FormatVersion != 1 || Id == Guid.Empty || string.IsNullOrWhiteSpace(Name))
      throw new InvalidDataException("Ungültiger Workspace oder unbekannte Formatversion.");

    var ids = new HashSet<Guid>();

    if(Projects == null || Projects.Any(p => p == null || p.ProjectId == Guid.Empty || !ids.Add(p.ProjectId) || string.IsNullOrWhiteSpace(p.Path)))
      throw new InvalidDataException("Ungültiger oder doppelter Projektverweis.");

    if(Projects.Count == 0 ? ActiveProjectId.HasValue : ActiveProject == null)
      throw new InvalidDataException("Das aktive Projekt muss zum Workspace gehören.");
  }
}

/// <summary>Pfade sind relativ zur .synws oder bei Bedarf absolut.</summary>
public sealed record ProjectReference(Guid ProjectId, string Path);
