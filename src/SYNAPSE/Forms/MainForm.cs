using SYNAPSE.Controls;
using SYNAPSE.Documents;
using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Models;
using SYNAPSE.Services.Projects;
using SYNAPSE.Services.Workspaces;

using System.Reflection;
using System.Runtime.InteropServices;

using WorkspaceDocument = SYNAPSE.Services.Workspaces.WorkspaceDocument;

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

    InitializeFileMenu();

    Explorer.OpenFile += OpenFile;
    Explorer.RefreshRequested += RefreshExplorer;
    Explorer.Inspect += Inspect;
    Explorer.RenameFile += _documents.Rename;
    Explorer.Error += Log;

    tabDocuments.MouseClick += OnTabDocuments_MouseClick;
    _documents.Changed += SyncDocuments;
    _documents.Saved += OnDocumentSaved;
    _documents.ContentChanged += OnDocumentContentChanged;
    propertyTimer.Tick += OnPropertyTimer_Tick;

    Log("SYNAPSE bereit.");

    BindProjectProperties();
    InitializeProjectMenu();
    InitializeParticipants();
    LoadWorkspace();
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

  private void SyncDocuments()
  {
    var active = _documents.Active;

    FileMenuCloseTab.Enabled = ToolbarCloseTab.Enabled = active != null;

    lblStatus.Text = active == null ? "Bereit" : active.Title + (active.IsModified ? " *" : "");
    lblCount.Text = $"Offene Dokumente   {tabDocuments.TabCount}";

    if(!_writingDocuments)
      Inspect(active);
  }

  private void Inspect(object? selected)
  {
    propertyTimer.Stop();

    if(selected is ExplorerControl.ProjectText text)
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
      WorkspaceDocument map => new MapProperties(map),
      WorkspaceProject { Project: not null } entry => new ProjectProperties(_manager.CurrentWorkspace!, entry),
      TeamGroup team => new TeamProperties(team.Entry.Project!),
      ParticipantSelection participant => new ParticipantProperties(participant, CheckPromptChange),
      WorkspaceProject entry => new { Name = entry.Project?.Name, ID = entry.ProjectId, Datei = entry.FullPath, Status = entry.Status.ToString(), Fehler = entry.Error },
      _ => null
    };
  }

  private void OnTabDocuments_MouseClick(object? sender, MouseEventArgs e)
  {
    SyncDocuments();
  }

  private void OnDocumentSaved()
  {
    if(_mapBusy)
      _refreshAfterSave = true;
    else
      RefreshExplorer();
  }

  private void OnDocumentContentChanged(IDocument document)
  {
    if(_selection != document || splitProperties.Panel2Collapsed)
      return;

    propertyTimer.Stop();
    propertyTimer.Start();
  }

  private void OnPropertyTimer_Tick(object? sender, EventArgs e)
  {
    propertyTimer.Stop();
    UpdateProperties();
  }

  private void RefreshExplorer()
  {
    if(_mapBusy || IsDisposed)
      return;

    Explorer.ShowProjectMap(_manager.CurrentWorkspace);
    Explorer.UpdateProjectLabels(_editedProjects);
  }

  private Task OpenSelectedMapAsync(string path)
  {
    return OpenMapAsync(path);
  }

  private void OpenFile(string path)
  {
    if(IsProjectFile(path))
    {
      _ = RunProjectCommandAsync(OpenSelectedMapAsync, path);

      return;
    }

    _documents.OpenText(path);

    if(_documents.Find(path) is IDocument doc)
      Inspect(doc);
  }

  private void ShowApplicationInfo()
  {
    var assembly = typeof(MainForm).Assembly;

    var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
      ?? assembly.GetName().Version?.ToString() ?? "Unbekannt";

    MessageBox.Show(this, $"SYNAPSE\nProjektmappen für KI-Dialoge und Forschungsaufträge\n\n" +
      $"Version {version}\n{RuntimeInformation.FrameworkDescription} · {RuntimeInformation.ProcessArchitecture}\n\n" +
      $"Projektmappe: {_manager.CurrentWorkspace?.Name ?? "Keine"}\n" +
      $"Aktives Projekt: {_manager.ActiveProject?.Name ?? "Keines"}",
      "Info zu SYNAPSE", MessageBoxButtons.OK, MessageBoxIcon.Information);
  }

  private string GetDefaultDirectory()
  {
    var workspace = _manager.CurrentWorkspace;

    if(workspace?.ActiveProjectId is Guid projectId)
    {
      foreach(var entry in workspace.Projects)
      {
        if(entry.ProjectId != projectId || entry.Project == null)
          continue;

        var directory = Path.GetDirectoryName(entry.FullPath);

        if(Directory.Exists(directory))
          return directory;
      }
    }

    var documentDirectory = Path.GetDirectoryName(_documents.Active?.FilePath);

    if(Directory.Exists(documentDirectory))
      return documentDirectory;

    return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
  }

  private void Log(string message)
  {
    txtOutput.AppendText($"{DateTime.Now:HH:mm:ss}   {message}{Environment.NewLine}");
  }
}
