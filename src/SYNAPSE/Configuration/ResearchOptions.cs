namespace SYNAPSE.Configuration;

/// <summary>Konfiguration der zentralen Forschungsprojektverwaltung.</summary>
public sealed class ResearchOptions
{
  /// <summary>Name des Konfigurationsabschnitts.</summary>
  public const string SectionName = "Research";

  /// <summary>Absoluter Pfad oder relativer Pfad zum Repository-Stamm.</summary>
  public string RootDirectory { get; set; } = "research";

  /// <summary>Optionaler Name des beim Start bevorzugten Projekts.</summary>
  public string? DefaultProject { get; set; }

  /// <summary>Ermittelt den Repository-Stamm anhand der SYNAPSE.slnx-Datei.</summary>
  public bool AutoDetectRepositoryRoot { get; set; } = true;
}
