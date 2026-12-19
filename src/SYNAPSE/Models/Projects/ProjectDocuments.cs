namespace SYNAPSE.Models.Projects;

/// <summary>Alle Pfade beziehen sich auf den Ordner der .synproj.</summary>
public sealed class ProjectDocuments
{
  /// <summary>Der eine gemeinsame Forschungsauftrag. Keine laufenden Gesprächsnotizen.</summary>
  public string Research { get; set; } = "Research.md";

  public string InitialMessage { get; set; } = "InitialMessage.md";

  public string? Instructions { get; set; }
}

public sealed class ProjectDirectories
{
  public string Documents { get; set; } = "Documents";

  public string Sessions { get; set; } = "Sessions";

  public string Results { get; set; } = "Results";

  public string Attachments { get; set; } = "Attachments";

  public string Exports { get; set; } = "Exports";
}
