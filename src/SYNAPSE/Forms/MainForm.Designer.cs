using System.ComponentModel;
using System.Drawing;
using SYNAPSE.Controls;
using System.Windows.Forms;

namespace SYNAPSE.Forms;

partial class MainForm
{
  private MenuStrip menuMain;
  private ToolStripMenuItem mnuFile;
  private ToolStripMenuItem mnuNew;
  private ToolStripMenuItem mnuOpen;
  private ToolStripMenuItem mnuSaveAs;
  private ToolStripMenuItem mnuClose;
  private ToolStripMenuItem mnuExit;
  private ToolStripMenuItem mnuView;
  private ToolStripMenuItem mnuExplorer;
  private ToolStripMenuItem mnuOutput;
  private ToolStripSeparator sepFile;
  private ToolStrip toolMain;
  private ToolStripButton btnNew;
  private ToolStripButton btnOpen;
  private ToolStripButton btnClose;
  private StatusStrip statusMain;
  private ToolStripStatusLabel lblStatus;
  private ToolStripStatusLabel lblCount;
  private SplitContainer splitWorkspace;
  private SplitContainer splitEditor;
  private Label lblDocuments;
  private Label lblOutput;
  private SplitContainer splitProperties;
  private Label lblProperties;
  private PropertyGrid propertyGrid;
  private ToolStripMenuItem mnuProperties;
  private ToolStripMenuItem mnuFolder;
  private ToolStripMenuItem mnuRefresh;
  private ToolStripButton btnFolder;
  private System.Windows.Forms.Timer propertyTimer;
  private IContainer components;
  private TabControl tabDocuments;
  private TextBox txtOutput;

  protected override void Dispose(bool disposing)
  {
    if (disposing) components?.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    components = new Container();
    propertyTimer = new System.Windows.Forms.Timer(components);
    splitProperties = new SplitContainer();
    splitEditor = new SplitContainer();
    tabDocuments = new TabControl();
    txtOutput = new TextBox();
    lblOutput = new Label();
    propertyGrid = new PropertyGrid();
    lblProperties = new Label();
    mnuProperties = new ToolStripMenuItem();
    mnuFolder = new ToolStripMenuItem();
    mnuRefresh = new ToolStripMenuItem();
    btnFolder = new ToolStripButton();
    menuMain = new MenuStrip();
    mnuFile = new ToolStripMenuItem();
    mnuNew = new ToolStripMenuItem();
    mnuOpen = new ToolStripMenuItem();
    mnuSaveAs = new ToolStripMenuItem();
    mnuClose = new ToolStripMenuItem();
    sepFile = new ToolStripSeparator();
    mnuExit = new ToolStripMenuItem();
    mnuView = new ToolStripMenuItem();
    mnuExplorer = new ToolStripMenuItem();
    mnuOutput = new ToolStripMenuItem();
    toolMain = new ToolStrip();
    btnNew = new ToolStripButton();
    btnOpen = new ToolStripButton();
    btnClose = new ToolStripButton();
    statusMain = new StatusStrip();
    lblStatus = new ToolStripStatusLabel();
    lblCount = new ToolStripStatusLabel();
    splitWorkspace = new SplitContainer();
    explorer = new ProjectExplorerControl();
    lblDocuments = new Label();
    ((ISupportInitialize)splitProperties).BeginInit();
    splitProperties.Panel1.SuspendLayout();
    splitProperties.Panel2.SuspendLayout();
    splitProperties.SuspendLayout();
    ((ISupportInitialize)splitEditor).BeginInit();
    splitEditor.Panel1.SuspendLayout();
    splitEditor.Panel2.SuspendLayout();
    splitEditor.SuspendLayout();
    menuMain.SuspendLayout();
    toolMain.SuspendLayout();
    statusMain.SuspendLayout();
    ((ISupportInitialize)splitWorkspace).BeginInit();
    splitWorkspace.Panel1.SuspendLayout();
    splitWorkspace.Panel2.SuspendLayout();
    splitWorkspace.SuspendLayout();
    SuspendLayout();
    // 
    // propertyTimer
    // 
    propertyTimer.Interval = 350;
    // 
    // splitProperties
    // 
    splitProperties.Dock = DockStyle.Fill;
    splitProperties.FixedPanel = FixedPanel.Panel2;
    splitProperties.Location = new Point(0, 0);
    splitProperties.Name = "splitProperties";
    // 
    // splitProperties.Panel1
    // 
    splitProperties.Panel1.Controls.Add(splitEditor);
    splitProperties.Panel1MinSize = 260;
    // 
    // splitProperties.Panel2
    // 
    splitProperties.Panel2.Controls.Add(propertyGrid);
    splitProperties.Panel2.Controls.Add(lblProperties);
    splitProperties.Panel2MinSize = 190;
    splitProperties.Size = new Size(1015, 689);
    splitProperties.SplitterDistance = 707;
    splitProperties.SplitterWidth = 5;
    splitProperties.TabIndex = 0;
    // 
    // splitEditor
    // 
    splitEditor.Dock = DockStyle.Fill;
    splitEditor.FixedPanel = FixedPanel.Panel2;
    splitEditor.Location = new Point(0, 0);
    splitEditor.Name = "splitEditor";
    splitEditor.Orientation = Orientation.Horizontal;
    // 
    // splitEditor.Panel1
    // 
    splitEditor.Panel1.Controls.Add(tabDocuments);
    splitEditor.Panel1MinSize = 120;
    // 
    // splitEditor.Panel2
    // 
    splitEditor.Panel2.Controls.Add(txtOutput);
    splitEditor.Panel2.Controls.Add(lblOutput);
    splitEditor.Panel2MinSize = 70;
    splitEditor.Size = new Size(707, 689);
    splitEditor.SplitterDistance = 521;
    splitEditor.SplitterWidth = 5;
    splitEditor.TabIndex = 0;
    // 
    // tabDocuments
    // 
    tabDocuments.Dock = DockStyle.Fill;
    tabDocuments.Location = new Point(0, 0);
    tabDocuments.Name = "tabDocuments";
    tabDocuments.SelectedIndex = 0;
    tabDocuments.ShowToolTips = true;
    tabDocuments.Size = new Size(707, 521);
    tabDocuments.TabIndex = 0;
    // 
    // txtOutput
    // 
    txtOutput.BackColor = SystemColors.Window;
    txtOutput.Dock = DockStyle.Fill;
    txtOutput.Location = new Point(0, 26);
    txtOutput.Multiline = true;
    txtOutput.Name = "txtOutput";
    txtOutput.ReadOnly = true;
    txtOutput.ScrollBars = ScrollBars.Both;
    txtOutput.Size = new Size(707, 137);
    txtOutput.TabIndex = 0;
    txtOutput.WordWrap = false;
    // 
    // lblOutput
    // 
    lblOutput.Dock = DockStyle.Top;
    lblOutput.Location = new Point(0, 0);
    lblOutput.Name = "lblOutput";
    lblOutput.Padding = new Padding(5, 0, 0, 0);
    lblOutput.Size = new Size(707, 26);
    lblOutput.TabIndex = 1;
    lblOutput.Text = "Ausgabe";
    lblOutput.TextAlign = ContentAlignment.MiddleLeft;
    // 
    // propertyGrid
    // 
    propertyGrid.BackColor = SystemColors.Control;
    propertyGrid.Dock = DockStyle.Fill;
    propertyGrid.Location = new Point(0, 26);
    propertyGrid.Name = "propertyGrid";
    propertyGrid.Size = new Size(303, 663);
    propertyGrid.TabIndex = 0;
    // 
    // lblProperties
    // 
    lblProperties.Dock = DockStyle.Top;
    lblProperties.Location = new Point(0, 0);
    lblProperties.Name = "lblProperties";
    lblProperties.Padding = new Padding(5, 0, 0, 0);
    lblProperties.Size = new Size(303, 26);
    lblProperties.TabIndex = 1;
    lblProperties.Text = "Eigenschaften";
    lblProperties.TextAlign = ContentAlignment.MiddleLeft;
    // 
    // mnuProperties
    // 
    mnuProperties.Checked = true;
    mnuProperties.CheckOnClick = true;
    mnuProperties.CheckState = CheckState.Checked;
    mnuProperties.Name = "mnuProperties";
    mnuProperties.ShortcutKeys = Keys.F4;
    mnuProperties.Size = new Size(204, 22);
    mnuProperties.Text = "Eigenschaften";
    mnuProperties.Click += Properties_Click;
    // 
    // mnuFolder
    // 
    mnuFolder.Name = "mnuFolder";
    mnuFolder.ShortcutKeys = Keys.Control | Keys.Shift | Keys.O;
    mnuFolder.Size = new Size(324, 22);
    mnuFolder.Text = "Projektordner öffnen …";
    mnuFolder.Click += Folder_Click;
    // 
    // mnuRefresh
    // 
    mnuRefresh.Name = "mnuRefresh";
    mnuRefresh.ShortcutKeys = Keys.F5;
    mnuRefresh.Size = new Size(204, 22);
    mnuRefresh.Text = "Explorer aktualisieren";
    mnuRefresh.Click += Refresh_Click;
    // 
    // btnFolder
    // 
    btnFolder.DisplayStyle = ToolStripItemDisplayStyle.Text;
    btnFolder.Name = "btnFolder";
    btnFolder.Size = new Size(98, 22);
    btnFolder.Text = "Ordner öffnen …";
    btnFolder.Click += Folder_Click;
    // 
    // menuMain
    // 
    menuMain.Items.AddRange(new ToolStripItem[] { mnuFile, mnuView });
    menuMain.Location = new Point(0, 0);
    menuMain.Name = "menuMain";
    menuMain.Size = new Size(1280, 24);
    menuMain.TabIndex = 2;
    // 
    // mnuFile
    // 
    mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, mnuOpen, mnuFolder, mnuSaveAs, mnuClose, sepFile, mnuExit });
    mnuFile.Name = "mnuFile";
    mnuFile.Size = new Size(46, 20);
    mnuFile.Text = "&Datei";
    // 
    // mnuNew
    // 
    mnuNew.Name = "mnuNew";
    mnuNew.ShortcutKeys = Keys.Control | Keys.N;
    mnuNew.Size = new Size(324, 22);
    mnuNew.Text = "Neuer Prompt";
    mnuNew.Click += New_Click;
    // 
    // mnuOpen
    // 
    mnuOpen.Name = "mnuOpen";
    mnuOpen.ShortcutKeys = Keys.Control | Keys.O;
    mnuOpen.Size = new Size(324, 22);
    mnuOpen.Text = "Öffnen …";
    mnuOpen.Click += Open_Click;
    // 
    // mnuSaveAs
    // 
    mnuSaveAs.Name = "mnuSaveAs";
    mnuSaveAs.ShortcutKeys = Keys.Control | Keys.S;
    mnuSaveAs.Size = new Size(324, 22);
    mnuSaveAs.Text = "Speichern unter …";
    mnuSaveAs.Click += SaveAs_Click;
    // 
    // mnuClose
    // 
    mnuClose.Name = "mnuClose";
    mnuClose.ShortcutKeys = Keys.Control | Keys.W;
    mnuClose.Size = new Size(324, 22);
    mnuClose.Text = "Tab schliessen";
    mnuClose.Click += Close_Click;
    // 
    // sepFile
    // 
    sepFile.Name = "sepFile";
    sepFile.Size = new Size(321, 6);
    // 
    // mnuExit
    // 
    mnuExit.Name = "mnuExit";
    mnuExit.Size = new Size(324, 22);
    mnuExit.Text = "Beenden";
    mnuExit.Click += Exit_Click;
    // 
    // mnuView
    // 
    mnuView.DropDownItems.AddRange(new ToolStripItem[] { mnuExplorer, mnuProperties, mnuOutput, mnuRefresh });
    mnuView.Name = "mnuView";
    mnuView.Size = new Size(59, 20);
    mnuView.Text = "&Ansicht";
    // 
    // mnuExplorer
    // 
    mnuExplorer.Checked = true;
    mnuExplorer.CheckOnClick = true;
    mnuExplorer.CheckState = CheckState.Checked;
    mnuExplorer.Name = "mnuExplorer";
    mnuExplorer.Size = new Size(204, 22);
    mnuExplorer.Text = "Projektmappen-Explorer";
    mnuExplorer.Click += Explorer_Click;
    // 
    // mnuOutput
    // 
    mnuOutput.Checked = true;
    mnuOutput.CheckOnClick = true;
    mnuOutput.CheckState = CheckState.Checked;
    mnuOutput.Name = "mnuOutput";
    mnuOutput.Size = new Size(204, 22);
    mnuOutput.Text = "Ausgabe";
    mnuOutput.Click += Output_Click;
    // 
    // toolMain
    // 
    toolMain.GripStyle = ToolStripGripStyle.Hidden;
    toolMain.Items.AddRange(new ToolStripItem[] { btnNew, btnOpen, btnFolder, btnClose });
    toolMain.Location = new Point(0, 24);
    toolMain.Name = "toolMain";
    toolMain.Size = new Size(1280, 25);
    toolMain.TabIndex = 1;
    // 
    // btnNew
    // 
    btnNew.DisplayStyle = ToolStripItemDisplayStyle.Text;
    btnNew.Name = "btnNew";
    btnNew.Size = new Size(86, 22);
    btnNew.Text = "Neuer Prompt";
    btnNew.Click += New_Click;
    // 
    // btnOpen
    // 
    btnOpen.DisplayStyle = ToolStripItemDisplayStyle.Text;
    btnOpen.Name = "btnOpen";
    btnOpen.Size = new Size(60, 22);
    btnOpen.Text = "Öffnen …";
    btnOpen.Click += Open_Click;
    // 
    // btnClose
    // 
    btnClose.DisplayStyle = ToolStripItemDisplayStyle.Text;
    btnClose.Name = "btnClose";
    btnClose.Size = new Size(86, 22);
    btnClose.Text = "Tab schliessen";
    btnClose.Click += Close_Click;
    // 
    // statusMain
    // 
    statusMain.Items.AddRange(new ToolStripItem[] { lblStatus, lblCount });
    statusMain.Location = new Point(0, 738);
    statusMain.Name = "statusMain";
    statusMain.Size = new Size(1280, 22);
    statusMain.TabIndex = 3;
    // 
    // lblStatus
    // 
    lblStatus.Name = "lblStatus";
    lblStatus.Size = new Size(1142, 17);
    lblStatus.Spring = true;
    lblStatus.Text = "Bereit";
    lblStatus.TextAlign = ContentAlignment.MiddleLeft;
    // 
    // lblCount
    // 
    lblCount.Name = "lblCount";
    lblCount.Size = new Size(123, 17);
    lblCount.Text = "Offene Dokumente   0";
    // 
    // splitWorkspace
    // 
    splitWorkspace.Dock = DockStyle.Fill;
    splitWorkspace.FixedPanel = FixedPanel.Panel1;
    splitWorkspace.Location = new Point(0, 49);
    splitWorkspace.Name = "splitWorkspace";
    // 
    // splitWorkspace.Panel1
    // 
    splitWorkspace.Panel1.Controls.Add(explorer);
    splitWorkspace.Panel1.Controls.Add(lblDocuments);
    splitWorkspace.Panel1MinSize = 140;
    // 
    // splitWorkspace.Panel2
    // 
    splitWorkspace.Panel2.Controls.Add(splitProperties);
    splitWorkspace.Panel2MinSize = 490;
    splitWorkspace.Size = new Size(1280, 689);
    splitWorkspace.SplitterDistance = 260;
    splitWorkspace.SplitterWidth = 5;
    splitWorkspace.TabIndex = 0;
    // 
    // explorer
    // 
    explorer.Dock = DockStyle.Fill;
    explorer.Location = new Point(0, 26);
    explorer.Name = "explorer";
    explorer.Size = new Size(260, 663);
    explorer.TabIndex = 1;
    // 
    // lblDocuments
    // 
    lblDocuments.Dock = DockStyle.Top;
    lblDocuments.Location = new Point(0, 0);
    lblDocuments.Name = "lblDocuments";
    lblDocuments.Padding = new Padding(5, 0, 0, 0);
    lblDocuments.Size = new Size(260, 26);
    lblDocuments.TabIndex = 0;
    lblDocuments.Text = "Projektmappen-Explorer";
    lblDocuments.TextAlign = ContentAlignment.MiddleLeft;
    // 
    // MainForm
    // 
    AutoScaleDimensions = new SizeF(96F, 96F);
    AutoScaleMode = AutoScaleMode.Dpi;
    ClientSize = new Size(1280, 760);
    Controls.Add(splitWorkspace);
    Controls.Add(toolMain);
    Controls.Add(menuMain);
    Controls.Add(statusMain);
    MainMenuStrip = menuMain;
    MinimumSize = new Size(880, 500);
    Name = "MainForm";
    StartPosition = FormStartPosition.CenterScreen;
    Text = "SYNAPSE";
    splitProperties.Panel1.ResumeLayout(false);
    splitProperties.Panel2.ResumeLayout(false);
    ((ISupportInitialize)splitProperties).EndInit();
    splitProperties.ResumeLayout(false);
    splitEditor.Panel1.ResumeLayout(false);
    splitEditor.Panel2.ResumeLayout(false);
    splitEditor.Panel2.PerformLayout();
    ((ISupportInitialize)splitEditor).EndInit();
    splitEditor.ResumeLayout(false);
    menuMain.ResumeLayout(false);
    menuMain.PerformLayout();
    toolMain.ResumeLayout(false);
    toolMain.PerformLayout();
    statusMain.ResumeLayout(false);
    statusMain.PerformLayout();
    splitWorkspace.Panel1.ResumeLayout(false);
    splitWorkspace.Panel2.ResumeLayout(false);
    ((ISupportInitialize)splitWorkspace).EndInit();
    splitWorkspace.ResumeLayout(false);
    ResumeLayout(false);
    PerformLayout();
  }

  private ProjectExplorerControl explorer;
}

