using System.Text.Json;

namespace SYNAPSE.Research.Projects;

/// <summary>Ermittelt und lädt Forschungsprojekte aus lokalen JSON-Dateien.</summary>
public sealed class ResearchProjectLoader
{
  /// <summary>Name der Projektbeschreibung.</summary>
  public const string ManifestFileName = "project.json";

  private static readonly JsonSerializerOptions JsonOptions = new()
  {
    PropertyNameCaseInsensitive = true,
    ReadCommentHandling = JsonCommentHandling.Skip,
    AllowTrailingCommas = true
  };

  private readonly ResearchPathResolver paths;

  /// <summary>Initialisiert den Projektlader.</summary>
  public ResearchProjectLoader(ResearchPathResolver paths)
  {
    this.paths = paths;
  }

  /// <summary>Lädt ein Projekt anhand seiner ID und validiert die Metadaten.</summary>
  /// <remarks>Fehlende Prompt-Dateien verhindern nicht die Nutzung des rechnerischen Labors.</remarks>
  public ResearchProject Load(string projectId)
  {
    var directory = paths.ResolveProjectDirectory(projectId);

    var manifest = Path.Combine(directory, ManifestFileName);

    if(!File.Exists(manifest))
      throw new FileNotFoundException("Projektbeschreibung nicht gefunden.", manifest);

    ResearchProject project;

    try
    {
      project = JsonSerializer.Deserialize<ResearchProject>(File.ReadAllText(manifest), JsonOptions)
        ?? throw new InvalidDataException($"Leere Projektbeschreibung: {manifest}");
    }
    catch(JsonException ex)
    {
      throw new InvalidDataException($"Ungültige Projektbeschreibung: {manifest}", ex);
    }

    ResearchPathResolver.ValidateProjectId(project.Id);

    if(!string.Equals(project.Id, projectId, StringComparison.Ordinal))
      throw new InvalidDataException($"Projekt-ID und Ordnername stimmen nicht überein: {manifest}");

    if(string.IsNullOrWhiteSpace(project.Name) || string.IsNullOrWhiteSpace(project.Version))
      throw new InvalidDataException($"Projektname oder Version fehlt: {manifest}");

    project.ProjectDirectory = directory;

    // Alle konfigurierten Pfade prüfen, noch keine Ordner erstellen.
    _ = project.ResearchPromptPath;
    _ = project.InitialMessagePath;
    _ = project.DialoguePath;
    _ = project.ExperimentPath;
    _ = project.ReportPath;

    return project;
  }

  /// <summary>Lädt alle direkten Unterordner mit einer Projektbeschreibung.</summary>
  /// <remarks>Alte Sitzungsordner ohne project.json werden ignoriert. Fehlerhafte Manifeste werden gemeldet.</remarks>
  public IReadOnlyList<ResearchProject> LoadAll()
  {
    var root = paths.ResolveRootDirectory();

    if(!Directory.Exists(root))
      return Array.Empty<ResearchProject>();

    return Directory.EnumerateDirectories(root)
      .Where(dir => File.Exists(Path.Combine(dir, ManifestFileName)))
      .Select(dir => Load(Path.GetFileName(dir)))
      .OrderBy(project => project.Id, StringComparer.Ordinal)
      .ToArray();
  }

  /// <summary>Prüft, ob die beiden für einen KI-Dialog benötigten Dateien vorhanden sind.</summary>
  public void ValidateDialogueInputs(ResearchProject project)
  {
    ArgumentNullException.ThrowIfNull(project);

    if(!File.Exists(project.ResearchPromptPath))
      throw new FileNotFoundException("Forschungsauftrag nicht gefunden.", project.ResearchPromptPath);

    if(!File.Exists(project.InitialMessagePath))
      throw new FileNotFoundException("Initiale Nachricht nicht gefunden.", project.InitialMessagePath);
  }
}
