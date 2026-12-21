using SYNAPSE.Forms;
using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Models.Projects;
using SYNAPSE.Services.Workspaces;

using System.ComponentModel;

namespace SYNAPSE.Controls;

internal enum TeamAction { Create, ImportText, ImportMember, Duplicate, Remove, Up, Down, Toggle, First, Auto }

internal sealed record TeamCommand(WorkspaceProject Entry, TeamAction Action, ParticipantSelection? Source);

internal sealed record TeamGroup(WorkspaceProject Entry);

public partial class ExplorerControl
{
  internal event Func<TeamCommand, Task>? TeamRequested;

  private void OnTeamMenu_Opening(object? sender, CancelEventArgs e)
  {
    var member = tree.SelectedNode?.Tag as ParticipantSelection;
    var entry = member?.Entry ?? (tree.SelectedNode?.Tag as TeamGroup)?.Entry;

    if(entry?.Project == null || _mapNode?.Tag is not WorkspaceDocument map)
    {
      e.Cancel = true;
      return;
    }

    PopulateImportMenu(map, entry);

    var first = entry.Project.Dialogue.InitialParticipantId;

    teamAuto.Enabled = first != null;
    teamOpen.Visible = teamDuplicate.Visible = member != null;
    teamUp.Visible = teamDown.Visible = member != null;
    teamToggle.Visible = teamFirst.Visible = member != null;
    teamRemoveSeparator.Visible = teamRemove.Visible = member != null;

    if(member == null)
      return;

    var p = member.Participant;
    var index = entry.Project.Participants.IndexOf(p);

    teamUp.Enabled = index > 0;
    teamDown.Enabled = index >= 0 && index + 1 < entry.Project.Participants.Count;
    teamToggle.Text = p.Enabled ? "Deaktivieren" : "Aktivieren";
    teamToggle.Enabled = first != p.Id;
    teamFirst.Enabled = p.Enabled && first != p.Id;
  }

  // Nur die Quellen für den Import hängen vom Inhalt der Mappe ab.
  private void PopulateImportMenu(WorkspaceDocument map, WorkspaceProject entry)
  {
    var items = teamImportMember.DropDownItems;

    while(items.Count > 0)
    {
      var old = items[0];
      items.RemoveAt(0);
      old.Dispose();
    }

    foreach(var other in map.Projects)
    {
      if(other == entry || other.Project == null)
        continue;

      foreach(var p in other.Project.Participants)
      {
        var item = new ToolStripMenuItem($"{other.Project.Name} – {p.Name}".Replace("&", "&&"));
        item.Tag = new TeamCommand(entry, TeamAction.ImportMember, new ParticipantSelection(other, p));
        item.Click += OnTeamImportMember_Click;
        items.Add(item);
      }
    }

    teamImportMember.Enabled = items.Count > 0;
  }

  private async void OnTeamImportMember_Click(object? sender, EventArgs e)
  {
    if(sender is ToolStripMenuItem { Tag: TeamCommand command } && TeamRequested != null)
      await TeamRequested(command);
  }

  private void OnTeamOpen_Click(object? sender, EventArgs e)
  {
    OpenPropertyDocument(tree.SelectedNode?.Tag);
  }

  private Task RequestTeamActionAsync(TeamAction action)
  {
    var member = tree.SelectedNode?.Tag as ParticipantSelection;
    var entry = member?.Entry ?? (tree.SelectedNode?.Tag as TeamGroup)?.Entry;

    if(entry?.Project == null || TeamRequested == null)
      return Task.CompletedTask;

    if(member == null && action is not (TeamAction.Create or TeamAction.ImportText or TeamAction.Auto))
      return Task.CompletedTask;

    return TeamRequested(new TeamCommand(entry, action, member));
  }

  private async void OnTeamCreate_Click(object? sender, EventArgs e)
  {
    await RequestTeamActionAsync(TeamAction.Create);
  }

  private async void OnTeamImportText_Click(object? sender, EventArgs e)
  {
    await RequestTeamActionAsync(TeamAction.ImportText);
  }

  private async void OnTeamDuplicate_Click(object? sender, EventArgs e)
  {
    await RequestTeamActionAsync(TeamAction.Duplicate);
  }

  private async void OnTeamUp_Click(object? sender, EventArgs e)
  {
    await RequestTeamActionAsync(TeamAction.Up);
  }

  private async void OnTeamDown_Click(object? sender, EventArgs e)
  {
    await RequestTeamActionAsync(TeamAction.Down);
  }

  private async void OnTeamToggle_Click(object? sender, EventArgs e)
  {
    await RequestTeamActionAsync(TeamAction.Toggle);
  }

  private async void OnTeamFirst_Click(object? sender, EventArgs e)
  {
    await RequestTeamActionAsync(TeamAction.First);
  }

  private async void OnTeamAuto_Click(object? sender, EventArgs e)
  {
    await RequestTeamActionAsync(TeamAction.Auto);
  }

  private async void OnTeamRemove_Click(object? sender, EventArgs e)
  {
    await RequestTeamActionAsync(TeamAction.Remove);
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
    var team = entry.Project!.Participants;

    group.Name = group.Parent!.Name + "/team";
    group.Nodes.Clear();
    group.Text = $"Teilnehmer ({team.Count})";
    group.Tag = new TeamGroup(entry);

    SetIcon(group, "Team");

    group.ContextMenuStrip = teamMenu;

    foreach(var p in team)
    {
      var selection = new ParticipantSelection(entry, p);
      var path = ParticipantEditor.PromptPath(selection);
      var child = group.Nodes.Add(MemberLabel(selection, path));

      child.Name = group.Name + "/" + p.Id;
      child.Tag = selection;

      SetIcon(child, ParticipantIcon(selection, path));

      child.ContextMenuStrip = teamMenu;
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

          var target = index < 0 ? group : group.Nodes[index];

          if(tree.SelectedNode == target)
            Inspect?.Invoke(target.Tag);
          else
            tree.SelectedNode = target;

          target.EnsureVisible();

          return;
        }
      }
    }
  }
}
