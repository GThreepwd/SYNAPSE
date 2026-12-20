using SYNAPSE.Services.Workspaces;

using System.ComponentModel;

namespace SYNAPSE.Forms.PropertyViews;

internal sealed class MapProperties(WorkspaceDocument map)
{
  [Category("Projektmappe"),
    DisplayName("Name"),
    Description("Anzeigename der geöffneten Projektmappe.")]
  public string Name => map.Name;

  [Category("Projektmappe"),
    DisplayName("Mappendatei"),
    Description("Vollständiger Pfad der .synws-Datei. Eine temporäre Mappe hat noch keinen Speicherort.")]
  public string Datei => map.FilePath ?? "Noch nicht gespeichert";

  [Category("Projektmappe"),
    DisplayName("Anzahl Projekte"),
    Description("Zählt alle Projektverweise, auch wenn eine Projektdatei fehlt.")]
  public int Projekte => map.Projects.Count;

  [Category("Projektmappe"),
    DisplayName("Aktives Projekt"),
    Description("Projekt, das für neue Dialoge ausgewählt ist. Ein fehlendes Projekt ist nicht verfügbar.")]
  public string Active => map.ActiveProject?.Name ?? "Kein Projekt verfügbar";

  [Category("Identität"),
    DisplayName("Mappen-ID"),
    Description("Eindeutige Kennung der Projektmappe. Sie bleibt beim Speichern unter einem anderen Namen erhalten.")]
  public Guid ID => map.Id;
}
