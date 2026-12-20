using SYNAPSE.Models.Projects;
using SYNAPSE.Services.Workspaces;

using System.ComponentModel;

namespace SYNAPSE.Forms.PropertyViews;

internal sealed class ProjectProperties(WorkspaceDocument map, WorkspaceProject entry)
{
  private SynapseProject Project => entry.Project!;

  private string Resolve(string relative) => Path.GetFullPath(relative, Path.GetDirectoryName(entry.FullPath)!);

  internal static string Required(string value) => string.IsNullOrWhiteSpace(value)
    ? throw new ArgumentException("Bitte einen Wert eingeben.") : value.Trim();

  [Category("Allgemein"),
    DisplayName("Name"),
    Description("Anzeigename im Explorer. Der Name der Projektdatei bleibt unverändert.")]
  public string Name
  {
    get => Project.Name;
    set => Project.Name = Required(value);
  }

  [Category("Allgemein"),
    DisplayName("Autor"),
    Description("Person oder Team, das den Forschungsauftrag verfasst hat. Die Angabe ist optional.")]
  public string? Autor
  {
    get => Project.Author;
    set => Project.Author = value;
  }

  [Category("Allgemein"),
    DisplayName("Beschreibung"),
    Description("Kurze Zusammenfassung des Projektziels. Den ausführlichen Auftrag enthält die Forschungsdatei.")]
  public string? Beschreibung
  {
    get => Project.Description;
    set => Project.Description = value;
  }

  [Category("Allgemein"),
    DisplayName("Aktives Projekt"),
    Description("Zeigt, ob dieses Projekt für neue Dialoge ausgewählt ist. Die Auswahl lässt sich im Explorer ändern.")]
  public bool Aktiv => map.ActiveProjectId == entry.ProjectId;

  [Category("Allgemein"),
    DisplayName("Anzahl Teilnehmer"),
    Description("Zählt alle Teilnehmer des Projekts, einschliesslich der deaktivierten.")]
  public int Teilnehmer => Project.Participants.Count;

  [Category("Dialog"),
    DisplayName("Max. Runden"),
    Description("Maximale Anzahl Runden pro Dialog. Leer übernimmt die globale Einstellung.")]
  public int? MaxRounds
  {
    get => Project.Dialogue.MaxRounds;
    set => Project.Dialogue.MaxRounds = value is <= 0
      ? throw new ArgumentException("Mindestens eine Runde angeben oder das Feld leeren.") : value;
  }

  [Category("Dialog"),
    DisplayName("Max. Token gesamt"),
    Description("Tokenlimit für den gesamten Dialog. Leer übernimmt die globale Einstellung.")]
  public long? MaxTotalTokens
  {
    get => Project.Dialogue.MaxTotalTokens;
    set => Project.Dialogue.MaxTotalTokens = value is <= 0
      ? throw new ArgumentException("Ein positives Tokenlimit angeben oder das Feld leeren.") : value;
  }

  [Category("Dialog"),
    DisplayName("Pause (Sekunden)"),
    Description("Wartezeit zwischen zwei Nachrichten. 0 bedeutet keine Pause. Leer übernimmt die globale Einstellung.")]
  public int? Delay
  {
    get => Project.Dialogue.DelayBetweenMessagesSeconds;
    set => Project.Dialogue.DelayBetweenMessagesSeconds = value is < 0
      ? throw new ArgumentException("Die Pause darf nicht negativ sein.") : value;
  }

  [Category("Dateien"),
    DisplayName("Gemeinsamer Auftrag"),
    Description("Andere geladene Projekte, die dieselbe Datei für den Forschungsauftrag verwenden.")]
  public string Shared
  {
    get
    {
      var names = map.Projects.Where(x => x.ProjectId != entry.ProjectId && x.Project != null &&
        string.Equals(Forschungsauftrag, Path.GetFullPath(x.Project.Documents.Research,
          Path.GetDirectoryName(x.FullPath)!), StringComparison.OrdinalIgnoreCase))
        .Select(x => x.Project!.Name).ToArray();

      return names.Length == 0 ? "Nein" : string.Join(", ", names);
    }
  }

  [Category("Dateien"),
    DisplayName("Projektdatei"),
    Description("Vollständiger Pfad der .synproj-Datei. Ihr Ordner ist die Basis für relative Projektpfade.")]
  public string Projektdatei => entry.FullPath;

  [Category("Dateien"),
    DisplayName("Forschungsauftrag"),
    Description("Datei mit dem gemeinsamen Forschungsauftrag für alle Dialoge dieses Projekts.")]
  public string Forschungsauftrag => Resolve(Project.Documents.Research);

  [Category("Dateien"),
    DisplayName("Startnachricht"),
    Description("Datei mit der ersten Nachricht für einen neuen Dialog.")]
  public string Startnachricht => Resolve(Project.Documents.InitialMessage);

  [Category("Dateien"),
    DisplayName("Dialogordner"),
    Description("Ordner für die einzelnen Sitzungen und ihre Gesprächsverläufe.")]
  public string Dialoge => Resolve(Project.Directories.Sessions);

  [Category("Dateien"),
    DisplayName("Ergebnisordner"),
    Description("Ordner für die Forschungsergebnisse dieses Projekts.")]
  public string Ergebnisse => Resolve(Project.Directories.Results);

  [Category("Identität"),
    DisplayName("Projekt-ID"),
    Description("Eindeutige Kennung, über die die Projektmappe das Projekt wiedererkennt.")]
  public Guid ID => entry.ProjectId;

  [Category("Identität"),
    DisplayName("Formatversion"),
    Description("Version des Dateiformats der .synproj-Datei.")]
  public int Formatversion => Project.FormatVersion;

  [Category("Identität"),
    DisplayName("Erstellt am"),
    Description("Datum und Uhrzeit der Projekterstellung in lokaler Zeit.")]
  public DateTime Erstellt => Project.Created.LocalDateTime;
}
