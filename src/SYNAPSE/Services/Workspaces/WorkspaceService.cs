using SYNAPSE.Models.Projects;
using SYNAPSE.Services.Persistence;
using SYNAPSE.Services.Projects;

namespace SYNAPSE.Services.Workspaces;

/// <summary>
/// Zustandsloser Service für .synws. Änderungen pro Dokument nacheinander ausführen.
/// Projektinhalte werden separat über ProjectService gespeichert.
/// </summary>
public sealed class WorkspaceService
{
  private readonly JsonFileService _json;
  private readonly ProjectService _projects;

  public WorkspaceService(JsonFileService json, ProjectService projects)
  {
    _json = json ?? throw new ArgumentNullException(nameof(json));
    _projects = projects ?? throw new ArgumentNullException(nameof(projects));
  }

  public async Task<WorkspaceDocument> CreateAsync(string filePath, string name, CancellationToken cancellationToken = default)
  {
    var document = new WorkspaceDocument(new SynapseWorkspace { Name = name }, null);

    await SaveAsAsync(filePath, document, cancellationToken).ConfigureAwait(false);

    return document;
  }

  /// <summary>Öffnet ein einzelnes Projekt in einer ungespeicherten Mappe.</summary>
  public async Task<WorkspaceDocument> OpenProjectAsync(string projectPath, CancellationToken cancellationToken = default)
  {
    var entry = await ReadProjectAsync(projectPath, cancellationToken).ConfigureAwait(false);

    var document = new WorkspaceDocument(new SynapseWorkspace { Name = entry.Project!.Name }, null);

    document.Add(entry);

    return document;
  }

  public async Task<WorkspaceDocument> LoadAsync(string filePath, CancellationToken cancellationToken = default)
  {
    var target = WorkspacePath(filePath);
    var model = await ReadModelAsync(target, cancellationToken).ConfigureAwait(false);
    var document = new WorkspaceDocument(model, target);

    foreach(var reference in model.Projects)
    {
      cancellationToken.ThrowIfCancellationRequested();

      var path = Resolve(target, reference.Path);

      var entry = await LoadEntryAsync(reference.ProjectId, path, cancellationToken).ConfigureAwait(false);

      document.Add(entry);
    }

    return document;
  }

  private async Task<WorkspaceProject> LoadEntryAsync(Guid id, string path, CancellationToken token)
  {
    try
    {
      var project = await _projects.LoadAsync(path, token).ConfigureAwait(false);

      if(project.Id != id)
        return new(id, path, null, WorkspaceProjectStatus.IdMismatch, $"Erwartete Projekt-ID {id}, gefunden {project.Id}.");

      return new(id, path, project, WorkspaceProjectStatus.Loaded);
    }
    catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or NotSupportedException)
    {
      var status = ex switch
      {
        FileNotFoundException or DirectoryNotFoundException => WorkspaceProjectStatus.Missing,
        InvalidDataException or ArgumentException or NotSupportedException => WorkspaceProjectStatus.Invalid,
        _ => WorkspaceProjectStatus.Unavailable
      };

      return new(id, path, null, status, ex.Message);
    }
  }

  /// <summary>Der ausgewählte Dateipfad bezieht sich wie im Dateidialog auf das Dateisystem.</summary>
  public async Task<SynapseProject> AddProjectAsync(WorkspaceDocument document, string projectPath, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(document);

    var entry = await ReadProjectAsync(projectPath, cancellationToken).ConfigureAwait(false);

    document.Add(entry);

    return entry.Project!;
  }

  /// <summary>Ändert den Pfad erst, wenn die Datei lesbar ist und die erwartete ID enthält.</summary>
  public async Task<SynapseProject> RelinkProjectAsync(WorkspaceDocument document, Guid projectId, string projectPath, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(document);

    var entry = await ReadProjectAsync(projectPath, cancellationToken).ConfigureAwait(false);

    if(entry.ProjectId != projectId)
      throw new InvalidDataException("Die gewählte Projektdatei hat eine andere ID.");

    document.Replace(entry);

    return entry.Project!;
  }

  private async Task<WorkspaceProject> ReadProjectAsync(string path, CancellationToken token)
  {
    var fullPath = Path.GetFullPath(path);

    var project = await _projects.LoadAsync(fullPath, token).ConfigureAwait(false);

    return new(project.Id, fullPath, project, WorkspaceProjectStatus.Loaded);
  }

  public async Task SaveAsync(WorkspaceDocument document, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(document);

    var target = document.FilePath ?? throw new InvalidOperationException("Zuerst SaveAsAsync verwenden.");
    var model = BuildModel(document, target);
    var existing = await ReadModelAsync(target, cancellationToken).ConfigureAwait(false);

    if(existing.Id != model.Id)
      throw new InvalidDataException("Die Zieldatei gehört zu einer anderen Projektmappe.");

    await _json.SaveAsync(target, model, cancellationToken).ConfigureAwait(false);
  }

  /// <summary>Behält die Mappen-ID bei und berechnet alle Projektpfade vom neuen Ordner aus.</summary>
  public async Task SaveAsAsync(string filePath, WorkspaceDocument document, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(document);

    cancellationToken.ThrowIfCancellationRequested();

    var target = WorkspacePath(filePath);
    var model = BuildModel(document, target);
    var temp = Path.Combine(Path.GetDirectoryName(target)!, $".{Guid.NewGuid():N}.tmp");

    await _json.SaveAsync(temp, model, cancellationToken).ConfigureAwait(false);

    try
    {
      cancellationToken.ThrowIfCancellationRequested();

      File.Move(temp, target, overwrite: false);

      document.FilePath = target;
    }
    catch
    {
      try
      {
        File.Delete(temp);
      }
      catch(IOException) { }
      catch(UnauthorizedAccessException) { }

      throw;
    }
  }

  private static SynapseWorkspace BuildModel(WorkspaceDocument document, string target)
  {
    var root = Path.GetDirectoryName(target)!;

    var model = new SynapseWorkspace
    {
      Id = document.Id,
      Name = document.Name,
      ActiveProjectId = document.ActiveProjectId
    };

    foreach(var entry in document.Projects)
    {
      var path = Path.GetRelativePath(root, entry.FullPath).Replace(Path.DirectorySeparatorChar, '/');

      model.Projects.Add(new ProjectReference(entry.ProjectId, path));
    }

    Validate(model, target);

    return model;
  }

  private async Task<SynapseWorkspace> ReadModelAsync(string target, CancellationToken token)
  {
    var model = await _json.LoadAsync<SynapseWorkspace>(target, token).ConfigureAwait(false);

    Validate(model, target);

    return model;
  }

  private static void Validate(SynapseWorkspace model, string target)
  {
    model.Validate();

    var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    foreach(var reference in model.Projects)
      if(!paths.Add(Resolve(target, reference.Path)))
        throw new InvalidDataException($"Doppelter Projektpfad «{reference.Path}».");
  }

  private static string WorkspacePath(string path)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(path);

    var full = Path.GetFullPath(path);

    if(!string.Equals(Path.GetExtension(full), ".synws", StringComparison.OrdinalIgnoreCase)
      || string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(full)))
      throw new ArgumentException("Eine Datei mit der Endung .synws ist erforderlich.", nameof(path));

    return full;
  }

  private static string Resolve(string target, string storedPath)
  {
    var path = storedPath.Replace('\\', '/');

    if((Path.IsPathRooted(path) && !Path.IsPathFullyQualified(path))
      || path[Path.GetPathRoot(path)!.Length..].IndexOfAny([':', '*', '?', '"', '<', '>', '|', '\0']) >= 0
      || !string.Equals(Path.GetExtension(path), ".synproj", StringComparison.OrdinalIgnoreCase)
      || string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(path)))
      throw new InvalidDataException($"Ungültiger Projektverweis «{storedPath}».");

    return Path.GetFullPath(path, Path.GetDirectoryName(target)!);
  }
}
