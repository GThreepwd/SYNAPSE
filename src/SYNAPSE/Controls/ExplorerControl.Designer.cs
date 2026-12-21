using System.Drawing;
using System.Windows.Forms;

namespace SYNAPSE.Controls;

partial class ExplorerControl
{
  private System.ComponentModel.IContainer components;
  private TreeView tree;
  private ContextMenuStrip projectMenu;
  private ToolStripMenuItem projectActivate;
  private ToolStripMenuItem projectRepair;
  private ToolStripMenuItem projectRemove;
  private ContextMenuStrip fileMenu;
  private ToolStripMenuItem fileOpen;
  private ToolStripMenuItem fileRename;
  private ToolStripMenuItem fileToggle;
  private ToolStripSeparator fileSeparator;
  private ToolStripMenuItem fileRefresh;
  private ContextMenuStrip teamMenu;
  private ToolStripMenuItem teamCreate;
  private ToolStripMenuItem teamImportText;
  private ToolStripMenuItem teamImportMember;
  private ToolStripSeparator teamSeparator;
  private ToolStripMenuItem teamOpen;
  private ToolStripMenuItem teamDuplicate;
  private ToolStripMenuItem teamUp;
  private ToolStripMenuItem teamDown;
  private ToolStripMenuItem teamToggle;
  private ToolStripMenuItem teamFirst;
  private ToolStripMenuItem teamAuto;
  private ToolStripSeparator teamRemoveSeparator;
  private ToolStripMenuItem teamRemove;

  protected override void Dispose(bool disposing)
  {
    if(disposing)
      components?.Dispose();

    base.Dispose(disposing);
  }

  #region Windows Form Designer generated code

  private void InitializeComponent()
  {
    components = new System.ComponentModel.Container();
    tree = new TreeView();
    projectMenu = new ContextMenuStrip(components);
    projectActivate = new ToolStripMenuItem();
    projectRepair = new ToolStripMenuItem();
    projectRemove = new ToolStripMenuItem();
    fileMenu = new ContextMenuStrip(components);
    fileOpen = new ToolStripMenuItem();
    fileRename = new ToolStripMenuItem();
    fileToggle = new ToolStripMenuItem();
    fileSeparator = new ToolStripSeparator();
    fileRefresh = new ToolStripMenuItem();
    teamMenu = new ContextMenuStrip(components);
    teamCreate = new ToolStripMenuItem();
    teamImportText = new ToolStripMenuItem();
    teamImportMember = new ToolStripMenuItem();
    teamSeparator = new ToolStripSeparator();
    teamOpen = new ToolStripMenuItem();
    teamDuplicate = new ToolStripMenuItem();
    teamUp = new ToolStripMenuItem();
    teamDown = new ToolStripMenuItem();
    teamToggle = new ToolStripMenuItem();
    teamFirst = new ToolStripMenuItem();
    teamAuto = new ToolStripMenuItem();
    teamRemoveSeparator = new ToolStripSeparator();
    teamRemove = new ToolStripMenuItem();
    projectMenu.SuspendLayout();
    fileMenu.SuspendLayout();
    teamMenu.SuspendLayout();
    SuspendLayout();
    // tree
    tree.Name = "tree";
    tree.Dock = DockStyle.Fill;
    tree.HideSelection = false;
    tree.LabelEdit = true;
    tree.ShowNodeToolTips = true;
    tree.TabIndex = 0;
    tree.FullRowSelect = true;
    tree.ShowLines = false;
    tree.PathSeparator = "/";
    tree.BeforeExpand += OnTree_BeforeExpand;
    tree.AfterSelect += OnTree_AfterSelect;
    tree.NodeMouseClick += OnTree_NodeMouseClick;
    tree.NodeMouseDoubleClick += OnTree_NodeMouseDoubleClick;
    tree.KeyDown += OnTree_KeyDown;
    tree.BeforeLabelEdit += OnTree_BeforeLabelEdit;
    tree.AfterLabelEdit += OnTree_AfterLabelEdit;
    // projectMenu
    projectMenu.Name = "projectMenu";
    projectMenu.Items.AddRange(new ToolStripItem[] { projectActivate, projectRepair, projectRemove });
    projectMenu.Opening += OnProjectMenu_Opening;
    projectActivate.Name = "projectActivate";
    projectActivate.Text = "Als aktives Projekt festlegen";
    projectActivate.Click += OnProjectActivate_Click;
    projectRepair.Name = "projectRepair";
    projectRepair.Text = "Projektdatei neu zuordnen …";
    projectRepair.Click += OnProjectRepair_Click;
    projectRemove.Name = "projectRemove";
    projectRemove.Text = "Aus Projektmappe entfernen …";
    projectRemove.Click += OnProjectRemove_Click;
    // fileMenu
    fileMenu.Name = "fileMenu";
    fileMenu.Items.AddRange(new ToolStripItem[] { fileOpen, fileRename, fileToggle, fileSeparator, fileRefresh });
    fileMenu.Opening += OnFileMenu_Opening;
    fileOpen.Name = "fileOpen";
    fileOpen.Text = "Öffnen";
    fileOpen.Click += OnFileOpen_Click;
    fileRename.Name = "fileRename";
    fileRename.Text = "Umbenennen";
    fileRename.ShortcutKeyDisplayString = "F2";
    fileRename.Click += OnFileRename_Click;
    fileToggle.Name = "fileToggle";
    fileToggle.Text = "Aufklappen";
    fileToggle.Click += OnFileToggle_Click;
    fileSeparator.Name = "fileSeparator";
    fileRefresh.Name = "fileRefresh";
    fileRefresh.Text = "Aktualisieren";
    fileRefresh.ShortcutKeyDisplayString = "F5";
    fileRefresh.Click += OnFileRefresh_Click;
    // teamMenu
    teamMenu.Name = "teamMenu";
    teamMenu.Items.AddRange(new ToolStripItem[] { teamCreate, teamImportText, teamImportMember, teamSeparator, teamOpen, teamDuplicate, teamUp, teamDown, teamToggle, teamFirst, teamAuto, teamRemoveSeparator, teamRemove });
    teamMenu.Opening += OnTeamMenu_Opening;
    teamCreate.Name = "teamCreate";
    teamCreate.Text = "Neuer Teilnehmer …";
    teamCreate.Click += OnTeamCreate_Click;
    teamImportText.Name = "teamImportText";
    teamImportText.Text = "Aus Systemanweisung erstellen …";
    teamImportText.Click += OnTeamImportText_Click;
    teamImportMember.Name = "teamImportMember";
    teamImportMember.Text = "Aus anderem Projekt übernehmen";
    teamSeparator.Name = "teamSeparator";
    teamOpen.Name = "teamOpen";
    teamOpen.Text = "Systemanweisung öffnen";
    teamOpen.Click += OnTeamOpen_Click;
    teamDuplicate.Name = "teamDuplicate";
    teamDuplicate.Text = "Duplizieren";
    teamDuplicate.Click += OnTeamDuplicate_Click;
    teamUp.Name = "teamUp";
    teamUp.Text = "Nach oben";
    teamUp.Click += OnTeamUp_Click;
    teamDown.Name = "teamDown";
    teamDown.Text = "Nach unten";
    teamDown.Click += OnTeamDown_Click;
    teamToggle.Name = "teamToggle";
    teamToggle.Text = "Deaktivieren";
    teamToggle.Click += OnTeamToggle_Click;
    teamFirst.Name = "teamFirst";
    teamFirst.Text = "Als Startteilnehmer festlegen";
    teamFirst.Click += OnTeamFirst_Click;
    teamAuto.Name = "teamAuto";
    teamAuto.Text = "Start automatisch bestimmen";
    teamAuto.Click += OnTeamAuto_Click;
    teamRemoveSeparator.Name = "teamRemoveSeparator";
    teamRemove.Name = "teamRemove";
    teamRemove.Text = "Aus Projekt entfernen …";
    teamRemove.Click += OnTeamRemove_Click;
    // ExplorerControl
    AutoScaleDimensions = new SizeF(96F, 96F);
    AutoScaleMode = AutoScaleMode.Dpi;
    Controls.Add(tree);
    Name = "ExplorerControl";
    Size = new Size(260, 640);
    projectMenu.ResumeLayout(false);
    fileMenu.ResumeLayout(false);
    teamMenu.ResumeLayout(false);
    ResumeLayout(false);
  }

  #endregion
}
