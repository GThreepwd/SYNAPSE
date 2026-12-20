using SYNAPSE.Controls;
using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Forms;

public partial class MainForm
{
  private Task EditTeamAsync(TeamCommand command) => RunProjectCommandAsync(async () =>
  {
    var entry = command.Entry;

    if(_manager.CurrentWorkspace?.Projects.Contains(entry) != true || entry.Project == null)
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
          path = SelectFile("Systemanweisung kopieren", "Text und Markdown|*.md;*.txt");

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

        selected = await editor.AddAsync(name, original.Provider, original.Model, original.Role, path,
          original.Enabled, command.Action == TeamAction.Duplicate ? original : null);

        break;
      }
      case TeamAction.Up: editor.Move(selected!, -1); break;
      case TeamAction.Down: editor.Move(selected!, 1); break;
      case TeamAction.Toggle: editor.Toggle(selected!); break;
      case TeamAction.First: editor.SetFirst(selected); break;
      case TeamAction.Auto: editor.SetFirst(null); break;
      case TeamAction.Remove:
      {
        string fallback = project.Dialogue.InitialParticipantId == selected!.Id
          ? "\nDer erste aktive Teilnehmer übernimmt den Start." : "";

        if(MessageBox.Show(this, $"«{selected.Name}» aus «{project.Name}» entfernen?\n" +
          "Die Systemanweisung bleibt auf dem Datenträger." + fallback, "SYNAPSE",
          MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
          return;

        var index = project.Participants.IndexOf(selected);

        editor.Remove(selected);

        selected = project.Participants.Count == 0 ? null : project.Participants[Math.Min(index, project.Participants.Count - 1)];

        break;
      }
      default: return;
    }

    MarkProjectChanges(entry);

    explorer.RefreshTeam(entry, selected);

    Log($"Teilnehmerliste geändert – {project.Name} ({project.Participants.Count})");
  });

  private void CheckPromptChange(string source, string target)
  {
    CheckSavedPrompt(source);

    if(_documents.Find(target) != null)
      throw new IOException("Die Zieldatei ist bereits im Editor geöffnet.");

    var tab = _documents.Find(source);

    if(tab == null || _selection is not ParticipantSelection selection)
      return;

    // Nach PropertyValueChanged aktualisieren, damit die Änderung dem Teilnehmer zugeordnet bleibt.
    BeginInvoke(new Action(() =>
    {
      if(IsDisposed || tab.IsModified || _documents.Find(source) != tab || _documents.Find(target) != null ||
        !string.Equals(ParticipantEditor.PromptPath(selection), target, StringComparison.OrdinalIgnoreCase) ||
        !File.Exists(target)) return;

      var previous = _selection;

      tab.FileRenamed(target);

      Inspect(previous);
    }));
  }

  private void CheckSavedPrompt(string path)
  {
    if(_documents.Find(path)?.IsModified == true)
      throw new InvalidOperationException("Bitte die geänderte Systemanweisung vor dem Kopieren speichern.");
  }
}

internal sealed class NewParticipantDialog : Form
{
  private readonly TextBox _file = new();
  internal string FileName => _file.Text.Trim();

  private readonly TextBox _name = new();
  private readonly TextBox _role = new();
  private readonly ComboBox _provider = new();
  private readonly ComboBox _model = new();

  internal string MemberName => _name.Text.Trim();
  internal string Role => _role.Text.Trim();
  internal string Provider => _provider.Text.Trim();
  internal string Model => _model.Text.Trim();

  internal NewParticipantDialog(WorkspaceProject entry, string? path)
  {
    var project = entry.Project!;

    Text = "Neuer Teilnehmer – " + project.Name;

    StartPosition = FormStartPosition.CenterParent;
    FormBorderStyle = FormBorderStyle.FixedDialog;
    ShowInTaskbar = MaximizeBox = MinimizeBox = false;
    AutoScaleMode = AutoScaleMode.Font;
    AutoSize = true;
    AutoSizeMode = AutoSizeMode.GrowAndShrink;

    var layout = new TableLayoutPanel
    {
      AutoSize = true, ColumnCount = 2, Padding = new Padding(14), Dock = DockStyle.Fill
    };

    layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
    layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));

    Controls.Add(layout);

    void Field(string title, Control field, int row)
    {
      layout.Controls.Add(new Label { Text = title, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
      field.Dock = DockStyle.Fill;
      layout.Controls.Add(field, 1, row);
    }

    _name.Text = Path.GetFileNameWithoutExtension(path) ?? "";

    Field("Name", _name, 0);
    Field("Rolle", _role, 1);
    Field("Anbieter", _provider, 2);
    Field("Modell", _model, 3);
    Field("Dateiname", _file, 4);

    // Den Ordner nur einmal lesen. Beim Anlegen wird nochmals auf Kollisionen geprüft.
    var existing = ParticipantFiles.Existing(entry);

    void Suggest()
    {
      if(!_file.Modified) 
        _file.Text = ParticipantFiles.Suggest(existing, _name.Text);
    }

    _name.TextChanged += (_, _) => Suggest();

    Suggest();

    _provider.Items.AddRange(ParticipantChoices.Providers(project));

    _provider.TextChanged += (_, _) =>
    {
      _model.Items.Clear();
      _model.Text = "";
      _model.Items.AddRange(ParticipantChoices.Models(project, Provider));
    };

    _provider.SelectedIndex = 0;

    var info = new Label
    {
      AutoSize = true, MaximumSize = new Size(420, 0), Margin = new Padding(3, 10, 3, 10),
      Text = "Modell leer lassen für die Anbietervorgabe. " +
        (path == null ? "Eine leere Systemanweisung wird angelegt." : "Die gewählte Datei wird kopiert.") +
        " Die Datei bleibt auch beim Verwerfen der Projektänderungen erhalten."
    };

    layout.Controls.Add(info, 0, 5);

    layout.SetColumnSpan(info, 2);

    var buttons = new FlowLayoutPanel { AutoSize = true, Anchor = AnchorStyles.Right };
    var ok = new Button { Text = "Hinzufügen", AutoSize = true, Enabled = false };
    var cancel = new Button { Text = "Abbrechen", AutoSize = true, DialogResult = DialogResult.Cancel };

    void ValidateFields() => ok.Enabled = MemberName.Length > 0 && Provider.Length > 0 && FileName.Length > 0;

    _file.TextChanged += (_, _) => ValidateFields();
    _name.TextChanged += (_, _) => ValidateFields();
    _provider.TextChanged += (_, _) => ValidateFields();

    ValidateFields();

    ok.Click += (_, _) =>
    {
      try
      {
        ParticipantFiles.Available(entry, MemberName, FileName);
        DialogResult = DialogResult.OK;
      }
      catch(Exception ex) when(ex is ArgumentException or IOException or UnauthorizedAccessException)
      {
        MessageBox.Show(this, ex.Message, "Dateiname", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        _file.Focus();
      }
    };

    buttons.Controls.AddRange([ok, cancel]);
    layout.Controls.Add(buttons, 1, 6);

    AcceptButton = ok;
    CancelButton = cancel;
  }
}
