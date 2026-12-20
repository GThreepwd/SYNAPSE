using SYNAPSE.Models.Projects;

namespace SYNAPSE.Services.Workspaces;

/// <summary>
/// Einmal pro Anwendung registrieren. In WinForms vom UI-Thread aufrufen.
/// Änderungen über den Manager ausführen. Ereignisse laufen im aufrufenden Kontext.
/// Während einer Operation (inklusive Ereignissen) sind weitere Schreibzugriffe gesperrt.
/// IsDirty erfasst die .synws, keine Projektinhalte oder offenen Editor-Tabs.
/// </summary>
public sealed class WorkspaceManager
{
  private readonly WorkspaceService _service;
  private int _busy;
  private Snapshot? _saved;

  public event EventHandler? WorkspaceOpened;
  public event EventHandler? WorkspaceClosed;
  public event EventHandler? WorkspaceSaved;
  public event EventHandler? WorkspaceChanged;
  public event EventHandler? ActiveProjectChanged;
  public event EventHandler<WorkspaceProjectEventArgs>? ProjectAdded;
  public event EventHandler<WorkspaceProjectEventArgs>? ProjectRemoved;
  public event EventHandler<WorkspaceProjectEventArgs>? ProjectRelinked;

  public WorkspaceManager(WorkspaceService service)
  {
    _service = service ?? throw new ArgumentNullException(nameof(service));
  }

  public WorkspaceDocument? CurrentWorkspace { get; private set; }

  public SynapseProject? ActiveProject => CurrentWorkspace?.ActiveProject;

  public Guid? ActiveProjectId => CurrentWorkspace?.ActiveProjectId;

  public string? WorkspaceFilePath => CurrentWorkspace?.FilePath;

  public bool IsOpen => CurrentWorkspace != null;

  public bool IsBusy => Volatile.Read(ref _busy) != 0;

  public bool IsDirty => CurrentWorkspace is { } doc && _saved?.Matches(doc) != true;

  public Task<WorkspaceDocument> CreateWorkspaceAsync(string filePath, string name, CancellationToken cancellationToken = default, bool discardChanges = false)
  {
    return SwitchAsync(() => _service.CreateAsync(filePath, name, cancellationToken), discardChanges, cancellationToken);
  }

  public Task<WorkspaceDocument> OpenWorkspaceAsync(string filePath, CancellationToken cancellationToken = default, bool discardChanges = false)
  {
    return SwitchAsync(() => _service.LoadAsync(filePath, cancellationToken), discardChanges, cancellationToken);
  }

  /// <summary>Eine unveränderte Einzelprojekt-Mappe lässt sich ohne Speichern schliessen.</summary>
  public Task<WorkspaceDocument> OpenProjectAsync(string projectPath, CancellationToken cancellationToken = default, bool discardChanges = false)
  {
    return SwitchAsync(() => _service.OpenProjectAsync(projectPath, cancellationToken), discardChanges, cancellationToken);
  }

  private async Task<WorkspaceDocument> SwitchAsync(Func<Task<WorkspaceDocument>> load, bool discardChanges, CancellationToken token)
  {
    using var operation = Enter();

    token.ThrowIfCancellationRequested();

    CheckUnsaved(discardChanges);

    // Erst nach erfolgreichem Laden wechseln. Eine fehlerhafte Datei lässt die alte Mappe intakt.
    var next = await load();

    ReplaceWorkspace(next);

    return next;
  }

  public void CloseWorkspace(bool discardChanges = false)
  {
    using var operation = Enter();

    if(!IsOpen)
      return;

    CheckUnsaved(discardChanges);

    ReplaceWorkspace(null);
  }

  private void CheckUnsaved(bool discardChanges)
  {
    if(!discardChanges && IsDirty)
      throw new InvalidOperationException("Bitte die Projektmappe zuerst speichern oder Änderungen ausdrücklich verwerfen.");
  }

  private void ReplaceWorkspace(WorkspaceDocument? next)
  {
    var previous = CurrentWorkspace;

    var active = Selection();

    CurrentWorkspace = next;

    _saved = next == null ? null : new Snapshot(next);

    // Alle Benachrichtigungen sehen bereits den endgültigen Zustand.
    if(previous != null)
      WorkspaceClosed?.Invoke(this, EventArgs.Empty);

    if(next != null)
      WorkspaceOpened?.Invoke(this, EventArgs.Empty);

    NotifyChange(active);
  }

  public Task SaveWorkspaceAsync(CancellationToken cancellationToken = default) =>
    SaveAsync(null, cancellationToken);

  public Task SaveWorkspaceAsAsync(string filePath, CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

    return SaveAsync(filePath, cancellationToken);
  }

  private async Task SaveAsync(string? filePath, CancellationToken token)
  {
    using var operation = Enter();

    token.ThrowIfCancellationRequested();

    var doc = RequireWorkspace();

    var snapshot = new Snapshot(doc);

    if(filePath == null)
      await _service.SaveAsync(doc, token);
    else
      await _service.SaveAsAsync(filePath, doc, token);

    _saved = snapshot;

    WorkspaceSaved?.Invoke(this, EventArgs.Empty);

    WorkspaceChanged?.Invoke(this, EventArgs.Empty);
  }

  public void RenameWorkspace(string name)
  {
    using var operation = Enter();

    ArgumentException.ThrowIfNullOrWhiteSpace(name);

    var doc = RequireWorkspace();

    if(doc.Name == name)
      return;

    doc.Name = name;

    WorkspaceChanged?.Invoke(this, EventArgs.Empty);
  }

  public async Task<SynapseProject> AddProjectAsync(string projectPath, CancellationToken cancellationToken = default)
  {
    using var operation = Enter();

    var doc = RequireWorkspace();
    var active = Selection();
    var project = await _service.AddProjectAsync(doc, projectPath, cancellationToken);

    ProjectAdded?.Invoke(this, new WorkspaceProjectEventArgs(doc.Projects[^1]));

    NotifyChange(active);

    return project;
  }

  public async Task<SynapseProject> RelinkProjectAsync(Guid projectId, string projectPath, CancellationToken cancellationToken = default)
  {
    using var operation = Enter();

    var doc = RequireWorkspace();
    var active = Selection();
    var project = await _service.RelinkProjectAsync(doc, projectId, projectPath, cancellationToken);
    var entry = doc.Projects.Single(p => p.ProjectId == projectId);

    ProjectRelinked?.Invoke(this, new WorkspaceProjectEventArgs(entry));

    NotifyChange(active);

    return project;
  }

  public bool RemoveProject(Guid projectId)
  {
    using var operation = Enter();

    var doc = RequireWorkspace();

    var entry = doc.Projects.FirstOrDefault(p => p.ProjectId == projectId);

    if(entry == null)
      return false;

    var active = Selection();

    doc.RemoveProject(projectId);

    ProjectRemoved?.Invoke(this, new WorkspaceProjectEventArgs(entry));

    NotifyChange(active);

    return true;
  }

  public void SetActiveProject(Guid projectId)
  {
    using var operation = Enter();

    var doc = RequireWorkspace();

    var active = Selection();

    doc.SetActiveProject(projectId);

    if(active != Selection())
      NotifyChange(active);
  }

  private WorkspaceDocument RequireWorkspace() => CurrentWorkspace ?? throw new InvalidOperationException("Keine Projektmappe geöffnet.");

  // Auch eine neu geladene Instanz mit derselben ID muss die Oberfläche aktualisieren.
  private (Guid? Id, SynapseProject? Project) Selection() => (ActiveProjectId, ActiveProject);

  private void NotifyChange((Guid? Id, SynapseProject? Project) before)
  {
    if(before != Selection())
      ActiveProjectChanged?.Invoke(this, EventArgs.Empty);

    WorkspaceChanged?.Invoke(this, EventArgs.Empty);
  }

  private Operation Enter()
  {
    if(Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
      throw new InvalidOperationException("Eine Aktion für die Projektmappe läuft bereits.");

    return new Operation(this);
  }

  private readonly struct Operation(WorkspaceManager owner) : IDisposable
  {
    public void Dispose() => Volatile.Write(ref owner._busy, 0);
  }

  // Nur gespeicherte Merkmale vergleichen. Zurückgenommene Änderungen zählen nicht.
  private sealed class Snapshot(WorkspaceDocument document)
  {
    private readonly string _name = document.Name;
    private readonly Guid? _active = document.ActiveProjectId;
    private readonly (Guid ProjectId, string FullPath)[] _paths = document.Projects.Select(p => (p.ProjectId, p.FullPath)).ToArray();

    public bool Matches(WorkspaceDocument doc)
    {
      if(_name != doc.Name || _active != doc.ActiveProjectId || _paths.Length != doc.Projects.Count)
        return false;

      for(int i = 0; i < _paths.Length; i++)
      {
        var entry = doc.Projects[i];

        if(_paths[i] != (entry.ProjectId, entry.FullPath))
          return false;
      }

      return true;
    }
  }
}

public sealed class WorkspaceProjectEventArgs(WorkspaceProject entry) : EventArgs
{
  public WorkspaceProject Entry { get; } = entry;
}
