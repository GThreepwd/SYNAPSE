using SYNAPSE.Models.Projects;
using SYNAPSE.Services.Projects;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Forms;

public partial class MainForm
{
  private const string MapFilter     /**/ = "SYNAPSE-Projektmappe|*.synws";
  private const string ProjectFilter /**/ = "SYNAPSE-Projekt|*.synproj";

  // Der parameterlose Konstruktor bleibt für den WinForms-Designer erhalten.
  private readonly WorkspaceManager _manager = null!;
  private readonly ProjectService _projects = null!;

  private bool _mapBusy;
  private bool _refreshAfterSave;

  private void InitializeProjectMenu()
  {
    if(_manager == null)
      throw new InvalidOperationException("MainForm über den SYNAPSE-Host erstellen.");

    Explorer.ActivateProject += OnActivateProjectAsync;
    Explorer.RemoveReference += OnRemoveReferenceAsync;
    Explorer.RepairReference += OnRepairReferenceAsync;

    _manager.WorkspaceChanged += MapChanged;
    Disposed += OnMainForm_Disposed;

    UpdateProjectMap();
  }

  private void OnMainForm_Disposed(object? sender, EventArgs e)
  {
    _manager.WorkspaceChanged -= MapChanged;
  }

  private Task OnActivateProjectAsync(Guid id)
  {
    return RunProjectCommandAsync(ActivateProjectAsync, id);
  }

  private Task ActivateProjectAsync(Guid id)
  {
    _manager.SetActiveProject(id);

    return Task.CompletedTask;
  }

  private Task OnRemoveReferenceAsync(WorkspaceProject entry)
  {
    return RunProjectCommandAsync(RemoveReferenceAsync, entry);
  }

  private async Task RemoveReferenceAsync(WorkspaceProject entry)
  {
    var answer = MessageBox.Show(this,
      $"«{entry.Project?.Name ?? entry.FullPath}» aus der Mappe entfernen?\nDie Dateien bleiben erhalten.",
      "SYNAPSE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

    if(answer != DialogResult.Yes)
      return;

    if(_editedProjects.Contains(entry.ProjectId) && !await ConfirmProjectEditsAsync(entry))
      return;

    _manager.RemoveProject(entry.ProjectId);
  }

  private Task OnRepairReferenceAsync(WorkspaceProject entry)
  {
    return RunProjectCommandAsync(RepairReferenceAsync, entry);
  }

  private async Task RepairReferenceAsync(WorkspaceProject entry)
  {
    var path = SelectFile("Projektdatei neu zuordnen", ProjectFilter);

    if(path == null)
      return;

    if(_editedProjects.Contains(entry.ProjectId) && !await ConfirmProjectEditsAsync(entry))
      return;

    await _manager.RelinkProjectAsync(entry.ProjectId, path);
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

    Explorer.ShowProjectMap(_manager.CurrentWorkspace);

    UpdatePropertyLabels();
  }

  private void UpdateMapTitle()
  {
    var map = _manager.CurrentWorkspace;
    var active = map?.ActiveProject?.Name;
    var suffix = active == null ? "" : $" [{active}]";

    Text = map == null ? "SYNAPSE" : $"{map.Name}{(_manager.IsDirty || _editedProjects.Count > 0 ? "*" : "")}{suffix} – SYNAPSE";
  }

  #region Project Command Handling

  /// <summary>
  /// Führt einen asynchronen Projektbefehl ohne Parameter aus.
  /// </summary>
  /// <param name="action">
  /// Die auszuführende Methode.
  /// </param>
  /// <returns>
  /// Ein Task, der die Ausführung des Projektbefehls repräsentiert.
  /// </returns>
  private Task RunProjectCommandAsync(Func<Task> action)
  {
    return RunProjectCommandAsync(InvokeProjectCommandAsync, action);
  }

  /// <summary>
  /// Ruft einen Projektbefehl ohne zusätzliche Parameter auf.
  /// </summary>
  private static Task InvokeProjectCommandAsync(Func<Task> action)
  {
    return action();
  }

  /// <summary>
  /// Führt einen asynchronen Projektbefehl mit einem Parameter aus.
  /// </summary>
  /// <typeparam name="T">
  /// Datentyp des übergebenen Parameters.
  /// </typeparam>
  /// <param name="action">
  /// Die auszuführende Methode.
  /// </param>
  /// <param name="parameter">
  /// Parameter für die auszuführende Methode.
  /// </param>
  /// <remarks>
  /// Während der Ausführung werden weitere Projektbefehle ignoriert.
  /// Die betroffenen Bedienelemente werden vorübergehend deaktiviert.
  ///
  /// Auftretende Fehler werden protokolliert und dem Benutzer angezeigt.
  /// Die Bedienelemente werden auch im Fehlerfall wieder freigegeben.
  ///
  /// Der Aufruf muss auf dem UI-Thread erfolgen.
  /// </remarks>
  private async Task RunProjectCommandAsync<T>(Func<T, Task> action, T parameter)
  {
    if(_mapBusy || _manager.IsBusy)
      return;

    try
    {
      SetProjectBusy(true);

      await action(parameter);
    }
    catch(Exception ex)
    {
      HandleProjectCommandError(ex);
    }
    finally
    {
      SetProjectBusy(false);
    }
  }

  /// <summary>
  /// Aktualisiert den Bearbeitungsstatus und die Verfügbarkeit
  /// der zugehörigen Bedienelemente.
  /// </summary>
  private void SetProjectBusy(bool busy)
  {
    _mapBusy = busy;

    FileMenu.Enabled = !busy;
    MainToolbar.Enabled = !busy;
    propertyGrid.Enabled = !busy;
    Explorer.Enabled = !busy;

    if(!busy && _refreshAfterSave)
    {
      _refreshAfterSave = false;
      RefreshExplorer();
    }

    RefreshFileCommands();
  }

  /// <summary>
  /// Protokolliert einen Fehler bei der Ausführung eines Projektbefehls
  /// und informiert den Benutzer.
  /// </summary>
  private void HandleProjectCommandError(Exception ex)
  {
    Log(ex.Message);

    MessageBox.Show(this, ex.Message, "SYNAPSE – Projektmappe", MessageBoxButtons.OK, MessageBoxIcon.Warning);
  }

  #endregion

  private static bool IsProjectFile(string path) =>
    path.EndsWith(".synws", StringComparison.OrdinalIgnoreCase) ||
    path.EndsWith(".synproj", StringComparison.OrdinalIgnoreCase);

  private string? SelectFile(string title, string filter)
  {
    using var dialog = new OpenFileDialog { Title = title, Filter = filter, InitialDirectory = GetDefaultDirectory(), RestoreDirectory = true };

    return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
  }

  private string? NewPath(string title, string filter, string extension)
  {
    using var dialog = new SaveFileDialog
    {
      Title = title,
      Filter = filter,
      InitialDirectory = GetDefaultDirectory(),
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

    if(_manager.IsOpen)
      await _manager.AddProjectAsync(path);
    else 
      await _manager.OpenProjectAsync(path);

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
    ViewMenuExplorer.Checked = true;

    SetExplorerVisible(true);
  }
}
