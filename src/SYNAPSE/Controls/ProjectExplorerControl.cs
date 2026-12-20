using SYNAPSE.Documents;

using System.ComponentModel;

namespace SYNAPSE.Controls;

public partial class ProjectExplorerControl : UserControl
{
  private readonly TreeNode _documents = new("Offene Dokumente");
  private readonly TreeNode _folder = new("Ordner öffnen …");

  private bool _sync;
  private bool _allowRename;

  internal event Action? ChooseFolder;
  internal event Action<string>? OpenFile;
  internal event Action<IDocument>? ActivateDocument;
  internal event Action<IDocument>? CloseDocument;
  internal event Action<object?>? Inspect;
  internal event Func<string, string, bool>? RenameFile;
  internal event Action<string>? Error;

  public ProjectExplorerControl()
  {
    InitializeComponent();
  }

  internal string? RootPath => (_folder.Tag as DirectoryInfo)?.FullName;

  internal void Start()
  {
    tree.Nodes.AddRange(new[] { _documents, _folder });

    tree.BeforeExpand += (_, e) =>
    {
      if(e.Node?.Tag is DirectoryInfo directory && e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Tag == null)
        Populate(e.Node, directory, null);
    };

    tree.AfterSelect += (_, e) =>
    {
      if(_sync || e.Node == null)
        return;

      Inspect?.Invoke(e.Node.Tag);
    };

    tree.NodeMouseClick += (_, e) =>
    {
      if(e.Node == null)
        return;

      if(e.Button == MouseButtons.Right)
        tree.SelectedNode = e.Node;

      if(e.Button == MouseButtons.Left && e.Node.IsSelected)
      {
        if(e.Node.Tag is IDocument doc)
          ActivateDocument?.Invoke(doc);

        Inspect?.Invoke(e.Node.Tag);
      }
    };

    tree.NodeMouseDoubleClick += (_, e) =>
    {
      if(e.Button == MouseButtons.Left && e.Node != null && e.Node.Tag is not DirectoryInfo) OpenSelected();
    };

    tree.KeyDown += (_, e) =>
    {
      if(e.KeyCode == Keys.Enter)
        OpenSelected();
      else if(e.KeyCode == Keys.F2)
        BeginRename();
      else return;

      e.SuppressKeyPress = true;
    };

    tree.BeforeLabelEdit += (_, e) => e.CancelEdit = !_allowRename || e.Node?.Tag is not FileInfo;
    tree.AfterLabelEdit += FinishRename;

    commands.Opening += BuildMenu;
  }

  private void BuildMenu(object? sender, CancelEventArgs e)
  {
    while(commands.Items.Count > 0)
    {
      var old = commands.Items[0];

      commands.Items.RemoveAt(0);

      old.Dispose();
    }

    var item = tree.SelectedNode?.Tag;

    if(item is IDocument doc)
    {
      commands.Items.Add("Aktivieren", null, (_, _) => ActivateDocument?.Invoke(doc));
      commands.Items.Add("Tab schliessen", null, (_, _) => CloseDocument?.Invoke(doc));
    }

    if(item is FileInfo)
    {
      commands.Items.Add("Öffnen", null, (_, _) => OpenSelected());
      commands.Items.Add("Umbenennen (F2)", null, (_, _) => BeginRename());
    }

    if(item is DirectoryInfo)
      commands.Items.Add(tree.SelectedNode!.IsExpanded ? "Einklappen" : "Aufklappen", null,
        (_, _) => tree.SelectedNode?.Toggle());

    if(commands.Items.Count > 0)
      commands.Items.Add(new ToolStripSeparator());

    commands.Items.Add("Ordner öffnen …", null, (_, _) => ChooseFolder?.Invoke());
    commands.Items.Add("Aktualisieren (F5)", null, (_, _) => RefreshFolder());

    e.Cancel = false;
  }

  private void OpenSelected()
  {
    var node = tree.SelectedNode;

    if(node?.Tag is FileInfo file)
      OpenFile?.Invoke(file.FullName);
    else if(node?.Tag is IDocument doc)
      ActivateDocument?.Invoke(doc);
    else if(node == _folder && RootPath == null)
      ChooseFolder?.Invoke();
    else
      node?.Toggle();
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

  private void FinishRename(object? sender, NodeLabelEditEventArgs e)
  {
    e.CancelEdit = true;

    if(e.Node?.Tag is not FileInfo file || e.Label is not string name || file.Name == name)
      return;

    // Erst nach Abschluss des nativen Editiervorgangs den Baum neu aufbauen.
    BeginInvoke(new Action(() =>
    {
      if(RenameFile?.Invoke(file.FullName, name) == true)
        RefreshFolder(Path.Combine(file.DirectoryName!, name));
    }));
  }

  internal void ShowDocuments(IEnumerable<IDocument> documents, IDocument? active)
  {
    _sync = true;

    tree.BeginUpdate();

    try
    {
      var nodes = _documents.Nodes;
      int index = 0;

      foreach(var doc in documents)
      {
        var n = index < nodes.Count ? nodes[index] : nodes.Add(doc.Title);

        n.Tag = doc;
        n.Text = doc.Title + (doc.IsModified ? " *" : "");
        n.ToolTipText = doc.FilePath ?? doc.Title;

        if(doc == active)
          tree.SelectedNode = n;

        index++;
      }

      while(nodes.Count > index)
        nodes.RemoveAt(nodes.Count - 1);

      if(index > 0)
        _documents.Expand();
    }
    finally
    {
      tree.EndUpdate();
      _sync = false;
    }
  }

  internal void OpenFolder(string path)
  {
    var dir = new DirectoryInfo(path);

    _folder.Tag = dir;
    _folder.Text = dir.Name;
    _folder.ToolTipText = dir.FullName;

    RefreshFolder(dir.FullName, true);

    _folder.Expand();
  }

  internal void RefreshFolder(string? selectPath = null, bool reset = false)
  {
    if(_folder.Tag is not DirectoryInfo root)
      return;

    var expanded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    if(!reset)
      Remember(_folder, expanded);

    selectPath ??= (tree.SelectedNode?.Tag as FileSystemInfo)?.FullName;

    _sync = true;

    tree.BeginUpdate();

    try
    {
      Populate(_folder, root, expanded);

      if(reset || expanded.Contains(root.FullName))
        _folder.Expand();

      if(selectPath != null)
        tree.SelectedNode = FindNode(_folder, selectPath) ?? _folder;
    }
    finally
    {
      tree.EndUpdate();
      _sync = false;
    }

    Inspect?.Invoke(tree.SelectedNode?.Tag);
  }

  private static void Remember(TreeNode node, HashSet<string> expanded)
  {
    if(node.Tag is not DirectoryInfo dir || !node.IsExpanded)
      return;

    expanded.Add(dir.FullName);

    foreach(TreeNode child in node.Nodes)
      Remember(child, expanded);
  }

  private static TreeNode? FindNode(TreeNode node, string path)
  {
    if(node.Tag is FileSystemInfo info && string.Equals(info.FullName, path, StringComparison.OrdinalIgnoreCase))
      return node;

    foreach(TreeNode child in node.Nodes)
      if(FindNode(child, path) is TreeNode match)
        return match;

    return null;
  }

  private void Populate(TreeNode node, DirectoryInfo dir, HashSet<string>? expanded)
  {
    node.Nodes.Clear();

    try
    {
      foreach(var entry in dir.EnumerateFileSystemInfos()
        .OrderBy(i => i is not DirectoryInfo).ThenBy(i => i.Name, StringComparer.CurrentCultureIgnoreCase))
      {
        var child = new TreeNode(entry.Name) { Tag = entry, ToolTipText = entry.FullName };

        node.Nodes.Add(child);

        if(entry is not DirectoryInfo sub)
          continue;

        if(expanded?.Contains(sub.FullName) == true)
        {
          Populate(child, sub, expanded);
          child.Expand();
        }
        else
          child.Nodes.Add("Laden …");
      }
    }
    catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
    {
      Error?.Invoke(ex.Message);

      node.Nodes.Add("Nicht verfügbar – F5 zum Aktualisieren");
    }
  }
}
