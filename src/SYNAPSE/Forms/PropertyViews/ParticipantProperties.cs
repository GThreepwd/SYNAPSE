using SYNAPSE.Models.Projects;

using System.ComponentModel;

namespace SYNAPSE.Forms.PropertyViews;

internal sealed class ParticipantProperties(ParticipantSelection selection, Action<string, string>? beforeCopy = null)
{
  internal SynapseProject Project => selection.Entry.Project!;

  private ProjectParticipant Item => selection.Participant;

  [Category("Teilnehmer"),
    DisplayName("Name"),
    Description("Anzeigename im Projekt. Der Dateiname der Systemanweisung bleibt beim Umbenennen erhalten.")]
  public string Name
  {
    get => Item.Name;
    set => Item.Name = ProjectProperties.Required(value);
  }

  [Category("Teilnehmer"),
    DisplayName("Rolle"),
    Description("Optionale Beschreibung der Aufgabe im Team. Die Anweisungen für das Modell stehen in der Systemdatei.")]
  public string? Rolle
  {
    get => Item.Role;
    set => Item.Role = value;
  }

  [Category("Teilnehmer"),
    DisplayName("Aktiviert"),
    Description("Deaktivierte Teilnehmer werden übersprungen. Vor dem Deaktivieren eines festen Startteilnehmers den Start ändern.")]
  public bool Aktiviert
  {
    get => Item.Enabled;
    set
    {
      if(!value && selection.Entry.Project!.Dialogue.InitialParticipantId == Item.Id)
        throw new ArgumentException("Der festgelegte Startteilnehmer muss aktiviert bleiben.");
      Item.Enabled = value;
    }
  }

  [Category("KI"),
    DisplayName("KI-Anbieter"),
    Description("Anbieter für diesen Teilnehmer. Beim Wechsel wird die bisherige Modellauswahl zurückgesetzt.")]
  [TypeConverter(typeof(ParticipantChoiceConverter)), RefreshProperties(RefreshProperties.All)]
  public string Anbieter
  {
    get => Item.Provider;
    set
    {
      var provider = ProjectProperties.Required(value);

      if(provider != Item.Provider)
        Item.Model = null;

      Item.Provider = provider;
    }
  }

  [Category("KI"),
    DisplayName("Modell"),
    Description("Modellkennung auswählen oder eingeben. Leer übernimmt das Standardmodell des Anbieters.")]
  [TypeConverter(typeof(ParticipantChoiceConverter))]
  public string? Modell
  {
    get => Item.Model;
    set => Item.Model = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
  }

  [Category("Identität"),
    DisplayName("Teilnehmer-ID"),
    Description("Eindeutige Kennung des Teilnehmers. Sie bleibt bei Änderungen am Namen oder an der Systemanweisung erhalten.")]
  public Guid ID => Item.Id;

  [Category("Identität"),
    DisplayName("Projekt"),
    Description("Projekt, zu dessen Teilnehmerliste dieser Eintrag gehört.")]
  public string Projekt => selection.Entry.Project!.Name;

  [Category("Dateien"),
    DisplayName("Systemanweisung"),
    Description("Dateiname im Ordner Participants. Ein neuer Name erstellt eine Kopie und erhält das Original. Den Verweis mit Strg+S speichern.")]
  public string Systemanweisung
  {
    get => Item.SystemPromptFile;
    set => ParticipantFiles.Change(selection, value, beforeCopy);
  }
}
