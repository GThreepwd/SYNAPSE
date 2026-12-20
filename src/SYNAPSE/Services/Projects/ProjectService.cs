using SYNAPSE.Models.Projects;
using SYNAPSE.Services.Persistence;

namespace SYNAPSE.Services.Projects;

/// <summary>Verwaltet einzelne SYNAPSE-Projekte unabhängig von Workspace und Oberfläche.</summary>
public sealed class ProjectService
{
  private readonly JsonFileService _json;

  public ProjectService(JsonFileService json)
  {
    _json = json ?? throw new ArgumentNullException(nameof(json));
  }

  /// <summary>
  /// Legt die Verzeichnisse und fehlende Textdateien an. Vorhandene Inhalte bleiben erhalten.
  /// Die Projektdatei entsteht zuletzt. Bei Abbruch können bereits angelegte Ordner und
  /// leere Textdateien bestehen bleiben.
  /// </summary>
  public async Task<SynapseProject> CreateAsync(string filePath, SynapseProject project, CancellationToken cancellationToken = default)
  {
    cancellationToken.ThrowIfCancellationRequested();

    var target = GetProjectPath(filePath);

    EnsureNew(target);

    var layout = CheckLayout(target, project);

    foreach(var directory in layout.Directories)
    {
      cancellationToken.ThrowIfCancellationRequested();

      Directory.CreateDirectory(directory);
    }

    foreach(var file in layout.Files)
    {
      cancellationToken.ThrowIfCancellationRequested();

      if(File.Exists(file)) continue;

      try
      {
        using var empty = File.Open(file, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
      }
      catch(IOException) when(File.Exists(file))
      {
        // Inzwischen hat ein anderer Vorgang die Datei erstellt.
      }
    }

    await WriteNewAsync(target, project, cancellationToken).ConfigureAwait(false);

    return project;
  }

  /// <summary>Prüft das Modell und seine Pfade, ohne fehlende Dateien zu erzeugen.</summary>
  public async Task<SynapseProject> LoadAsync(string filePath, CancellationToken cancellationToken = default)
  {
    var target = GetProjectPath(filePath);

    var project = await _json.LoadAsync<SynapseProject>(target, cancellationToken).ConfigureAwait(false);

    CheckLayout(target, project);

    return project;
  }

  /// <summary>Aktualisiert nur eine vorhandene, lesbare Projektdatei mit derselben ID.</summary>
  public async Task SaveAsync(string filePath, SynapseProject project, CancellationToken cancellationToken = default)
  {
    cancellationToken.ThrowIfCancellationRequested();

    var target = GetProjectPath(filePath);

    CheckLayout(target, project);

    var existing = await LoadAsync(target, cancellationToken).ConfigureAwait(false);

    if(existing.Id != project.Id)
      throw new InvalidDataException($"Die Datei «{target}» gehört zu einem anderen Projekt.");

    await _json.SaveAsync(target, project, cancellationToken).ConfigureAwait(false);
  }

  /// <summary>
  /// Speichert nur die Projektdefinition unter einem neuen Pfad. ID und relative Pfade
  /// bleiben gleich. Bei Ordnerwechsel beziehen sie sich auf den neuen Ordner.
  /// Dokumente, Sitzungen und Ergebnisse werden nicht kopiert.
  /// </summary>
  public async Task SaveAsAsync(string filePath, SynapseProject project, CancellationToken cancellationToken = default)
  {
    cancellationToken.ThrowIfCancellationRequested();

    var target = GetProjectPath(filePath);

    EnsureNew(target);

    CheckLayout(target, project);

    await WriteNewAsync(target, project, cancellationToken).ConfigureAwait(false);
  }

  private async Task WriteNewAsync(string target, SynapseProject project, CancellationToken token)
  {
    // JsonFileService ersetzt sein Ziel. Daher erst unter einem eigenen Namen schreiben.
    var temp = Path.Combine(Path.GetDirectoryName(target)!, $".{Guid.NewGuid():N}.tmp");

    await _json.SaveAsync(temp, project, token).ConfigureAwait(false);

    try
    {
      token.ThrowIfCancellationRequested();

      File.Move(temp, target, overwrite: false);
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

  private static string GetProjectPath(string filePath)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

    var path = Path.GetFullPath(filePath);

    if(!string.Equals(Path.GetExtension(path), ".synproj", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(path)))
      throw new ArgumentException("Eine Projektdatei mit Endung .synproj ist erforderlich.", nameof(filePath));

    return path;
  }

  private static void EnsureNew(string target)
  {
    if(Path.Exists(target))
      throw new IOException($"Der Pfad «{target}» ist bereits belegt.");
  }

  // Alle Pfade vor dem ersten Schreibzugriff prüfen. Die Modelle bleiben unverändert.
  private static (HashSet<string> Directories, HashSet<string> Files) CheckLayout(string target, SynapseProject project)
  {
    ArgumentNullException.ThrowIfNull(project);

    project.Validate();

    var root = Path.GetDirectoryName(target)!;
    var comparer = StringComparer.OrdinalIgnoreCase;
    var directories = new HashSet<string>(comparer);
    var files = new HashSet<string>(comparer);

    string Resolve(string relative, bool isDirectory)
    {
      var parts = relative.Replace('\\', '/').Split('/');
      var path = root;

      for(int i = 0; i < parts.Length; i++)
      {
        var part = parts[i];

        if(part.EndsWith('.') || part.EndsWith(' ') || part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
          || part.IndexOfAny(['<', '>', '"', '|', '?', '*']) >= 0)
          throw new InvalidDataException($"Ungültiger Projektpfad «{relative}».");

        path = Path.Combine(path, part);

        if(comparer.Equals(path, target))
          throw new InvalidDataException($"«{relative}» kollidiert mit der Projektdatei.");

        if(Path.Exists(path) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
          throw new InvalidDataException($"Verknüpfung im Projektpfad «{relative}».");

        if(isDirectory || i < parts.Length - 1)
        {
          if(File.Exists(path) || files.Contains(path))
            throw new InvalidDataException($"«{path}» ist als Datei und Ordner belegt.");

          directories.Add(path);
        }
        else
        {
          if(Directory.Exists(path) || directories.Contains(path))
            throw new InvalidDataException($"«{path}» ist als Ordner und Datei belegt.");

          files.Add(path);
        }
      }

      return path;
    }

    var dirs = project.Directories;

    foreach(var directory in new[] { dirs.Documents, dirs.Sessions, dirs.Results, dirs.Attachments, dirs.Exports })
      Resolve(directory, true);

    var docs = project.Documents;
    var research = Resolve(docs.Research, false);
    var initial = Resolve(docs.InitialMessage, false);

    if(comparer.Equals(research, initial))
      throw new InvalidDataException("Forschungsauftrag und Startnachricht benötigen separate Dateien.");

    if(docs.Instructions != null)
      Resolve(docs.Instructions, false);

    foreach(var participant in project.Participants)
      Resolve(participant.SystemPromptFile, false);

    return (directories, files);
  }
}
