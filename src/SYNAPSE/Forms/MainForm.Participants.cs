using SYNAPSE.Controls;
using SYNAPSE.Documents;
using SYNAPSE.Forms.PropertyViews;

namespace SYNAPSE.Forms;

public partial class MainForm
{
  private void InitializeParticipants()
  {
    Explorer.TeamRequested += OnTeamRequestedAsync;
  }

  private Task OnTeamRequestedAsync(TeamCommand command)
  {
    return RunProjectCommandAsync(EditTeamAsync, command);
  }

  private async Task EditTeamAsync(TeamCommand command)
  {
    var entry = command.Entry;

    if(_manager.CurrentWorkspace?.Projects.Contains(entry) != true)
      return;

    if(entry.Project == null)
      return;

    var editor = new ParticipantEditor(entry);
    var source = command.Source;
    var selected = source?.Participant;
    var project = entry.Project;

    switch(command.Action)
    {
      case TeamAction.Create:
      case TeamAction.ImportText:
        {
          string? path = null;

          if(command.Action == TeamAction.ImportText)
          {
            path = SelectFile(
              "Systemanweisung kopieren",
              "Text und Markdown|*.md;*.txt");

            if(path == null)
              return;

            CheckSavedPrompt(path);
          }

          using var form = new NewParticipantDialog(entry, path);

          if(form.ShowDialog(this) != DialogResult.OK)
            return;

          selected = await editor.AddAsync(form.MemberName, form.Provider, form.Model, form.Role, path, fileName: form.FileName);

          break;
        }
      case TeamAction.Duplicate:
      case TeamAction.ImportMember:
        {
          var original = source!.Participant;
          var path = ParticipantEditor.PromptPath(source);

          CheckSavedPrompt(path);

          var name = original.Name;

          for(int i = 1; project.Participants.Any(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)); i++)
            name = original.Name + (i == 1 ? " (Kopie)" : $" (Kopie {i})");

          selected = await editor.AddAsync(
            name,
            original.Provider,
            original.Model,
            original.Role,
            path,
            original.Enabled,
            command.Action == TeamAction.Duplicate ? original : null);

          break;
        }
      case TeamAction.Up:
        {
          editor.Move(selected!, -1);
          break;
        }
      case TeamAction.Down:
        {
          editor.Move(selected!, 1);
          break;
        }
      case TeamAction.Toggle:
        {
          editor.Toggle(selected!);
          break;
        }
      case TeamAction.First:
        {
          editor.SetFirst(selected);
          break;
        }
      case TeamAction.Auto:
        {
          editor.SetFirst(null);
          break;
        }
      case TeamAction.Remove:
        {
          string fallback = string.Empty;

          if(project.Dialogue.InitialParticipantId == selected!.Id)
            fallback = "\nDer erste aktive Teilnehmer übernimmt den Start.";

          var result = MessageBox.Show(
            this,
            $"«{selected.Name}» aus «{project.Name}» entfernen?\n" +
            "Die Systemanweisung bleibt auf dem Datenträger." + fallback,
            "SYNAPSE",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

          if(result != DialogResult.Yes)
            return;

          var index = project.Participants.IndexOf(selected);

          editor.Remove(selected);

          if(project.Participants.Count == 0)
            selected = null;
          else
            selected = project.Participants[Math.Min(index, project.Participants.Count - 1)];

          break;
        }
      default:
        return;
    }

    MarkProjectChanges(entry);

    Explorer.RefreshTeam(entry, selected);

    Log($"Teilnehmerliste geändert – {project.Name} ({project.Participants.Count})");
  }

  private void CheckPromptChange(string source, string target)
  {
    CheckSavedPrompt(source);

    if(_documents.Find(target) != null)
      throw new IOException("Die Zieldatei ist bereits im Editor geöffnet.");

    var tab = _documents.Find(source);

    if(tab == null || _selection is not ParticipantSelection selection)
      return;

    // Nach PropertyValueChanged aktualisieren, damit die Änderung dem Teilnehmer zugeordnet bleibt.
    BeginInvoke(new Action<IDocument, ParticipantSelection, string, string>(ApplyPromptRename),
      tab, selection, source, target);
  }

  private void ApplyPromptRename(IDocument tab, ParticipantSelection selection, string source, string target)
  {
    if(IsDisposed || tab.IsModified || _documents.Find(source) != tab || _documents.Find(target) != null ||
      !string.Equals(ParticipantEditor.PromptPath(selection), target, StringComparison.OrdinalIgnoreCase) ||
      !File.Exists(target))
      return;

    var previous = _selection;

    tab.FileRenamed(target);

    Inspect(previous);
  }

  private void CheckSavedPrompt(string path)
  {
    if(_documents.Find(path)?.IsModified == true)
      throw new InvalidOperationException("Bitte die geänderte Systemanweisung vor dem Kopieren speichern.");
  }
}
