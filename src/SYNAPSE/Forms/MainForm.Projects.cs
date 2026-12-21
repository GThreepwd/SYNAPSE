using SYNAPSE.Models.Projects;
using SYNAPSE.Services.Projects;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Forms;

public partial class MainForm
{
  // Der parameterlose Konstruktor bleibt für den WinForms-Designer erhalten.
  private readonly WorkspaceManager _manager = null!;
  private readonly ProjectService _projects = null!;

  private bool _mapBusy;

  private void InitializeProjectMenu()
  {
    if(_manager == null)
      throw new InvalidOperationException("MainForm über den SYNAPSE-Host erstellen.");

    InitializeFileMenu();

    explorer.ActivateProject += id => RunProjectCommandAsync(() =>
    {
      _manager.SetActiveProject(id);

      return Task.CompletedTask;
    });

    explorer.RemoveReference += entry => RunProjectCommandAsync(async () =>
    {
      if(MessageBox.Show(this, $"«{entry.Project?.Name ?? entry.FullPath}» aus der Mappe entfernen?\n" +
        "Die Dateien bleiben erhalten.", "SYNAPSE", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
        MessageBoxDefaultButton.Button2) == DialogResult.Yes)
      {
        if(_editedProjects.Contains(entry.ProjectId) && !await ConfirmProjectEditsAsync(entry))
          return;

        _manager.RemoveProject(entry.ProjectId);
      }
    });

    explorer.RepairReference += entry => RunProjectCommandAsync(async () =>
    {
      var path = SelectFile("Projektdatei neu zuordnen", ProjectFilter);

      if(path == null) 
        return;

      if(_editedProjects.Contains(entry.ProjectId) && !await ConfirmProjectEditsAsync(entry)) 
        return;

      await _manager.RelinkProjectAsync(entry.ProjectId, path);
    });

    _manager.WorkspaceChanged += MapChanged;

    Disposed += (_, _) => _manager.WorkspaceChanged -= MapChanged;

    UpdateProjectMap();
  }

  private void MapChanged(object? sender, EventArgs e)
  {
    if(_writingMap)
    {
      // Speichern ändert keine Projektstruktur. Markierung und aufgeklappte Zweige behalten.
      UpdatePropertyLabels();
      return;
    }
    UpdateProjectMap();
  }

  private void UpdateProjectMap()
  {
    TrackProjects();

    explorer.ShowProjectMap(_manager.CurrentWorkspace);

    UpdatePropertyLabels();
  }

  private void UpdateMapTitle()
  {
    var map = _manager.CurrentWorkspace;
    var active = map?.ActiveProject?.Name;
    var suffix = active == null ? "" : $" [{active}]";

    Text = map == null ? "SYNAPSE" : $"{map.Name}{(_manager.IsDirty || _editedProjects.Count > 0 ? "*" : "")}{suffix} – SYNAPSE";
  }

  private async Task RunProjectCommandAsync(Func<Task> action)
  {
    if(_mapBusy || _manager.IsBusy)
      return;

    _mapBusy = true;

    mnuFile.Enabled = toolMain.Enabled = propertyGrid.Enabled = false;

    RefreshFileCommands();

    try
    {
      await action();
    }
    catch(Exception ex)
    {
      Log(ex.Message);
      MessageBox.Show(this, ex.Message, "SYNAPSE – Projektmappe", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    finally
    {
      mnuFile.Enabled = toolMain.Enabled = propertyGrid.Enabled = true;

      _mapBusy = false;

      RefreshFileCommands();
    }
  }

  private const string ProjectFilter = "SYNAPSE-Projekt|*.synproj";
  private const string MapFilter = "SYNAPSE-Projektmappe|*.synws";

  private static bool IsProjectFile(string path) =>
    path.EndsWith(".synws", StringComparison.OrdinalIgnoreCase) ||
    path.EndsWith(".synproj", StringComparison.OrdinalIgnoreCase);

  private string? SelectFile(string title, string filter)
  {
    using var dialog = new OpenFileDialog { Title = title, Filter = filter, RestoreDirectory = true };
    return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
  }

  private string? NewPath(string title, string filter, string extension)
  {
    using var dialog = new SaveFileDialog
    {
      Title = title,
      Filter = filter,
      DefaultExt = extension,
      AddExtension = true,
      OverwritePrompt = false,
      RestoreDirectory = true
    };

    if(dialog.ShowDialog(this) != DialogResult.OK)
      return null;

    if(Path.Exists(dialog.FileName))
      throw new IOException("Bitte einen neuen Dateinamen wählen. Die Datei existiert bereits.");

    return dialog.FileName;
  }

  private async Task NewMapAsync()
  {
    var path = NewPath("Neue Projektmappe", MapFilter, "synws");

    if(path == null || !await ConfirmMapChangeAsync())
      return;

    await _manager.CreateWorkspaceAsync(path, Path.GetFileNameWithoutExtension(path), discardChanges: true);
    Inspect(_manager.CurrentWorkspace);

    RevealMap();
  }

  private async Task CreateProjectAsync()
  {
    var path = NewPath("Neues Projekt im eigenen Projektordner anlegen", ProjectFilter, "synproj");

    if(path == null)
      return;

    if(Directory.EnumerateFiles(Path.GetDirectoryName(path)!, "*.synproj").Any() &&
      MessageBox.Show(this, "Dieser Ordner enthält bereits ein Projekt. Beide Projekte können dieselben " +
        "Dokumente und Ergebnisordner verwenden. Trotzdem hier anlegen?", "SYNAPSE",
        MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
      return;

    await _projects.CreateAsync(path, new SynapseProject { Name = Path.GetFileNameWithoutExtension(path) });

    Log("Projekt erstellt – " + path);

    if(_manager.IsOpen) await _manager.AddProjectAsync(path);
    else await _manager.OpenProjectAsync(path);
    Inspect(_manager.CurrentWorkspace!.Projects.Last());

    RevealMap();
  }

  private async Task OpenMapAsync(string path, bool restore = false)
  {
    if(!await ConfirmMapChangeAsync())
      return;

    if(path.EndsWith(".synproj", StringComparison.OrdinalIgnoreCase))
      await _manager.OpenProjectAsync(path, discardChanges: true);
    else
      await _manager.OpenWorkspaceAsync(path, discardChanges: true);

    Log("Geöffnet – " + path);

    foreach(var entry in _manager.CurrentWorkspace!.Projects)
      if(entry.Error != null) Log(entry.FullPath + " – " + entry.Error);

    Inspect(_manager.CurrentWorkspace);

    if(!restore)
      RevealMap();
  }

  private void RevealMap()
  {
    mnuExplorer.Checked = true;

    SetExplorerVisible(true);
  }
}
