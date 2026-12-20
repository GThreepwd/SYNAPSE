using SYNAPSE.Models.Projects;

namespace SYNAPSE.Services.Workspaces;

/// <summary>Laufzeitdaten. Nur das aus diesen Daten erzeugte SynapseWorkspace wird gespeichert.</summary>
public sealed class WorkspaceDocument
{
  private readonly List<WorkspaceProject> _projects = new();

  public IReadOnlyList<WorkspaceProject> Projects { get; }

  public Guid Id { get; }

  public string Name { get; set; }

  public string? FilePath { get; internal set; }

  public Guid? ActiveProjectId { get; private set; }

  public SynapseProject? ActiveProject => _projects.FirstOrDefault(p => p.ProjectId == ActiveProjectId)?.Project;

  internal WorkspaceDocument(SynapseWorkspace model, string? filePath)
  {
    Id = model.Id;
    Name = model.Name;
    FilePath = filePath;
    ActiveProjectId = model.ActiveProjectId;
    Projects = _projects.AsReadOnly();
  }

  internal void Add(WorkspaceProject entry)
  {
    if(_projects.Any(p => p.ProjectId == entry.ProjectId))
      throw new InvalidDataException("Diese Projekt-ID ist bereits in der Mappe vorhanden.");

    CheckPath(entry);

    _projects.Add(entry);

    ActiveProjectId ??= entry.ProjectId;
  }

  private void CheckPath(WorkspaceProject entry)
  {
    if(_projects.Any(p => p.ProjectId != entry.ProjectId && string.Equals(p.FullPath, entry.FullPath, StringComparison.OrdinalIgnoreCase)))
      throw new InvalidDataException($"Doppelter Projektpfad «{entry.FullPath}».");
  }

  internal void Replace(WorkspaceProject entry)
  {
    int index = _projects.FindIndex(p => p.ProjectId == entry.ProjectId);

    if(index < 0)
      throw new KeyNotFoundException("Unbekannter Projektverweis.");

    CheckPath(entry);

    _projects[index] = entry;
  }

  public void SetActiveProject(Guid projectId)
  {
    if(!_projects.Any(p => p.ProjectId == projectId && p.Project != null))
      throw new InvalidOperationException("Das Projekt ist nicht geladen.");

    ActiveProjectId = projectId;
  }

  /// <summary>Entfernt nur den Verweis. Bevorzugt ein verfügbares Projekt als Nachfolger.</summary>
  public bool RemoveProject(Guid projectId)
  {
    if(_projects.RemoveAll(p => p.ProjectId == projectId) == 0)
      return false;

    if(ActiveProjectId == projectId)
      ActiveProjectId = (_projects.FirstOrDefault(p => p.Project != null) ?? _projects.FirstOrDefault())?.ProjectId;

    return true;
  }
}
