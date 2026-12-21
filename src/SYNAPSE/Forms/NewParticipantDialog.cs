using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Forms;

internal sealed partial class NewParticipantDialog : Form
{
  private readonly WorkspaceProject _entry;

  private readonly HashSet<string> _existingFiles;

  internal NewParticipantDialog(WorkspaceProject entry, string? path)
  {
    _entry = entry;

    // Für die Vorschläge genügt eine Momentaufnahme beim Öffnen.
    _existingFiles = ParticipantFiles.Existing(entry);

    InitializeComponent();

    var project = entry.Project!;

    Text = "Neuer Teilnehmer – " + project.Name;

    labInfo.Text = "Modell leer lassen für die Anbietervorgabe. " +
      (path == null ? "Eine leere Systemanweisung wird angelegt." : "Die gewählte Datei wird kopiert.") +
      " Die Datei bleibt auch beim Verwerfen der Projektänderungen erhalten.";

    _name.Text = Path.GetFileNameWithoutExtension(path) ?? "";

    SuggestFileName();

    _provider.Items.AddRange(ParticipantChoices.Providers(project));

    if(_provider.Items.Count > 0)
      _provider.SelectedIndex = 0;

    UpdateModels();
    ValidateFields();

    _name.TextChanged += OnName_TextChanged;
    _provider.TextChanged += OnProvider_TextChanged;
    _file.TextChanged += OnFile_TextChanged;

    btnOK.Click += OnBtnOK_Click;
  }

  internal string MemberName => _name.Text.Trim();

  internal string Role => _role.Text.Trim();

  internal string Provider => _provider.Text.Trim();

  internal string Model => _model.Text.Trim();

  internal string FileName => _file.Text.Trim();

  private void OnName_TextChanged(object? sender, EventArgs e)
  {
    SuggestFileName();

    ValidateFields();
  }

  private void OnProvider_TextChanged(object? sender, EventArgs e)
  {
    UpdateModels();

    ValidateFields();
  }

  private void OnFile_TextChanged(object? sender, EventArgs e)
  {
    ValidateFields();
  }

  private void OnBtnOK_Click(object? sender, EventArgs e)
  {
    try
    {
      // Seit dem Öffnen können weitere Dateien hinzugekommen sein.
      ParticipantFiles.Available(_entry, MemberName, FileName);

      DialogResult = DialogResult.OK;
    }
    catch(Exception ex) when(ex is ArgumentException or IOException or UnauthorizedAccessException)
    {
      MessageBox.Show(this, ex.Message, "Dateiname", MessageBoxButtons.OK, MessageBoxIcon.Warning);

      _file.Focus();
      _file.SelectAll();
    }
  }

  private void SuggestFileName()
  {
    if(!_file.Modified)
      _file.Text = ParticipantFiles.Suggest(_existingFiles, _name.Text);
  }

  private void UpdateModels()
  {
    _model.Items.Clear();
    _model.Text = "";

    if(Provider.Length > 0)
      _model.Items.AddRange(ParticipantChoices.Models(_entry.Project!, Provider));
  }

  private void ValidateFields()
  {
    btnOK.Enabled = MemberName.Length > 0 && Provider.Length > 0 && FileName.Length > 0;
  }
}
