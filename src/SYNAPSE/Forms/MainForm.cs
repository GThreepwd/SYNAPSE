using SYNAPSE.Controls;
using SYNAPSE.Documents;
using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Models;
using SYNAPSE.Services.Projects;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Forms;

public partial class MainForm : Form
{
  private readonly DocumentManager _documents;

  private object? _selection;

  public MainForm()
  {
    InitializeComponent();

    _documents = new DocumentManager(this, tabDocuments, Log);
  }

  public MainForm(
    WorkspaceManager manager,
    ProjectService projects) : this()
  {
    _manager = manager;
    _projects = projects;
  }

  protected override void OnLoad(EventArgs e)
  {
    base.OnLoad(e);

    if(DesignMode)
      return;

    explorer.Start();

    explorer.ChooseFolder += ChooseFolder;
    explorer.OpenFile += OpenFile;
    explorer.ActivateDocument += _documents.Activate;
    explorer.CloseDocument += d => _documents.Close(d, explorer.RootPath);
    explorer.Inspect += Inspect;
    explorer.RenameFile += _documents.Rename;
    explorer.Error += Log;

    tabDocuments.MouseClick += (_, _) => SyncDocuments();

    _documents.Changed += SyncDocuments;
    _documents.Saved += () => { if(!_mapBusy) explorer.RefreshFolder(); };
    _documents.ContentChanged += d =>
    {
      if(_selection != d || splitProperties.Panel2Collapsed) 
        return;

      propertyTimer.Stop();
      propertyTimer.Start();
    };

    propertyTimer.Tick += (_, _) =>
    {
      propertyTimer.Stop();

      UpdateProperties();
    };

    Log("SYNAPSE bereit.");

    BindProjectProperties();
    InitializeProjectMenu();
    LoadWorkspace();
  }

  private void SyncDocuments()
  {
    var active = _documents.Active;

    // SaveTo löst Changed aus. Die markierte Projektzeile dabei nicht zum Tab verschieben.
    explorer.ShowDocuments(_documents.OpenDocuments, _writingDocuments ? null : active);

    mnuCloseTab.Enabled = btnClose.Enabled = active != null;

    lblStatus.Text = active == null ? "Bereit" : active.Title + (active.IsModified ? " *" : "");
    lblCount.Text = $"Offene Dokumente   {tabDocuments.TabCount}";

    if(!_writingDocuments) 
      Inspect(active);
  }

  private void Inspect(object? selected)
  {
    propertyTimer.Stop();

    if(selected is ProjectExplorerControl.ProjectText text)
      selected = new FileInfo(text.Path);

    if(selected is FileInfo file && _documents.Find(file.FullName) is IDocument doc)
      selected = doc;

    _selection = selected;

    RefreshFileCommands();

    UpdateProperties();
  }

  private void UpdateProperties()
  {
    if(splitProperties.Panel2Collapsed)
      return;

    propertyGrid.SelectedObject = _selection switch
    {
      IDocument doc => doc.GetProperties(),
      FileSystemInfo item => new FileProperties(item.FullName, item.Name, item is DirectoryInfo),
      Services.Workspaces.WorkspaceDocument map => new MapProperties(map),
      WorkspaceProject { Project: not null } entry => new ProjectProperties(_manager.CurrentWorkspace!, entry),
      TeamGroup team => new TeamProperties(team.Entry.Project!),
      ParticipantSelection participant => new ParticipantProperties(participant, CheckPromptChange),
      WorkspaceProject entry => new { Name = entry.Project?.Name, ID = entry.ProjectId, Datei = entry.FullPath, Status = entry.Status.ToString(), Fehler = entry.Error },
      _ => null
    };
  }

  private void ChooseFolder()
  {
    using var dialog = new FolderBrowserDialog
    {
      Description = "Ordner im Explorer anzeigen",
      UseDescriptionForTitle = true,
      InitialDirectory = explorer.RootPath ?? Path.GetDirectoryName(_documents.Active?.FilePath) ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
    };

    if(dialog.ShowDialog(this) != DialogResult.OK)
      return;

    mnuExplorer.Checked = true;

    SetExplorerVisible(true);

    explorer.OpenFolder(dialog.SelectedPath);

    Log("Ordner – " + dialog.SelectedPath);
  }

  private void OpenFile(string path)
  {
    if(IsProjectFile(path))
    {
      _ = RunProjectCommandAsync(() => OpenMapAsync(path));

      return;
    }

    _documents.OpenText(path);

    if(_documents.Find(path) is IDocument doc)
      Inspect(doc);
  }

  private void Open_Click(object? sender, EventArgs e)
  {
    using var dialog = new OpenFileDialog
    {
      Filter = DocumentManager.Filter + "|SYNAPSE-Projektmappen und Projekte|*.synws;*.synproj",
      Title = "Datei öffnen",
      InitialDirectory = explorer.RootPath ?? string.Empty
    };

    if(dialog.ShowDialog(this) == DialogResult.OK)
      OpenFile(dialog.FileName);
  }

  private void Close_Click(object? sender, EventArgs e)
  {
    if(_documents.Active is IDocument doc)
      _documents.Close(doc, explorer.RootPath);
  }

  protected override void OnFormClosing(FormClosingEventArgs e)
  {
    base.OnFormClosing(e);

    _pendingWorkspace = null;

    if(e.Cancel || DesignMode || !_workspaceReady)
      return;

    if(!CanExitProjectMap())
    {
      e.Cancel = true;
      return;
    }

    _pendingWorkspace = CaptureWorkspace(_documents.Active);
    _pendingWorkspace.LastWorkspacePath = _manager.WorkspaceFilePath;
  }

  private void Log(string message)
    => txtOutput.AppendText($"{DateTime.Now:HH:mm:ss}   {message}{Environment.NewLine}");

  private void New_Click(object? sender, EventArgs e) => _documents.NewPrompt();

  private void Folder_Click(object? sender, EventArgs e) => ChooseFolder();

  private void Exit_Click(object? sender, EventArgs e) => Close();

  private void Refresh_Click(object? sender, EventArgs e)
  {
    explorer.RefreshFolder();

    UpdateProjectMap();
  }

  private void Explorer_Click(object? sender, EventArgs e)
    => SetExplorerVisible(mnuExplorer.Checked);

  private void Output_Click(object? sender, EventArgs e)
    => SetOutputVisible(mnuOutput.Checked);

  private void Properties_Click(object? sender, EventArgs e)
  {
    SetPropertiesVisible(mnuProperties.Checked);

    UpdateProperties();
  }
}
