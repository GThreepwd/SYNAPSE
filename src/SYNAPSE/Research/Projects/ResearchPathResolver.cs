using Microsoft.Extensions.Options;

using SYNAPSE.Configuration;

namespace SYNAPSE.Research.Projects;

/// <summary>Löst zentrale Forschungspfade unabhängig vom Debug-Verzeichnis auf.</summary>
public sealed class ResearchPathResolver
{
  private readonly ResearchOptions options;

  /// <summary>Initialisiert die Pfadauflösung mit der Forschungskonfiguration.</summary>
  public ResearchPathResolver(IOptions<ResearchOptions> options)
  {
    this.options = options.Value;
  }

  /// <summary>Ermittelt den absoluten Stammordner der Forschungsprojekte.</summary>
  /// <remarks>Relative Pfade benötigen ein erkennbares Repository oder einen explizit deaktivierten Suchmodus.</remarks>
  public string ResolveRootDirectory()
  {
    var root = options.RootDirectory;

    if(string.IsNullOrWhiteSpace(root))
      throw new InvalidOperationException("Research:RootDirectory ist leer.");

    if(Path.IsPathFullyQualified(root))
      return Path.GetFullPath(root);

    if(Path.IsPathRooted(root))
      throw new InvalidOperationException("Der Forschungspfad ist nicht eindeutig absolut.");

    if(!options.AutoDetectRepositoryRoot)
      throw new InvalidOperationException("Ohne Repository-Erkennung ist ein absoluter Forschungspfad erforderlich.");

    for(var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
    {
      if(File.Exists(Path.Combine(dir.FullName, "SYNAPSE.slnx")) ||
         File.Exists(Path.Combine(dir.FullName, "SYNAPSE.sln")))
        return ResolveWithin(dir.FullName, root);
    }

    throw new DirectoryNotFoundException("SYNAPSE-Repository nicht gefunden. Bitte Research:RootDirectory absolut konfigurieren.");
  }

  /// <summary>Ermittelt den Ordner eines Projekts anhand seiner eindeutigen ID.</summary>
  public string ResolveProjectDirectory(string projectId)
  {
    ValidateProjectId(projectId);

    return ResolveWithin(ResolveRootDirectory(), projectId);
  }

  /// <summary>Prüft eine Projekt-ID auf portable und eindeutige Verzeichnisnamen.</summary>
  public static void ValidateProjectId(string projectId)
  {
    if(string.IsNullOrWhiteSpace(projectId) || projectId.Length > 100)
      throw new ArgumentException("Ungültige Projekt-ID.", nameof(projectId));

    foreach(char c in projectId)
      if(!(c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '-' or '_'))
        throw new ArgumentException("Projekt-IDs erlauben nur ASCII-Buchstaben, Zahlen, Bindestriche und Unterstriche.", nameof(projectId));
  }

  /// <summary>Löst einen relativen Pfad innerhalb des angegebenen Stammordners auf.</summary>
  /// <remarks>Prüft die lexikalische Pfadgrenze; symbolische Links werden nicht aufgelöst.</remarks>
  public static string ResolveWithin(string root, string relativePath)
  {
    if(string.IsNullOrWhiteSpace(relativePath) || Path.IsPathRooted(relativePath))
      throw new ArgumentException("Ein relativer Pfad ist erforderlich.", nameof(relativePath));

    // Einheitliche Trennzeichen für Projektdateien unter Windows und Linux.
    relativePath = relativePath.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);

    if(Path.IsPathRooted(relativePath) || relativePath.Contains(':'))
      throw new ArgumentException("Ungültiger relativer Pfad.", nameof(relativePath));

    var fullRoot = Path.GetFullPath(root);
    var candidate = Path.GetFullPath(relativePath, fullRoot);
    var relative = Path.GetRelativePath(fullRoot, candidate);

    if(relative == "." || relative == ".." || Path.IsPathRooted(relative) ||
       relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
      throw new ArgumentException("Der Pfad liegt nicht innerhalb des Stammordners.", nameof(relativePath));

    return candidate;
  }
}
