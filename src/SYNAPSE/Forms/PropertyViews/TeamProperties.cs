using SYNAPSE.Models.Projects;

using System.ComponentModel;

namespace SYNAPSE.Forms.PropertyViews;

internal sealed class TeamProperties(SynapseProject project)
{
  [Category("Teilnehmer"),
    DisplayName("Projekt"),
    Description("Projekt, dessen Teilnehmerliste angezeigt wird.")]
  public string Projekt => project.Name;

  [Category("Teilnehmer"),
    DisplayName("Teilnehmer gesamt"),
    Description("Anzahl aller Teilnehmer, einschliesslich der deaktivierten.")]
  public int Gesamt => project.Participants.Count;

  [Category("Teilnehmer"),
    DisplayName("Aktive Teilnehmer"),
    Description("Anzahl der Teilnehmer, die für den Dialog aktiviert sind.")]
  public int Aktiviert => project.Participants.Count(p => p.Enabled);

  [Category("Dialog"),
    DisplayName("Startmodus"),
    Description("Automatisch beginnt der erste aktivierte Teilnehmer der Liste. Bei festem Start gilt die Auswahl im Explorer.")]
  public string Startmodus => project.Dialogue.InitialParticipantId == null ? "Automatisch" : "Festgelegt";

  [Category("Dialog"),
    DisplayName("Startteilnehmer"),
    Description("Teilnehmer, der den Dialog beginnt. Ist niemand aktiviert, wird «Keiner» angezeigt.")]
  public string Startteilnehmer => (project.Dialogue.InitialParticipantId is Guid id
    ? project.Participants.FirstOrDefault(p => p.Id == id)
    : project.Participants.FirstOrDefault(p => p.Enabled))?.Name ?? "Keiner";
}
