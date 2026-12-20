using SYNAPSE.Controls;
using SYNAPSE.Documents;
using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Services.Workspaces;
using System.Reflection;
using System.Runtime.InteropServices;

namespace SYNAPSE.Forms;

public partial class MainForm
{
  private readonly ToolStripMenuItem _save = new("Speichern") { ShortcutKeys = Keys.Control | Keys.S };
  private readonly ToolStripMenuItem _saveAll = new("Alles speichern")    { ShortcutKeys = Keys.Control | Keys.Shift | Keys.S };
  private readonly ToolStripMenuItem _closeMap = new("Projektmappe schliessen");
  private readonly ToolStripMenuItem _addProject = new("Vorhandenes Projekt hinzufügen …");
  private readonly ToolStripMenuItem _newProject = new("Projekt …");
  private readonly ToolStripButton _saveButton = new("Speichern");
  private readonly ToolStripButton _allButton = new("Alles speichern");

  private void InitializeFileMenu()
  {
    void Bind(ToolStripItem item, Func<Task> action) =>
      item.Click += async (_, _) => await RunProjectCommandAsync(action);

    var create = new ToolStripMenuItem("&Neu");
    var open = new ToolStripMenuItem("Ö&ffnen");
    var newMap = new ToolStripMenuItem("Projektmappe …");
    var openMap = new ToolStripMenuItem("Projekt oder Projektmappe …")      { ShortcutKeys = Keys.Control | Keys.Shift | Keys.O };

    mnuFile.DropDownItems.Clear();

    create.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, _newProject, newMap });

    open.DropDownItems.AddRange(new ToolStripItem[] { mnuOpen, openMap });

    mnuFile.DropDownItems.AddRange(new ToolStripItem[]
    {
      create, open, _addProject, new ToolStripSeparator(), mnuClose, _closeMap,
      new ToolStripSeparator(), _save, mnuSaveAs, _saveAll, sepFile, mnuExit
    });

    mnuView.DropDownItems.Add(new ToolStripSeparator());
    mnuView.DropDownItems.Add(mnuFolder);

    toolMain.Items.Insert(toolMain.Items.IndexOf(btnClose), _saveButton);
    toolMain.Items.Insert(toolMain.Items.IndexOf(btnClose), _allButton);

    Bind(newMap, NewMapAsync);
    Bind(_newProject, CreateProjectAsync);
    Bind(_addProject, async () =>
    {
      var path = SelectFile("Projekt hinzufügen", ProjectFilter);
      if(path == null) return;
      await _manager.AddProjectAsync(path);
      Inspect(_manager.CurrentWorkspace!.Projects.Last());
      RevealMap();
    });

    Bind(openMap, ChooseMapAsync);
    Bind(btnFolder, ChooseMapAsync);
    Bind(_closeMap, async () =>
    {
      if(await ConfirmMapChangeAsync()) _manager.CloseWorkspace(discardChanges: true);
    });

    void BindSave(ToolStripItem item, bool saveAs) =>
      item.Click += async (_, _) =>
      {
        var target = SaveTarget();
        await RunProjectCommandAsync(() => SaveSelectionAsync(target, saveAs));
      };

    BindSave(_save, false);
    BindSave(_saveButton, false);
    BindSave(mnuSaveAs, true);

    Bind(_saveAll, () => SaveSessionAsync(true));
    Bind(_allButton, () => SaveSessionAsync(true));

    mnuFile.DropDownOpening += (_, _) => RefreshFileCommands();

    tabDocuments.Enter += (_, _) =>
    {
      if(!_mapBusy) 
        Inspect(_documents.Active);
    };

    var help = new ToolStripMenuItem("&Hilfe");

    help.DropDownItems.Add("Info zu SYNAPSE …", null, (_, _) => ShowApplicationInfo());

    menuMain.Items.Add(help);

    RefreshFileCommands();
  }

  private async Task ChooseMapAsync()
  {
    var path = SelectFile("Projekt oder Projektmappe öffnen",
      "SYNAPSE|*.synws;*.synproj|Projektmappen|*.synws|Projekte|*.synproj");

    if(path != null)
      await OpenMapAsync(path);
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

    _save.Text = label == null ? "Speichern" : $"{label} speichern";

    mnuSaveAs.Text = label == null || target is WorkspaceProject
      ? "Speichern unter …" : $"{label} speichern unter …";

    _saveButton.ToolTipText = _save.Text + " (Strg+S)";

    _save.Enabled = _saveButton.Enabled = !_mapBusy && name != null;

    mnuSaveAs.Enabled = _save.Enabled && target is not WorkspaceProject;

    _saveAll.Enabled = _allButton.Enabled = !_mapBusy &&
      (_manager.IsDirty || _editedProjects.Count > 0 || _documents.OpenDocuments.Any(x => x.IsModified));

    _closeMap.Enabled = _addProject.Enabled = !_mapBusy && _manager.IsOpen;

    _newProject.Enabled = !_mapBusy;
    _newProject.Text = _manager.IsOpen ? "Projekt in aktueller Mappe …" : "Projekt …";
  }
}
