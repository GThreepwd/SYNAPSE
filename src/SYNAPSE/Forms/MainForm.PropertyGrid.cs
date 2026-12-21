using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Services.Workspaces;

using System.Text.Json;

using MapDocument = SYNAPSE.Services.Workspaces.WorkspaceDocument;

namespace SYNAPSE.Forms;

public partial class MainForm
{
  private readonly Dictionary<WorkspaceProject, string> _projectVersions = new();

  private readonly HashSet<Guid> _editedProjects = new();

  private void BindProjectProperties()
  {
    propertyGrid.HelpVisible = true;
    propertyGrid.PropertySort = PropertySort.CategorizedAlphabetical;
    propertyGrid.PropertyValueChanged += OnPropertyGrid_PropertyValueChanged;
  }

  private void OnPropertyGrid_PropertyValueChanged(object? sender, PropertyValueChangedEventArgs e)
  {
    var entry = _selection switch
    {
      WorkspaceProject project => project,
      ParticipantSelection participant => participant.Entry,
      _ => null
    };

    if(entry != null)
      MarkProjectChanges(entry);
  }

  private void MarkProjectChanges(WorkspaceProject entry)
  {
    if(!_projectVersions.TryGetValue(entry, out var original)) 
      return;

    if(JsonSerializer.Serialize(entry.Project) == original)
      _editedProjects.Remove(entry.ProjectId);
    else
      _editedProjects.Add(entry.ProjectId);

    UpdatePropertyLabels();
  }

  private void TrackProjects()
  {
    var entries = _manager.CurrentWorkspace?.Projects ?? Array.Empty<WorkspaceProject>();

    foreach(var old in _projectVersions.Keys.Where(p => !entries.Contains(p)).ToArray())
    {
      _projectVersions.Remove(old);
      _editedProjects.Remove(old.ProjectId);
    }

    foreach(var entry in entries)
    {
      if(entry.Project != null && !_projectVersions.ContainsKey(entry))
        _projectVersions.Add(entry, JsonSerializer.Serialize(entry.Project));
    }

    if(_selection is MapDocument or WorkspaceProject or ParticipantSelection or SYNAPSE.Controls.TeamGroup)
      Inspect(_manager.CurrentWorkspace);
  }

  private void UpdatePropertyLabels()
  {
    RefreshFileCommands();

    Explorer.UpdateProjectLabels(_editedProjects);

    lblProperties.Text = _editedProjects.Count == 0 ? "Eigenschaften" : $"Eigenschaften – {_editedProjects.Count} geändert *";

    UpdateMapTitle();
  }

  private async Task SaveProjectPropertiesAsync(WorkspaceProject? selected = null)
  {
    if(_manager.CurrentWorkspace is not { } map)
      return;

    foreach(var entry in map.Projects.Where(p => (selected == null || selected == p) && _editedProjects.Contains(p.ProjectId)).ToArray())
    {
      var current = await _projects.LoadAsync(entry.FullPath);

      if(JsonSerializer.Serialize(current) != _projectVersions[entry])
        throw new IOException($"«{entry.FullPath}» wurde extern geändert. Änderungen vor dem erneuten Öffnen abgleichen.");

      await _projects.SaveAsync(entry.FullPath, entry.Project!);

      _projectVersions[entry] = JsonSerializer.Serialize(entry.Project);

      _editedProjects.Remove(entry.ProjectId);

      Log("Projekteigenschaften gespeichert – " + entry.FullPath);

      UpdatePropertyLabels();
    }
  }

  private async Task<bool> ConfirmProjectEditsAsync(WorkspaceProject entry)
  {
    var answer = MessageBox.Show(this, $"Änderungen an «{entry.Project?.Name}» und zugehörigen Dateien speichern?",
      "SYNAPSE", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

    return answer == DialogResult.No || (answer == DialogResult.Yes && await SaveSessionAsync(false, entry));
  }
}
