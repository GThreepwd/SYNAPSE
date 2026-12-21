using SYNAPSE.Controls;
using SYNAPSE.Documents;
using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Forms;

public partial class MainForm
{
  private void InitializeFileMenu()
  {
    // Datei – Neu
    FileMenuCreateNewPrompt.Click += OnNewPrompt_Click;
    FileMenuCreateNewProject.Click += OnNewProject_Click;
    FileMenuCreateNewMap.Click += OnNewMap_Click;

    // Datei – Öffnen
    FileMenuOpenFile.Click += OnOpenFile_Click;
    FileMenuOpenMap.Click += OnOpenMap_Click;

    // Datei – Projektverwaltung
    FileMenuAddProject.Click += OnAddProject_Click;
    FileMenuCloseMap.Click += OnCloseMap_Click;
    FileMenuCloseTab.Click += OnCloseTab_Click;

    // Datei – Speichern
    FileMenuSave.Click += OnSave_Click;
    FileMenuSaveAs.Click += OnSaveAs_Click;
    FileMenuSaveAll.Click += OnSaveAll_Click;

    // Datei – Beenden
    FileMenuExit.Click += OnExit_Click;

    // Ansicht
    ViewMenuExplorer.Click += OnViewExplorer_Click;
    ViewMenuProperties.Click += OnViewProperties_Click;
    ViewMenuOutput.Click += OnViewOutput_Click;
    ViewMenuRefresh.Click += OnViewRefresh_Click;

    // Hilfe
    HelpMenuInfo.Click += OnHelpInfo_Click;

    // Symbolleiste
    ToolbarNew.Click += OnNewPrompt_Click;
    ToolbarOpen.Click += OnOpenFile_Click;
    ToolbarOpenMap.Click += OnOpenMap_Click;
    ToolbarSave.Click += OnSave_Click;
    ToolbarSaveAll.Click += OnSaveAll_Click;
    ToolbarCloseTab.Click += OnCloseTab_Click;

    // Aktualisierung
    tabDocuments.Enter += OnTabDocuments_Enter;
    FileMenu.DropDownOpening += OnFileMenu_DropDownOpening;

    RefreshFileCommands();
  }

  #region File Menu Event Handlers

  private void OnNewPrompt_Click(object? sender, EventArgs e)
  {
    _documents.NewPrompt();
  }

  private async void OnNewMap_Click(object? sender, EventArgs e)
  {
    await RunProjectCommandAsync(NewMapAsync);
  }

  private async void OnNewProject_Click(object? sender, EventArgs e)
  {
    await RunProjectCommandAsync(CreateProjectAsync);
  }

  private async void OnAddProject_Click(object? sender, EventArgs e)
  {
    await RunProjectCommandAsync(AddProjectAsync);
  }

  private async void OnOpenMap_Click(object? sender, EventArgs e)
  {
    await RunProjectCommandAsync(SelectAndOpenMapAsync);
  }

  private async void OnCloseMap_Click(object? sender, EventArgs e)
  {
    await RunProjectCommandAsync(CloseMapAsync);
  }

  private async void OnSave_Click(object? sender, EventArgs e)
  {
    await RunProjectCommandAsync(SaveCurrentAsync);
  }

  private async void OnSaveAs_Click(object? sender, EventArgs e)
  {
    await RunProjectCommandAsync(SaveCurrentAsAsync);
  }

  private async void OnSaveAll_Click(object? sender, EventArgs e)
  {
    await RunProjectCommandAsync(SaveAllAsync);
  }

  #endregion

  #region Event Handlers

  private void OnOpenFile_Click(object? sender, EventArgs e)
  {
    using var dialog = new OpenFileDialog
    {
      Filter = DocumentManager.Filter + "|SYNAPSE-Projektmappen und Projekte|*.synws;*.synproj",
      Title = "Datei öffnen",
      InitialDirectory = GetDefaultDirectory()
    };

    if(dialog.ShowDialog(this) == DialogResult.OK)
      OpenFile(dialog.FileName);
  }

  private void OnCloseTab_Click(object? sender, EventArgs e)
  {
    if(_documents.Active is IDocument doc)
      _documents.Close(doc, GetDefaultDirectory());
  }

  private void OnExit_Click(object? sender, EventArgs e)
  {
    Close();
  }

  private void OnViewExplorer_Click(object? sender, EventArgs e)
  {
    SetExplorerVisible(ViewMenuExplorer.Checked);
  }

  private void OnViewProperties_Click(object? sender, EventArgs e)
  {
    SetPropertiesVisible(ViewMenuProperties.Checked);

    UpdateProperties();
  }

  private void OnViewOutput_Click(object? sender, EventArgs e)
  {
    SetOutputVisible(ViewMenuOutput.Checked);
  }

  private void OnViewRefresh_Click(object? sender, EventArgs e)
  {
    RefreshExplorer();
  }

  private void OnHelpInfo_Click(object? sender, EventArgs e)
  {
    ShowApplicationInfo();
  }

  private void OnTabDocuments_Enter(object? sender, EventArgs e)
  {
    if(!_mapBusy)
      Inspect(_documents.Active);
  }

  private void OnFileMenu_DropDownOpening(object? sender, EventArgs e)
  {
    RefreshFileCommands();
  }

  #endregion

  private async Task AddProjectAsync()
  {
    var path = SelectFile("Projekt hinzufügen", ProjectFilter);

    if(path == null)
      return;

    await _manager.AddProjectAsync(path);

    Inspect(_manager.CurrentWorkspace!.Projects.Last());

    RevealMap();
  }

  private async Task SelectAndOpenMapAsync()
  {
    var path = SelectFile(
      "Projekt oder Projektmappe öffnen",
      "SYNAPSE|*.synws;*.synproj|" +
      "Projektmappen|*.synws|" +
      "Projekte|*.synproj");

    if(path == null)
      return;

    await OpenMapAsync(path);
  }

  private async Task CloseMapAsync()
  {
    if(!await ConfirmMapChangeAsync())
      return;

    _manager.CloseWorkspace(discardChanges: true);
  }

  // Der Fokus auf einer Menüleiste darf den letzten fachlichen Kontext nicht ändern.
  private object? SaveTarget() => _selection switch
  {
    WorkspaceDocument map when map == _manager.CurrentWorkspace => map,
    WorkspaceProject project => project,
    ParticipantSelection person => person.Entry,
    TeamGroup team => team.Entry,
    IDocument doc when _documents.OpenDocuments.Contains(doc) => doc,
    FileSystemInfo => null,
    _ => _documents.Active
  };

  private void RefreshFileCommands()
  {
    if(_manager == null || _documents == null)
      return;

    var target = SaveTarget();

    var name = target switch
    {
      WorkspaceDocument map => Path.GetFileName(map.FilePath) ?? map.Name + ".synws",
      WorkspaceProject entry => entry.Project?.Name,
      IDocument doc when doc.CanSave => doc.Title,
      _ => null
    };

    var label = name?.Replace("&", "&&");

    FileMenuSave.Text = label == null ? "Speichern" : $"{label} speichern";

    FileMenuSaveAs.Text = label == null || target is WorkspaceProject ? "Speichern unter …" : $"{label} speichern unter …";

    ToolbarSave.ToolTipText = FileMenuSave.Text + " (Strg+S)";

    FileMenuSave.Enabled = ToolbarSave.Enabled = !_mapBusy && name != null;

    FileMenuSaveAs.Enabled = FileMenuSave.Enabled && target is not WorkspaceProject;

    FileMenuSaveAll.Enabled = ToolbarSaveAll.Enabled = !_mapBusy &&
      (_manager.IsDirty || _editedProjects.Count > 0 || _documents.OpenDocuments.Any(x => x.IsModified));

    FileMenuCloseMap.Enabled = FileMenuAddProject.Enabled = !_mapBusy && _manager.IsOpen;

    FileMenuCreateNewProject.Enabled = !_mapBusy;
    FileMenuCreateNewProject.Text = _manager.IsOpen ? "Projekt in aktueller Mappe …" : "Projekt …";
  }
}
