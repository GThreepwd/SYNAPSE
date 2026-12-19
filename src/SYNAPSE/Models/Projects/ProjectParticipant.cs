using System.Text.Json.Serialization;

namespace SYNAPSE.Models.Projects;

/// <summary>KI-Teilnehmer mit eigener Identität, unabhängig von Anbieter und Modell.</summary>
public sealed class ProjectParticipant
{
  [JsonRequired]
  public Guid Id { get; init; } = Guid.NewGuid();

  public required string Name { get; set; }

  /// <summary>Freier Text zur Anzeige. Keine API-Rolle und keine Systemanweisung.</summary>
  public string? Role { get; set; }

  /// <summary>Schlüssel der globalen Anbieterkonfiguration, ohne Zugangsdaten.</summary>
  public required string Provider { get; set; }

  /// <summary>Null übernimmt das beim Anbieter konfigurierte Modell beim Dialogstart.</summary>
  public string? Model { get; set; }

  /// <summary>Individuelle Anweisungen, z.B. Participants/Spock.md.</summary>
  public required string SystemPromptFile { get; set; }

  public bool Enabled { get; set; } = true;
}
