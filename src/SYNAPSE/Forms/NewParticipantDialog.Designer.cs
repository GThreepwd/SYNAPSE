using System.Drawing;
using System.Windows.Forms;

namespace SYNAPSE.Forms;

partial class NewParticipantDialog
{
  /// <summary>
  /// Required designer variable.
  /// </summary>
  private System.ComponentModel.IContainer components = null;

  /// <summary>
  /// Clean up any resources being used.
  /// </summary>
  /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
  protected override void Dispose(bool disposing)
  {
    if(disposing && (components != null))
    {
      components.Dispose();
    }
    base.Dispose(disposing);
  }

  #region Windows Form Designer generated code

  /// <summary>
  /// Required method for Designer support - do not modify
  /// the contents of this method with the code editor.
  /// </summary>
  private void InitializeComponent()
  {
    layoutFields = new TableLayoutPanel();
    labName = new Label();
    labRole = new Label();
    labProvider = new Label();
    labModel = new Label();
    labFileName = new Label();
    _name = new TextBox();
    _role = new TextBox();
    _provider = new ComboBox();
    _model = new ComboBox();
    _file = new TextBox();
    labInfo = new Label();
    layoutButtons = new FlowLayoutPanel();
    btnOK = new Button();
    btnCancel = new Button();
    layoutFields.SuspendLayout();
    layoutButtons.SuspendLayout();
    SuspendLayout();
    // 
    // layoutFields
    // 
    layoutFields.ColumnCount = 2;
    layoutFields.ColumnStyles.Add(new ColumnStyle());
    layoutFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));
    layoutFields.Controls.Add(labName, 0, 0);
    layoutFields.Controls.Add(labRole, 0, 1);
    layoutFields.Controls.Add(labProvider, 0, 2);
    layoutFields.Controls.Add(labModel, 0, 3);
    layoutFields.Controls.Add(labFileName, 0, 4);
    layoutFields.Controls.Add(_name, 1, 0);
    layoutFields.Controls.Add(_role, 1, 1);
    layoutFields.Controls.Add(_provider, 1, 2);
    layoutFields.Controls.Add(_model, 1, 3);
    layoutFields.Controls.Add(_file, 1, 4);
    layoutFields.Controls.Add(labInfo, 0, 5);
    layoutFields.Controls.Add(layoutButtons, 1, 6);
    layoutFields.Dock = DockStyle.Fill;
    layoutFields.Location = new Point(0, 0);
    layoutFields.AutoSize = true;
    layoutFields.Name = "layoutFields";
    layoutFields.Padding = new Padding(14);
    layoutFields.RowCount = 7;
    layoutFields.RowStyles.Add(new RowStyle());
    layoutFields.RowStyles.Add(new RowStyle());
    layoutFields.RowStyles.Add(new RowStyle());
    layoutFields.RowStyles.Add(new RowStyle());
    layoutFields.RowStyles.Add(new RowStyle());
    layoutFields.RowStyles.Add(new RowStyle());
    layoutFields.RowStyles.Add(new RowStyle());
    layoutFields.Size = new Size(508, 332);
    layoutFields.TabIndex = 0;
    // 
    // labName
    // 
    labName.Anchor = AnchorStyles.Left;
    labName.AutoSize = true;
    labName.Location = new Point(17, 21);
    labName.Name = "labName";
    labName.Size = new Size(39, 15);
    labName.TabIndex = 0;
    labName.Text = "Name";
    // 
    // labRole
    // 
    labRole.Anchor = AnchorStyles.Left;
    labRole.AutoSize = true;
    labRole.Location = new Point(17, 50);
    labRole.Name = "labRole";
    labRole.Size = new Size(33, 15);
    labRole.TabIndex = 1;
    labRole.Text = "Rolle";
    // 
    // labProvider
    // 
    labProvider.Anchor = AnchorStyles.Left;
    labProvider.AutoSize = true;
    labProvider.Location = new Point(17, 79);
    labProvider.Name = "labProvider";
    labProvider.Size = new Size(52, 15);
    labProvider.TabIndex = 2;
    labProvider.Text = "Anbieter";
    // 
    // labModel
    // 
    labModel.Anchor = AnchorStyles.Left;
    labModel.AutoSize = true;
    labModel.Location = new Point(17, 108);
    labModel.Name = "labModel";
    labModel.Size = new Size(44, 15);
    labModel.TabIndex = 3;
    labModel.Text = "Modell";
    // 
    // labFileName
    // 
    labFileName.Anchor = AnchorStyles.Left;
    labFileName.AutoSize = true;
    labFileName.Location = new Point(17, 137);
    labFileName.Name = "labFileName";
    labFileName.Size = new Size(64, 15);
    labFileName.TabIndex = 4;
    labFileName.Text = "Dateiname";
    // 
    // _name
    // 
    _name.Dock = DockStyle.Fill;
    _name.Location = new Point(87, 17);
    _name.Name = "_name";
    _name.Size = new Size(404, 23);
    _name.TabIndex = 5;
    // 
    // _role
    // 
    _role.Dock = DockStyle.Fill;
    _role.Location = new Point(87, 46);
    _role.Name = "_role";
    _role.Size = new Size(404, 23);
    _role.TabIndex = 6;
    // 
    // _provider
    // 
    _provider.Dock = DockStyle.Fill;
    _provider.FormattingEnabled = true;
    _provider.Location = new Point(87, 75);
    _provider.Name = "_provider";
    _provider.Size = new Size(404, 23);
    _provider.TabIndex = 7;
    // 
    // _model
    // 
    _model.Dock = DockStyle.Fill;
    _model.FormattingEnabled = true;
    _model.Location = new Point(87, 104);
    _model.Name = "_model";
    _model.Size = new Size(404, 23);
    _model.TabIndex = 8;
    // 
    // _file
    // 
    _file.Dock = DockStyle.Fill;
    _file.Location = new Point(87, 133);
    _file.Name = "_file";
    _file.Size = new Size(404, 23);
    _file.TabIndex = 9;
    // 
    // labInfo
    // 
    labInfo.AutoSize = true;
    layoutFields.SetColumnSpan(labInfo, 2);
    labInfo.Location = new Point(17, 169);
    labInfo.Margin = new Padding(3, 10, 3, 10);
    labInfo.MaximumSize = new Size(420, 0);
    labInfo.Name = "labInfo";
    labInfo.Size = new Size(232, 15);
    labInfo.TabIndex = 10;
    labInfo.Text = "Modell leer lassen für die Anbietervorgabe.";
    // 
    // layoutButtons
    // 
    layoutButtons.Anchor = AnchorStyles.Right;
    layoutButtons.Controls.Add(btnOK);
    layoutButtons.Controls.Add(btnCancel);
    layoutButtons.Location = new Point(315, 206);
    layoutButtons.AutoSize = true;
    layoutButtons.Name = "layoutButtons";
    layoutButtons.Size = new Size(176, 33);
    layoutButtons.TabIndex = 11;
    // 
    // btnOK
    // 
    btnOK.Enabled = false;
    btnOK.Location = new Point(3, 3);
    btnOK.AutoSize = true;
    btnOK.Name = "btnOK";
    btnOK.Size = new Size(82, 27);
    btnOK.TabIndex = 0;
    btnOK.Text = "Hinzufügen";
    btnOK.UseVisualStyleBackColor = true;
    // 
    // btnCancel
    // 
    btnCancel.DialogResult = DialogResult.Cancel;
    btnCancel.Location = new Point(91, 3);
    btnCancel.AutoSize = true;
    btnCancel.Name = "btnCancel";
    btnCancel.Size = new Size(82, 27);
    btnCancel.TabIndex = 1;
    btnCancel.Text = "Abbrechen";
    btnCancel.UseVisualStyleBackColor = true;
    // 
    // NewParticipantDialog
    // 
    AcceptButton = btnOK;
    AutoScaleDimensions = new SizeF(7F, 15F);
    AutoScaleMode = AutoScaleMode.Font;
    AutoSize = true;
    AutoSizeMode = AutoSizeMode.GrowAndShrink;
    CancelButton = btnCancel;
    ClientSize = new Size(508, 332);
    Controls.Add(layoutFields);
    FormBorderStyle = FormBorderStyle.FixedDialog;
    MaximizeBox = false;
    MinimizeBox = false;
    Name = "NewParticipantDialog";
    ShowInTaskbar = false;
    StartPosition = FormStartPosition.CenterParent;
    Text = "Neuer Teilnehmer";
    layoutFields.ResumeLayout(false);
    layoutFields.PerformLayout();
    layoutButtons.ResumeLayout(false);
    layoutButtons.PerformLayout();
    ResumeLayout(false);
    PerformLayout();
  }

  #endregion

  private TableLayoutPanel layoutFields;
  private Label labName;
  private Label labRole;
  private Label labProvider;
  private Label labModel;
  private Label labFileName;
  private TextBox _name;
  private TextBox _role;
  private ComboBox _provider;
  private ComboBox _model;
  private TextBox _file;
  private Label labInfo;
  private FlowLayoutPanel layoutButtons;
  private Button btnOK;
  private Button btnCancel;
}