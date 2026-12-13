using System.Text.Json.Serialization;

namespace SYNAPSE.Research.Projects;

/// <summary>Metadaten und lokale Pfade eines Forschungsprojekts.</summary>
public sealed class ResearchProject
{
  /// <summary>Eindeutige Projekt-ID; entspricht dem Ordnernamen.</summary>
  public string Id { get; init; } = "";

  /// <summary>Anzeigename des Forschungsprojekts.</summary>
  public string Name { get; init; } = "";

  /// <summary>Beschreibung des Forschungsziels.</summary>
  public string Description { get; init; } = "";

  /// <summary>Version des Forschungsauftrags.</summary>
  public string Version { get; init; } = "1.0";

  /// <summary>Relativer Pfad zum Forschungsauftrag.</summary>
  public string ResearchPrompt { get; init; } = "Research.md";

  /// <summary>Relativer Pfad zur initialen Dialognachricht.</summary>
  public string InitialMessage { get; init; } = "InitialMessage.md";

  /// <summary>Relativer Ausgabeordner für KI-Dialoge.</summary>
  public string DialogueDirectory { get; init; } = "Dialogues";

  /// <summary>Relativer Ausgabeordner für rechnerische Experimente.</summary>
  public string ExperimentDirectory { get; init; } = "Experiments";

  /// <summary>Relativer Ausgabeordner für Forschungsberichte.</summary>
  public string ReportDirectory { get; init; } = "Reports";

  /// <summary>Absoluter Projektpfad; wird beim Laden ermittelt und nicht serialisiert.</summary>
  [JsonIgnore]
  public string ProjectDirectory { get; internal set; } = "";

  /// <summary>Absoluter Pfad des Forschungsauftrags.</summary>
  [JsonIgnore]
  public string ResearchPromptPath => ResolvePath(ResearchPrompt);

  /// <summary>Absoluter Pfad der initialen Dialognachricht.</summary>
  [JsonIgnore]
  public string InitialMessagePath => ResolvePath(InitialMessage);

  /// <summary>Absoluter Ausgabeordner für KI-Dialoge.</summary>
  [JsonIgnore]
  public string DialoguePath => ResolvePath(DialogueDirectory);

  /// <summary>Absoluter Ausgabeordner für Experimente.</summary>
  [JsonIgnore]
  public string ExperimentPath => ResolvePath(ExperimentDirectory);

  /// <summary>Absoluter Ausgabeordner für Berichte.</summary>
  [JsonIgnore]
  public string ReportPath => ResolvePath(ReportDirectory);

  /// <summary>Löst einen projektbezogenen relativen Pfad auf.</summary>
  public string ResolvePath(string relativePath)
  {
    if(string.IsNullOrEmpty(ProjectDirectory))
      throw new InvalidOperationException("Das Projekt wurde noch nicht geladen.");

    return ResearchPathResolver.ResolveWithin(ProjectDirectory, relativePath);
  }

  /// <summary>Erstellt bei Bedarf die drei Ausgabeordner des Projekts.</summary>
  public void EnsureOutputDirectories()
  {
    Directory.CreateDirectory(DialoguePath);
    Directory.CreateDirectory(ExperimentPath);
    Directory.CreateDirectory(ReportPath);
  }
}
