using System.Text.Json.Serialization;

namespace SYNAPSE.Models.Projects;

/// <summary>Ein Forschungsauftrag mit beliebig vielen Dialogen (.synproj).</summary>
public sealed class SynapseProject
{
  [JsonRequired]
  public int FormatVersion { get; init; } = 1;

  [JsonRequired]
  public Guid Id { get; init; } = Guid.NewGuid();

  public required string Name { get; set; }

  public string? Description { get; set; }

  public string? Author { get; set; }

  [JsonRequired]
  public DateTimeOffset Created { get; init; } = DateTimeOffset.UtcNow;

  public ProjectDocuments Documents { get; init; } = new();

  public ProjectDirectories Directories { get; init; } = new();

  public ProjectDialogueSettings Dialogue { get; init; } = new();

  /// <summary>Reihenfolge der Redebeiträge. Ein Entwurf darf noch leer sein.</summary>
  public List<ProjectParticipant> Participants { get; init; } = new();

  /// <summary>Prüft das Manifest im Speicher. Die Dateiprüfung erfolgt später beim Öffnen.</summary>
  public void Validate()
  {
    if(FormatVersion != 1 || Id == Guid.Empty || string.IsNullOrWhiteSpace(Name))
      throw new InvalidDataException("Ungültiges Projekt oder unbekannte Formatversion.");

    if(Documents == null || Directories == null || Dialogue == null || Participants == null)
      throw new InvalidDataException("Unvollständige Projektkonfiguration.");

    CheckPath(Documents.Research);
    CheckPath(Documents.InitialMessage);

    if(Documents.Instructions != null)
      CheckPath(Documents.Instructions);

    CheckPath(Directories.Documents);
    CheckPath(Directories.Sessions);
    CheckPath(Directories.Results);
    CheckPath(Directories.Attachments);
    CheckPath(Directories.Exports);

    if(Dialogue.MaxRounds is <= 0 || Dialogue.MaxTotalTokens is <= 0 || Dialogue.DelayBetweenMessagesSeconds is < 0)
      throw new InvalidDataException("Ungültiges Dialoglimit oder negative Wartezeit.");

    var ids = new HashSet<Guid>();

    foreach(var p in Participants)
    {
      if(p == null || p.Id == Guid.Empty || !ids.Add(p.Id) || string.IsNullOrWhiteSpace(p.Name) || string.IsNullOrWhiteSpace(p.Provider))
        throw new InvalidDataException("Teilnehmer ohne Name, Anbieter oder eindeutige ID.");

      CheckPath(p.SystemPromptFile);
    }

    if(Dialogue.InitialParticipantId is Guid first && !Participants.Any(p => p.Id == first && p.Enabled))
      throw new InvalidDataException("Der Startteilnehmer fehlt oder ist deaktiviert.");
  }

  private static void CheckPath(string? path)
  {
    if(string.IsNullOrWhiteSpace(path) || path.Contains(':') || path.Replace('\\', '/').Split('/').Any(s => string.IsNullOrWhiteSpace(s) || s is "." or ".."))
      throw new InvalidDataException($"Ungültiger relativer Projektpfad «{path}».");
  }
}
