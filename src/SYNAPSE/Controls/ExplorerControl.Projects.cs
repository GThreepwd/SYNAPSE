using SYNAPSE.Forms;
using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Services.Workspaces;

using System.ComponentModel;

namespace SYNAPSE.Controls;

public partial class ExplorerControl
{
  internal event Func<Guid, Task>? ActivateProject;
  internal event Func<WorkspaceProject, Task>? RemoveReference;
  internal event Func<WorkspaceProject, Task>? RepairReference;

  private TreeNode? _mapNode;
  private void OnProjectMenu_Opening(object? sender, CancelEventArgs e)
  {
    var entry = tree.SelectedNode?.Tag as WorkspaceProject;
    e.Cancel = entry == null;
    projectActivate.Enabled = entry?.Project != null;
  }

  private async void OnProjectActivate_Click(object? sender, EventArgs e)
  {
    if(tree.SelectedNode?.Tag is WorkspaceProject entry && ActivateProject != null)
      await ActivateProject(entry.ProjectId);
  }

  private async void OnProjectRepair_Click(object? sender, EventArgs e)
  {
    if(tree.SelectedNode?.Tag is WorkspaceProject entry && RepairReference != null)
      await RepairReference(entry);
  }

  private async void OnProjectRemove_Click(object? sender, EventArgs e)
  {
    if(tree.SelectedNode?.Tag is WorkspaceProject entry && RemoveReference != null)
      await RemoveReference(entry);
  }

  /// <summary>
  /// Erstellt die Projektansicht. Stabile Schlüssel erhalten den Zustand
  /// auch bei geänderten Namen, Teilnehmerzahlen und Speichermarkierungen.
  /// </summary>
  internal void ShowProjectMap(WorkspaceDocument? map)
  {
    var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var selection = tree.SelectedNode?.Name;

    if(_mapNode != null)
      RememberExpansion(_mapNode, keys);
    else if(map != null && _pendingExpansion != null)
      keys = _pendingExpansion;

    _sync = true;
    tree.BeginUpdate();

    try
    {
      tree.Nodes.Clear();
      _mapNode = null;

      if(map == null)
        return;

      _pendingExpansion = null;

      var root = tree.Nodes.Add(map.Name);

      _mapNode = root;

      root.Name = StatePrefix + map.Id;
      root.Tag = map;

      SetIcon(root, "Workspace");

      root.ToolTipText = map.FilePath ?? "Temporäre Projektmappe";

      foreach(var entry in map.Projects)
        AddProjectNode(root, entry, entry.ProjectId == map.ActiveProjectId);

      if(keys.Contains(root.Name + "/state"))
      {
        ApplyExpansion(root, keys);
      }
      else
      {
        root.Expand();

        foreach(TreeNode project in root.Nodes)
        {
          if(project.Tag is WorkspaceProject entry && entry.ProjectId == map.ActiveProjectId)
            project.Expand();
        }
      }

      if(!string.IsNullOrEmpty(selection) && FindNode(root, selection) is TreeNode previous)
        tree.SelectedNode = previous;
    }
    finally
    {
      tree.EndUpdate();
      _sync = false;
    }
  }

  private void AddProjectNode(TreeNode parent, WorkspaceProject entry, bool active)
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

    var node = parent.Nodes.Add(label);

    node.Tag = entry;

    SetIcon(node, entry.Project == null ? "Warning" : active ? "ProjectActive" : "Project");

    node.Name = parent.Name + "/project/" + entry.ProjectId;
    node.ContextMenuStrip = projectMenu;
    node.ToolTipText = entry.FullPath + (entry.Error == null ? "" : Environment.NewLine + entry.Error);

    if(active)
      node.NodeFont = _activeFont;

    if(entry.Project == null)
    {
      node.ForeColor = Color.Firebrick;
      return;
    }

    var project = entry.Project;
    var root = Path.GetDirectoryName(entry.FullPath)!;

    AddDocumentNode(node, "research", "Forschungsauftrag", root, project.Documents.Research);
    AddDocumentNode(node, "initial", "Startnachricht", root, project.Documents.InitialMessage);

    if(project.Documents.Instructions is string instructions)
      AddDocumentNode(node, "instructions", "Anweisungen", root, instructions);

    PopulateTeam(node.Nodes.Add("Teilnehmer"), entry);

    AddFolderNode(node, "documents", "Dokumente", root, project.Directories.Documents);
    AddFolderNode(node, "sessions", "Dialoge", root, project.Directories.Sessions);
    AddFolderNode(node, "results", "Ergebnisse", root, project.Directories.Results);
    AddFolderNode(node, "attachments", "Anhänge", root, project.Directories.Attachments);
    AddFolderNode(node, "exports", "Exporte", root, project.Directories.Exports);
  }

  private void AddDocumentNode(TreeNode parent, string key, string title, string root, string relative)
  {
    var file = new FileInfo(Path.Combine(root, relative));
    var child = parent.Nodes.Add(title + (file.Exists ? "" : " (fehlt)"));

    child.Name = parent.Name + "/" + key;
    child.ToolTipText = file.FullName;

    SetIcon(child, !file.Exists ? "FileMissing" : key switch
    {
      "research" => "Research",
      "initial" => "InitialMessage",
      _ => "Instructions"
    });

    if(file.Exists)
    {
      child.Tag = new ProjectText(file.FullName);
      child.ContextMenuStrip = fileMenu;
    }
    else
      child.ForeColor = SystemColors.GrayText;
  }

  private void AddFolderNode(TreeNode parent, string key, string title, string root, string relative)
  {
    var folder = new DirectoryInfo(Path.Combine(root, relative));
    var child = parent.Nodes.Add(title);

    child.Name = parent.Name + "/" + key;
    child.Tag = folder;

    SetIcon(child, key switch
    {
      "documents" => "Documents",
      "sessions" => "Dialogues",
      "results" => "Results",
      "attachments" => "Attachments",
      "exports" => "Exports",
      _ => "FolderClosed"
    });

    child.ToolTipText = folder.FullName;
    child.ContextMenuStrip = fileMenu;

    if(folder.Exists)
      child.Nodes.Add(Placeholder, "Laden …");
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

            SetIcon(child, ParticipantIcon(selection, child.ToolTipText));
          }
        }
      }
    }
  }

  internal sealed record ProjectText(string Path);
}
