using SYNAPSE.Forms;
using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Models.Projects;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Controls;

internal enum TeamAction { Create, ImportText, ImportMember, Duplicate, Remove, Up, Down, Toggle, First, Auto }

internal sealed record TeamCommand(WorkspaceProject Entry, TeamAction Action, ParticipantSelection? Source);

internal sealed record TeamGroup(WorkspaceProject Entry);

public partial class ProjectExplorerControl
{
  internal event Func<TeamCommand, Task>? TeamRequested;

  private ContextMenuStrip? _teamMenu;

  private void CreateTeamMenu()
  {
    var menu = new ContextMenuStrip(components);

    _teamMenu = menu;

    menu.Opening += (_, e) =>
    {
      while(menu.Items.Count > 0)
      {
        var previous = menu.Items[0];
        menu.Items.RemoveAt(0);
        previous.Dispose();
      }

      var member = tree.SelectedNode?.Tag as ParticipantSelection;
      var entry = member?.Entry ?? (tree.SelectedNode?.Tag as TeamGroup)?.Entry;

      if(entry?.Project == null || _mapNode?.Tag is not WorkspaceDocument map)
      {
        e.Cancel = true;
        return;
      }

      var project = entry.Project;

      void Add(string text, TeamAction action, bool enabled = true,        ToolStripMenuItem? parent = null, ParticipantSelection? source = null)
      {
        var item = new ToolStripMenuItem(text) { Enabled = enabled };

        item.Click += async (_, _) =>
        {
          if(TeamRequested != null) await TeamRequested(new TeamCommand(entry, action, source ?? member));
        };

        (parent?.DropDownItems ?? menu.Items).Add(item);
      }

      Add("Neuer Teilnehmer …", TeamAction.Create);
      Add("Aus Systemanweisung erstellen …", TeamAction.ImportText);

      var import = new ToolStripMenuItem("Aus anderem Projekt übernehmen");

      foreach(var other in map.Projects)
      {
        if(other == entry || other.Project == null) 
          continue;

        foreach(var p in other.Project.Participants)
          Add($"{other.Project.Name} – {p.Name}".Replace("&", "&&"), TeamAction.ImportMember,
            parent: import, source: new ParticipantSelection(other, p));
      }

      import.Enabled = import.DropDownItems.Count > 0;

      menu.Items.Add(import);
      menu.Items.Add(new ToolStripSeparator());

      var first = project.Dialogue.InitialParticipantId;

      if(member != null)
      {
        var p = member.Participant;
        var index = project.Participants.IndexOf(p);

        menu.Items.Add("Systemanweisung öffnen", null, (_, _) => OpenPropertyDocument(member));

        Add("Duplizieren", TeamAction.Duplicate);
        Add("Nach oben", TeamAction.Up, index > 0);
        Add("Nach unten", TeamAction.Down, index >= 0 && index + 1 < project.Participants.Count);
        Add(p.Enabled ? "Deaktivieren" : "Aktivieren", TeamAction.Toggle, first != p.Id);
        Add("Als Startteilnehmer festlegen", TeamAction.First, p.Enabled && first != p.Id);
      }

      Add("Start automatisch bestimmen", TeamAction.Auto, first != null);

      if(member != null)
      {
        menu.Items.Add(new ToolStripSeparator());

        Add("Aus Projekt entfernen …", TeamAction.Remove);
      }

      e.Cancel = false;
    };
  }

  private static string MemberLabel(ParticipantSelection selection, string path)
  {
    var p = selection.Participant;
    var project = selection.Entry.Project!;
    var first = project.Dialogue.InitialParticipantId ?? project.Participants.FirstOrDefault(x => x.Enabled)?.Id;
    var start = first != p.Id ? "" : project.Dialogue.InitialParticipantId == null ? " (Start automatisch)" : " (Start)";

    return p.Name + start + (p.Enabled ? "" : " (deaktiviert)") + (File.Exists(path) ? "" : " (fehlt)");
  }

  private void PopulateTeam(TreeNode group, WorkspaceProject entry)
  {
    if(_teamMenu == null) 
      CreateTeamMenu();

    var team = entry.Project!.Participants;

    group.Nodes.Clear();
    group.Text = $"Teilnehmer ({team.Count})";
    group.Tag = new TeamGroup(entry);
    group.ContextMenuStrip = _teamMenu;

    foreach(var p in team)
    {
      var selection = new ParticipantSelection(entry, p);
      var path = ParticipantEditor.PromptPath(selection);
      var child = group.Nodes.Add(MemberLabel(selection, path));

      child.Tag = selection;
      child.ContextMenuStrip = _teamMenu;
      child.ToolTipText = path;

      if(!File.Exists(path))
        child.ForeColor = SystemColors.GrayText;
    }
  }

  internal void RefreshTeam(WorkspaceProject entry, ProjectParticipant? selected)
  {
    if(_mapNode == null) 
      return;

    foreach(TreeNode project in _mapNode.Nodes)
    {
      foreach(TreeNode group in project.Nodes)
      {
        if(group.Tag is TeamGroup team && team.Entry == entry)
        {
          PopulateTeam(group, entry);

          group.Expand();

          var index = selected == null ? -1 : entry.Project!.Participants.IndexOf(selected);

          tree.SelectedNode = index < 0 ? group : group.Nodes[index];

          tree.SelectedNode.EnsureVisible();

          Inspect?.Invoke(tree.SelectedNode.Tag);

          return;
        }
      }
    }
  }
}
