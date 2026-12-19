using SYNAPSE.Documents;
using SYNAPSE.Models;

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
    _documents.Saved += () => explorer.RefreshFolder();
    _documents.ContentChanged += d =>
    {
      if(_selection != d || splitProperties.Panel2Collapsed) return;
      propertyTimer.Stop();
      propertyTimer.Start();
    };

    propertyTimer.Tick += (_, _) =>
    {
      propertyTimer.Stop();
      UpdateProperties();
    };

    Log("SYNAPSE bereit.");

    LoadWorkspace();
  }

  private void SyncDocuments()
  {
    var active = _documents.Active;

    explorer.ShowDocuments(_documents.OpenDocuments, active);

    mnuSaveAs.Enabled = active?.CanSave == true;
    mnuClose.Enabled = btnClose.Enabled = active != null;

    lblStatus.Text = active == null ? "Bereit" : active.Title + (active.IsModified ? " *" : "");
    lblCount.Text = $"Offene Dokumente   {tabDocuments.TabCount}";

    Inspect(active);
  }

  private void Inspect(object? selected)
  {
    propertyTimer.Stop();

    if(selected is FileInfo file && _documents.Find(file.FullName) is IDocument doc)
      selected = doc;

    _selection = selected;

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
      _ => null
    };
  }

  private void ChooseFolder()
  {
    using var dialog = new FolderBrowserDialog
    {
      Description = "Projektordner auswählen",
      UseDescriptionForTitle = true,
      InitialDirectory = explorer.RootPath ?? Path.GetDirectoryName(_documents.Active?.FilePath)
        ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
    };

    if(dialog.ShowDialog(this) != DialogResult.OK)
      return;

    mnuExplorer.Checked = true;

    SetExplorerVisible(true);

    explorer.OpenFolder(dialog.SelectedPath);

    Log("Projektordner – " + dialog.SelectedPath);
  }

  private void OpenFile(string path)
  {
    _documents.OpenText(path);

    if(_documents.Find(path) is IDocument doc)
      Inspect(doc);
  }

  private void Open_Click(object? sender, EventArgs e)
  {
    using var dialog = new OpenFileDialog
    {
      Filter = DocumentManager.Filter,
      Title = "Datei öffnen",
      InitialDirectory = explorer.RootPath ?? string.Empty
    };

    if(dialog.ShowDialog(this) == DialogResult.OK)
      OpenFile(dialog.FileName);
  }

  private void SaveAs_Click(object? sender, EventArgs e)
  {
    if(_documents.Active is IDocument doc)
      _documents.SaveAs(doc, explorer.RootPath);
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

    // CanCloseAll aktiviert geänderte Tabs und kann neue Dateinamen vergeben.
    var active = _documents.Active;

    if(!_documents.CanCloseAll(explorer.RootPath))
    {
      e.Cancel = true;
      return;
    }

    _pendingWorkspace = CaptureWorkspace(active);
  }

  private void Log(string message)
    => txtOutput.AppendText($"{DateTime.Now:HH:mm:ss}   {message}{Environment.NewLine}");

  private void New_Click(object? sender, EventArgs e) => _documents.NewPrompt();

  private void Folder_Click(object? sender, EventArgs e) => ChooseFolder();

  private void Exit_Click(object? sender, EventArgs e) => Close();

  private void Refresh_Click(object? sender, EventArgs e) => explorer.RefreshFolder();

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
