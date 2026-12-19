using System.Text.Json.Serialization;

namespace SYNAPSE.Models.Projects;

/// <summary>
/// Fachlicher Zwischenstand einer Session. Ergänzt dialogue.json und dialogue.md.
/// Die Texte bilden den Stand beim Start ab, auch nach späteren Projektänderungen.
/// </summary>
public sealed class ResearchCheckpoint
{
  [JsonRequired] 
  public int FormatVersion { get; init; } = 1;

  public required Guid ProjectId { get; init; }

  public required string SessionId { get; init; }

  public required string ResearchAtStart { get; init; }

  public required string InitialMessageAtStart { get; init; }

  public required IReadOnlyList<SessionParticipantSnapshot> ParticipantsAtStart { get; init; }

  /// <summary>Letzter in den Notizen berücksichtigter Beitrag. Null bei fehlenden Notizen.</summary>
  public int? ProgressThroughSequence { get; set; }

  /// <summary>Relativ zum jeweiligen Session-Ordner. Darf anfangs noch fehlen.</summary>
  public string ProgressFile { get; init; } = "ResearchProgress.md";

  /// <summary>Geplanter nächster Sprecher am Ende eines vollständig gespeicherten Beitrags.</summary>
  public Guid? NextParticipantId { get; set; }
}

/// <summary>Effektives Modell und vollständiger Systemtext in der damaligen Reihenfolge.</summary>
public sealed record SessionParticipantSnapshot(
  Guid Id, string Name, string Provider, string Model, string SystemPrompt);
