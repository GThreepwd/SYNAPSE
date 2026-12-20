using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Models.Projects;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Forms;

/// <summary>Bearbeitet die Redereihenfolge. Nur neue Systemtexte werden sofort angelegt.</summary>
internal sealed class ParticipantEditor(WorkspaceProject entry)
{
  private readonly SynapseProject _project = entry.Project ??
    throw new InvalidOperationException("Das Projekt ist nicht geladen.");

  private int Index(ProjectParticipant item)
  {
    int index = _project.Participants.IndexOf(item);

    if(index < 0)
      throw new InvalidOperationException("Teilnehmer gehört nicht zum Zielprojekt.");

    return index;
  }

  internal static string PromptPath(ParticipantSelection source) =>
    Path.GetFullPath(source.Participant.SystemPromptFile.Replace('\\', '/'),
      Path.GetDirectoryName(source.Entry.FullPath)!);

  internal async Task<ProjectParticipant> AddAsync(string name, string provider, string? model, string? role, string? sourcePath = null, bool enabled = true, ProjectParticipant? after = null, string? fileName = null)
  {
    _project.Validate();

    var index = after == null ? _project.Participants.Count : Index(after) + 1;

    var file = ParticipantFiles.Available(entry, name, fileName);

    var item = new ProjectParticipant
    {
      Name = ProjectProperties.Required(name),
      Provider = ProjectProperties.Required(provider),
      Role = string.IsNullOrWhiteSpace(role) ? null : role.Trim(),
      Model = string.IsNullOrWhiteSpace(model) ? null : model.Trim(),
      Enabled = enabled,
      SystemPromptFile = $"Participants/{file}"
    };

    var path = ParticipantFiles.Destination(entry, file);

    await using var input = sourcePath == null ? null : new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, 8192, true);

    var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 8192, true);

    try
    {
      await using(output)
      {
        if(input != null) await input.CopyToAsync(output);
      }
    }
    catch
    {
      try
      {
        File.Delete(path);
      }
      catch(IOException) { }
      catch(UnauthorizedAccessException) { }

      throw;
    }

    _project.Participants.Insert(index, item);

    return item;
  }

  internal void Move(ProjectParticipant item, int delta)
  {
    var index = Index(item);

    int target = index + delta;

    if(delta is not (-1 or 1) || target < 0 || target >= _project.Participants.Count)
      throw new ArgumentOutOfRangeException(nameof(delta));

    (_project.Participants[index], _project.Participants[target]) = (_project.Participants[target], _project.Participants[index]);
  }

  internal void SetFirst(ProjectParticipant? item)
  {
    if(item != null)
    {
      Index(item);

      if(!item.Enabled)
        throw new InvalidOperationException("Bitte den Teilnehmer zuerst aktivieren.");
    }

    _project.Dialogue.InitialParticipantId = item?.Id;
  }

  internal void Toggle(ProjectParticipant item)
  {
    Index(item);

    if(item.Enabled && item.Id == _project.Dialogue.InitialParticipantId)
      throw new InvalidOperationException("Zuerst den Start auf automatisch setzen.");

    item.Enabled = !item.Enabled;
  }

  internal void Remove(ProjectParticipant item)
  {
    _project.Participants.RemoveAt(Index(item));

    if(_project.Dialogue.InitialParticipantId == item.Id)
      SetFirst(null);
  }
}
