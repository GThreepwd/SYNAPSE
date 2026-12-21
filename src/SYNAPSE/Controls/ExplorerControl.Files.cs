using System.ComponentModel;

namespace SYNAPSE.Controls;

public partial class ExplorerControl
{
  private const string Placeholder = "pending";

  private void OnTree_BeforeExpand(object? sender, TreeViewCancelEventArgs e)
  {
    if(e.Node?.Tag is DirectoryInfo directory)
      PopulateIfNeeded(e.Node, directory);
  }

  private void PopulateIfNeeded(TreeNode node, DirectoryInfo directory)
  {
    if(node.Nodes.Count != 1 || node.Nodes[0].Name != Placeholder)
      return;

    node.Nodes.Clear();

    try
    {
      var entries = directory.EnumerateFileSystemInfos()
        .OrderBy(item => item is not DirectoryInfo)
        .ThenBy(item => item.Name, StringComparer.CurrentCultureIgnoreCase);

      foreach(var entry in entries)
      {
        var child = node.Nodes.Add(entry.Name);

        child.Name = node.Name + "/item/" + entry.Name;
        child.Tag = entry;

        SetIcon(child, FileIcon(entry));

        child.ToolTipText = entry.FullName;
        child.ContextMenuStrip = fileMenu;

        if(entry is DirectoryInfo)
          child.Nodes.Add(Placeholder, "Laden …");
      }
    }
    catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
    {
      Error?.Invoke(ex.Message);

      SetIcon(node.Nodes.Add("Nicht verfügbar – F5 zum Aktualisieren"), "Warning");
    }
  }

  private void OnFileMenu_Opening(object? sender, CancelEventArgs e)
  {
    var node = tree.SelectedNode;
    var item = node?.Tag;

    e.Cancel = item is not (FileInfo or DirectoryInfo or ProjectText);

    fileOpen.Visible = item is FileInfo or ProjectText;
    fileRename.Visible = item is FileInfo;
    fileToggle.Visible = item is DirectoryInfo;
    fileToggle.Text = node?.IsExpanded == true ? "Einklappen" : "Aufklappen";
  }

  private void OnFileOpen_Click(object? sender, EventArgs e)
  {
    OpenDocument(tree.SelectedNode?.Tag);
  }

  private void OnFileToggle_Click(object? sender, EventArgs e)
  {
    tree.SelectedNode?.Toggle();
  }

  private void OnFileRefresh_Click(object? sender, EventArgs e)
  {
    RefreshRequested?.Invoke();
  }

  private void OnFileRename_Click(object? sender, EventArgs e)
  {
    BeginRename();
  }

  private void BeginRename()
  {
    if(tree.SelectedNode?.Tag is not FileInfo)
      return;

    tree.Focus();

    _allowRename = true;

    try
    {
      tree.SelectedNode.BeginEdit();
    }
    finally
    {
      _allowRename = false;
    }
  }

  private void OnTree_BeforeLabelEdit(object? sender, NodeLabelEditEventArgs e)
  {
    e.CancelEdit = !_allowRename || e.Node?.Tag is not FileInfo;
  }

  private void OnTree_AfterLabelEdit(object? sender, NodeLabelEditEventArgs e)
  {
    e.CancelEdit = true;

    if(e.Node?.Tag is not FileInfo file || e.Label is not string name || file.Name == name)
      return;

    // Erst nach Ende der nativen Bearbeitung auf dem UI-Thread umbenennen.
    BeginInvoke(new Action<TreeNode, string>(RenameNode), e.Node, name);
  }

  private void RenameNode(TreeNode node, string name)
  {
    if(IsDisposed || node.TreeView != tree || node.Parent == null || node.Tag is not FileInfo file)
      return;

    var key = node.Parent.Name + "/item/" + name;

    if(RenameFile?.Invoke(file.FullName, name) != true)
      return;

    RefreshRequested?.Invoke();

    if(_mapNode != null && FindNode(_mapNode, key) is TreeNode renamed)
    {
      tree.SelectedNode = renamed;

      renamed.EnsureVisible();
    }
  }
}
