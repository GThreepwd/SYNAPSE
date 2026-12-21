using SYNAPSE.Forms.PropertyViews;

namespace SYNAPSE.Controls;

public partial class ExplorerControl : UserControl
{
  private bool _sync;
  private bool _allowRename;
  private readonly Font _activeFont;

  internal event Action<string>? OpenFile;
  internal event Action<object?>? Inspect;
  internal event Func<string, string, bool>? RenameFile;
  internal event Action<string>? Error;
  internal event Action? RefreshRequested;

  public ExplorerControl()
  {
    InitializeComponent();

    InitializeIcons();

    _activeFont = new Font(tree.Font, FontStyle.Bold);

    Disposed += OnExplorer_Disposed;
  }

  private void OnExplorer_Disposed(object? sender, EventArgs e)
  {
    _activeFont.Dispose();
  }

  private void OnTree_AfterSelect(object? sender, TreeViewEventArgs e)
  {
    if(!_sync && e.Node != null && e.Action != TreeViewAction.ByMouse)
      Inspect?.Invoke(e.Node.Tag);
  }

  private void OnTree_NodeMouseClick(object? sender, TreeNodeMouseClickEventArgs e)
  {
    if(_sync || e.Node == null)
      return;

    if(e.Button == MouseButtons.Right)
    {
      if(tree.SelectedNode != e.Node)
        tree.SelectedNode = e.Node;
      else
        Inspect?.Invoke(e.Node.Tag);

      return;
    }

    if(e.Button == MouseButtons.Left && tree.SelectedNode == e.Node)
      Inspect?.Invoke(e.Node.Tag);
  }

  private void OnTree_NodeMouseDoubleClick(object? sender, TreeNodeMouseClickEventArgs e)
  {
    // WinForms klappt Zweige beim Doppelklick selbst auf und zu.
    if(e.Button == MouseButtons.Left)
      OpenDocument(e.Node?.Tag);
  }

  private void OnTree_KeyDown(object? sender, KeyEventArgs e)
  {
    if(e.Modifiers != Keys.None)
      return;

    switch(e.KeyCode)
    {
      case Keys.Enter:
        if(!OpenDocument(tree.SelectedNode?.Tag))
          tree.SelectedNode?.Toggle();
        break;

      case Keys.F2:
        BeginRename();
        break;

      case Keys.F5:
        RefreshRequested?.Invoke();
        break;

      default:
        return;
    }

    e.SuppressKeyPress = true;
  }

  private bool OpenDocument(object? item)
  {
    switch(item)
    {
      case FileInfo file:
        OpenFile?.Invoke(file.FullName);
        return true;

      case ProjectText or ParticipantSelection:
        OpenPropertyDocument(item);
        return true;

      default:
        return false;
    }
  }
}
