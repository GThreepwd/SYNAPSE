namespace SYNAPSE.Models.Projects;

/// <summary>Optionale Projektvorgaben. Fehlende Zahlen übernehmen die globalen DialogueOptions.</summary>
public sealed class ProjectDialogueSettings
{
  /// <summary>Ohne Vorgabe beginnt der erste aktivierte Teilnehmer der Liste.</summary>
  public Guid? InitialParticipantId { get; set; }

  public int? MaxRounds { get; set; }

  public long? MaxTotalTokens { get; set; }

  public int? DelayBetweenMessagesSeconds { get; set; }
}
