using SYNAPSE.Controls;
using SYNAPSE.Documents;
using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Services.Workspaces;

using System.Reflection;
using System.Runtime.InteropServices;

namespace SYNAPSE.Forms;

public partial class MainForm
{
  private void InitializeFileMenu()
  {
    void Bind(ToolStripItem item, Func<Task> action) =>
      item.Click += async (_, _) => await RunProjectCommandAsync(action);

    mnuNewMap.Click += OnNewMap_Click;
    mnuNewProject.Click += OnNewProject_Click;
    mnuAddProject.Click += OnAddProject_Click;

    Bind(mnuOpenMap, ChooseMapAsync);
    Bind(btnFolder, ChooseMapAsync);
    Bind(mnuCloseMap, async () =>
    {
      if(await ConfirmMapChangeAsync()) 
        _manager.CloseWorkspace(discardChanges: true);
    });

    void BindSave(ToolStripItem item, bool saveAs)
    {
      item.Click += async (_, _) =>
      {
        var target = SaveTarget();

        await RunProjectCommandAsync(() => SaveSelectionAsync(target, saveAs));
      };
    }

    BindSave(mnuSave, false);
    BindSave(ToolbarSave, false);
    BindSave(mnuSaveAs, true);

    Bind(mnuSaveAll, () => SaveSessionAsync(true));
    Bind(ToolbarSaveAll, () => SaveSessionAsync(true));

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
    var path = SelectFile("Projekt hinzufügen", ProjectFilter);

    if(path == null)
      return;

    await _manager.AddProjectAsync(path);

    Inspect(_manager.CurrentWorkspace!.Projects.Last());

    RevealMap();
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

    mnuSave.Text = label == null ? "Speichern" : $"{label} speichern";

    mnuSaveAs.Text = label == null || target is WorkspaceProject
      ? "Speichern unter …" : $"{label} speichern unter …";

    ToolbarSave.ToolTipText = mnuSave.Text + " (Strg+S)";

    mnuSave.Enabled = ToolbarSave.Enabled = !_mapBusy && name != null;

    mnuSaveAs.Enabled = mnuSave.Enabled && target is not WorkspaceProject;

    mnuSaveAll.Enabled = ToolbarSaveAll.Enabled = !_mapBusy &&
      (_manager.IsDirty || _editedProjects.Count > 0 || _documents.OpenDocuments.Any(x => x.IsModified));

    mnuCloseMap.Enabled = mnuAddProject.Enabled = !_mapBusy && _manager.IsOpen;

    mnuNewProject.Enabled = !_mapBusy;
    mnuNewProject.Text = _manager.IsOpen ? "Projekt in aktueller Mappe …" : "Projekt …";
  }
}
