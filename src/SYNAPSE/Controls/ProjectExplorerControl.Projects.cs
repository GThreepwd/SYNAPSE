using SYNAPSE.Forms;
using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Controls;

public partial class ProjectExplorerControl
{
  internal event Func<Guid, Task>? ActivateProject;
  internal event Func<WorkspaceProject, Task>? RemoveReference;
  internal event Func<WorkspaceProject, Task>? RepairReference;

  private TreeNode? _mapNode;
  private Font? _activeFont;
  private ContextMenuStrip? _projectCommands;
  private Guid? _displayedMap;

  private void SetupProjectNodes()
  {
    tree.NodeMouseDoubleClick += (_, e) =>
    {
      if(e.Button == MouseButtons.Left)
        OpenPropertyDocument(e.Node?.Tag);
    };

    tree.KeyDown += (_, e) =>
    {
      if(e.KeyCode == Keys.Enter && tree.SelectedNode?.Tag is ProjectText or ParticipantSelection)
      {
        e.SuppressKeyPress = true;

        OpenPropertyDocument(tree.SelectedNode.Tag);
      }
    };

    _activeFont = new Font(tree.Font, FontStyle.Bold);

    var menu = new ContextMenuStrip();

    _projectCommands = menu;

    var activate = menu.Items.Add("Als aktives Projekt festlegen");
    var repair = menu.Items.Add("Projektdatei neu zuordnen …");
    var remove = menu.Items.Add("Aus Projektmappe entfernen");

    WorkspaceProject? selected = null;

    menu.Opening += (_, e) =>
    {
      selected = tree.SelectedNode?.Tag as WorkspaceProject;
      e.Cancel = selected == null;
      activate.Enabled = selected?.Project != null;
    };

    activate.Click += async (_, _) =>
    {
      if(selected != null && ActivateProject != null)
        await ActivateProject(selected.ProjectId);
    };

    repair.Click += async (_, _) =>
    {
      if(selected != null && RepairReference != null)
        await RepairReference(selected);
    };

    remove.Click += async (_, _) =>
    {
      if(selected != null && RemoveReference != null)
        await RemoveReference(selected);
    };

    Disposed += (_, _) =>
    {
      menu.Dispose();

      _activeFont?.Dispose();
    };
  }

  internal void ShowProjectMap(WorkspaceDocument? map)
  {
    if(map == null)
    {
      _mapNode?.Remove();
      _mapNode = null;
      _displayedMap = null;

      return;
    }

    if(_projectCommands == null)
      SetupProjectNodes();

    var expanded = new HashSet<Guid>();

    if(_mapNode != null && _displayedMap == map.Id)
    {
      foreach(TreeNode node in _mapNode.Nodes)
      {
        if(node.IsExpanded && node.Tag is WorkspaceProject previous)
          expanded.Add(previous.ProjectId);
      }
    }

    tree.BeginUpdate();

    try
    {
      _mapNode?.Remove();
      _displayedMap = map.Id;
      _mapNode = new TreeNode(map.Name) { Tag = map, ToolTipText = map.FilePath ?? "Temporäre Projektmappe" };

      tree.Nodes.Insert(0, _mapNode);

      foreach(var entry in map.Projects)
      {
        var label = entry.Project?.Name ?? Path.GetFileNameWithoutExtension(entry.FullPath);

        label += entry.Status switch
        {
          WorkspaceProjectStatus.Missing => " (fehlt)",
          WorkspaceProjectStatus.IdMismatch => " (falsche ID)",
          WorkspaceProjectStatus.Invalid => " (ungültig)",
          WorkspaceProjectStatus.Unavailable => " (nicht verfügbar)",
          _ => ""
        };

        var node = _mapNode.Nodes.Add(label);

        node.Tag = entry;
        node.ContextMenuStrip = _projectCommands;
        node.ToolTipText = entry.FullPath + (entry.Error == null ? "" : Environment.NewLine + entry.Error);

        if(entry.ProjectId == map.ActiveProjectId)
          node.NodeFont = _activeFont;

        if(entry.Project == null)
        {
          node.ForeColor = Color.Firebrick;
          continue;
        }

        var project = entry.Project;
        var root = Path.GetDirectoryName(entry.FullPath)!;

        void Document(TreeNode parent, string title, string relative)
        {
          var file = new FileInfo(Path.Combine(root, relative));
          var child = parent.Nodes.Add(title + (file.Exists ? "" : " (fehlt)"));

          child.ToolTipText = file.FullName;

          if(file.Exists)
            child.Tag = new ProjectText(file.FullName);
          else
            child.ForeColor = SystemColors.GrayText;
        }

        void Folder(string title, string relative)
        {
          var folder = new DirectoryInfo(Path.Combine(root, relative));
          var child = node.Nodes.Add(title);

          child.Tag = folder;
          child.ToolTipText = folder.FullName;

          if(folder.Exists)
            child.Nodes.Add("Laden …");
        }

        Document(node, "Forschungsauftrag", project.Documents.Research);
        Document(node, "Startnachricht", project.Documents.InitialMessage);

        if(project.Documents.Instructions is string instructions)
          Document(node, "Anweisungen", instructions);

        PopulateTeam(node.Nodes.Add("Teilnehmer"), entry);

        Folder("Dokumente", project.Directories.Documents);
        Folder("Dialoge", project.Directories.Sessions);
        Folder("Ergebnisse", project.Directories.Results);
        Folder("Anhänge", project.Directories.Attachments);
        Folder("Exporte", project.Directories.Exports);

        if(entry.ProjectId == map.ActiveProjectId || expanded.Contains(entry.ProjectId))
          node.Expand();
      }

      _mapNode.Expand();
    }
    finally
    {
      tree.EndUpdate();
    }
  }

  private void OpenPropertyDocument(object? tag)
  {
    if(tag is ProjectText text)
      OpenFile?.Invoke(text.Path);

    if(tag is ParticipantSelection participant)
    {
      var path = ParticipantEditor.PromptPath(participant);

      if(File.Exists(path))
        OpenFile?.Invoke(path);
      else
        Error?.Invoke("Systemanweisung fehlt – " + path);
    }
  }

  internal void UpdateProjectLabels(IReadOnlySet<Guid> edited)
  {
    if(_mapNode == null)
      return;

    foreach(TreeNode node in _mapNode.Nodes)
    {
      if(node.Tag is not WorkspaceProject { Project: not null } entry)
        continue;

      node.Text = entry.Project.Name + (edited.Contains(entry.ProjectId) ? " *" : "");

      foreach(TreeNode group in node.Nodes)
      {
        if(group.Tag is not TeamGroup)
          continue;

        foreach(TreeNode child in group.Nodes)
        {
          if(child.Tag is ParticipantSelection selection)
          {
            child.ToolTipText = ParticipantEditor.PromptPath(selection);
            child.ForeColor = File.Exists(child.ToolTipText) ? Color.Empty : SystemColors.GrayText;
            child.Text = MemberLabel(selection, child.ToolTipText);
          }
        }
      }
    }
  }

  internal sealed record ProjectText(string Path);
}
