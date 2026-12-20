using SYNAPSE.Controls;
using SYNAPSE.Documents;
using SYNAPSE.Models;

using System.Text.Json;

namespace SYNAPSE.Forms;

public partial class MainForm
{
  private WorkspaceSettings _layout = new();
  private WorkspaceSettings? _pendingWorkspace;

  private bool _workspaceReady;
  private bool _wasMaximized;
  private bool _restoreLayout;

  private void LoadWorkspace()
  {
    var saved = WorkspaceSettings.Load(WorkspaceSettings.SettingsPath, Log);

    if(saved == null)
    {
      _documents.NewPrompt();
      _workspaceReady = true;
      return;
    }

    _layout = saved;
    _restoreLayout = true;

    RestoreWindow(saved);

    explorer.RestoreExplorer(saved);

    RestoreDocuments(saved);

    _workspaceReady = true;

    Log($"Arbeitsumgebung geladen – {tabDocuments.TabCount} Tab(s).");
  }

  private void RestoreWindow(WorkspaceSettings state)
  {
    if(state.Width > 0 && state.Height > 0)
    {
      var monitor = Screen.AllScreens.FirstOrDefault(s => s.DeviceName == state.Monitor)
                    ?? Screen.FromPoint(new Point(state.Left, state.Top));
      StartPosition = FormStartPosition.Manual;
      Bounds = state.FitBounds(monitor.WorkingArea, MinimumSize, Size);
    }

    WindowState = state.Maximized ? FormWindowState.Maximized : FormWindowState.Normal;

    _wasMaximized = state.Maximized;
  }

  protected override void OnResize(EventArgs e)
  {
    base.OnResize(e);

    if(WindowState != FormWindowState.Minimized)
      _wasMaximized = WindowState == FormWindowState.Maximized;
  }

  protected override void OnShown(EventArgs e)
  {
    base.OnShown(e);

    if(DesignMode || !_workspaceReady)
      return;

    // Jetzt stehen die endgültigen Abmessungen des maximierten Fensters fest.
    if(_restoreLayout)
    {
      mnuExplorer.Checked = _layout.ExplorerVisible;
      mnuProperties.Checked = _layout.PropertiesVisible;
      mnuOutput.Checked = _layout.OutputVisible;
      splitWorkspace.Panel1Collapsed = !_layout.ExplorerVisible;
      splitProperties.Panel2Collapsed = !_layout.PropertiesVisible;
      splitEditor.Panel2Collapsed = !_layout.OutputVisible;

      PerformLayout();

      ApplyPanelSize(splitWorkspace, _layout.ExplorerWidth);
      ApplyPanelSize(splitProperties, _layout.PropertiesWidth);
      ApplyPanelSize(splitEditor, _layout.OutputHeight);
    }

    // Auch beim Schliessen über die Taskleiste die zuletzt sichtbaren Masse behalten.
    RememberPanelSizes();

    splitWorkspace.SplitterMoved += SplitterMoved;
    splitProperties.SplitterMoved += SplitterMoved;
    splitEditor.SplitterMoved += SplitterMoved;

    SyncDocuments();

    if(_restoreLayout)
      explorer.RestoreDocumentGroup(_layout.OpenDocumentsExpanded);

    Inspect(_documents.Active);
    if(_layout.LastWorkspacePath is string path && Path.IsPathFullyQualified(path) && IsProjectFile(path))
      _ = RunProjectCommandAsync(() => OpenMapAsync(path, restore: true));
  }

  private void RestoreDocuments(WorkspaceSettings state)
  {
    IDocument? active = null;

    var opened = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    for(int index = 0; index < state.Documents.Count; index++)
    {
      var entry = state.Documents[index];

      IDocument? doc;

      if(entry.FilePath is string path)
      {
        if(!Path.IsPathFullyQualified(path) || !File.Exists(path))
        {
          Log("Datei übersprungen – " + path);
          continue;
        }

        if(opened.Add(path))
          _documents.OpenText(path);

        doc = _documents.Find(path);
      }
      else if(entry.EmptyPrompt)
      {
        _documents.NewPrompt();

        doc = _documents.Active;
      }
      else
        continue;

      if(doc is PromptDocumentControl editor)
        editor.RestorePosition(entry);

      if(index == state.ActiveTab)
        active = doc;
    }

    if(active != null)
      _documents.Activate(active);
    else if(tabDocuments.TabCount > 0)
      tabDocuments.SelectedIndex = 0;
    else if(state.Documents.Count > 0)
      _documents.NewPrompt();

    SyncDocuments();
  }

  private WorkspaceSettings CaptureWorkspace(IDocument? active)
  {
    var bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;

    if(bounds.Width <= 0 || bounds.Height <= 0)
      bounds = Bounds;

    RememberPanelSizes();

    var result = new WorkspaceSettings
    {
      Left = bounds.Left,
      Top = bounds.Top,
      Width = bounds.Width,
      Height = bounds.Height,
      Monitor = Screen.FromRectangle(bounds).DeviceName,
      Maximized = WindowState == FormWindowState.Maximized || (WindowState == FormWindowState.Minimized && _wasMaximized),
      ExplorerVisible = !splitWorkspace.Panel1Collapsed,
      PropertiesVisible = !splitProperties.Panel2Collapsed,
      OutputVisible = !splitEditor.Panel2Collapsed,
      ExplorerWidth = _layout.ExplorerWidth,
      PropertiesWidth = _layout.PropertiesWidth,
      OutputHeight = _layout.OutputHeight
    };

    explorer.CaptureExplorer(result);

    foreach(var doc in _documents.OpenDocuments)
    {
      if(doc is not PromptDocumentControl editor)
        continue;

      var entry = editor.CapturePosition();

      // Ein mit «Nein» verworfener, namenloser Entwurf bleibt verworfen.
      if(entry.FilePath == null && !entry.EmptyPrompt)
        continue;

      if(ReferenceEquals(active, doc))
        result.ActiveTab = result.Documents.Count;

      result.Documents.Add(entry);
    }

    return result;
  }

  protected override void OnFormClosed(FormClosedEventArgs e)
  {
    // Erst nach bestätigtem Schliessen ersetzen wir die vorherige Sitzung.
    if(_pendingWorkspace != null)
    {
      try
      {
        _pendingWorkspace.Save(WorkspaceSettings.SettingsPath);
      }
      catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException)
      {
        System.Diagnostics.Debug.WriteLine(ex);

        if(e.CloseReason != CloseReason.WindowsShutDown)
          MessageBox.Show("Arbeitsumgebung konnte nicht gespeichert werden.\r\n" + ex.Message,
            "SYNAPSE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }
    base.OnFormClosed(e);
  }

  private static void ApplyPanelSize(SplitContainer split, int logicalSize)
  {
    if(split.Panel1Collapsed || split.Panel2Collapsed)
      return;

    int extent = split.Orientation == Orientation.Vertical ? split.ClientSize.Width : split.ClientSize.Height;
    int desired = WorkspaceSettings.InPixels(logicalSize, split.DeviceDpi);
    int? distance = WorkspaceSettings.SplitDistance(extent - split.SplitterWidth,
      split.Panel1MinSize, split.Panel2MinSize, desired, split.FixedPanel == FixedPanel.Panel1);

    if(distance.HasValue)
      split.SplitterDistance = distance.Value;
  }

  private void SplitterMoved(object? sender, SplitterEventArgs e)
  {
    if(!Disposing && !IsDisposed)
      RememberPanelSizes();
  }

  private void RememberPanelSizes()
  {
    if(WindowState == FormWindowState.Minimized || ClientSize.Width <= 0 || ClientSize.Height <= 0)
      return;

    if(!splitWorkspace.Panel1Collapsed && splitWorkspace.Panel1.Width > 0)
      _layout.ExplorerWidth = WorkspaceSettings.InLogicalUnits(splitWorkspace.Panel1.Width, splitWorkspace.DeviceDpi);

    if(!splitProperties.Panel2Collapsed && splitProperties.Panel2.Width > 0)
      _layout.PropertiesWidth = WorkspaceSettings.InLogicalUnits(splitProperties.Panel2.Width, splitProperties.DeviceDpi);

    if(!splitEditor.Panel2Collapsed && splitEditor.Panel2.Height > 0)
      _layout.OutputHeight = WorkspaceSettings.InLogicalUnits(splitEditor.Panel2.Height, splitEditor.DeviceDpi);
  }

  private void SetExplorerVisible(bool visible)
  {
    if(visible == !splitWorkspace.Panel1Collapsed)
      return;

    RememberPanelSizes();

    int width = _layout.ExplorerWidth;

    splitWorkspace.Panel1Collapsed = !visible;

    if(visible)
      ApplyPanelSize(splitWorkspace, width);
  }

  private void SetPropertiesVisible(bool visible)
  {
    RememberPanelSizes();

    int width = _layout.PropertiesWidth;

    splitProperties.Panel2Collapsed = !visible;

    if(visible)
      ApplyPanelSize(splitProperties, width);
  }

  private void SetOutputVisible(bool visible)
  {
    RememberPanelSizes();

    int height = _layout.OutputHeight;

    splitEditor.Panel2Collapsed = !visible;

    if(visible)
      ApplyPanelSize(splitEditor, height);
  }
}
