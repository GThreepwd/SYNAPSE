using System.ComponentModel;
using System.Drawing;
using SYNAPSE.Controls;
using System.Windows.Forms;

namespace SYNAPSE.Forms;

partial class MainForm
{
  private MenuStrip MainMenu;
  private ToolStripMenuItem FileMenu;
  private ToolStripMenuItem ViewMenu;
  private ToolStripMenuItem ViewMenuExplorer;
  private ToolStripMenuItem ViewMenuOutput;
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
  private ToolStripMenuItem ViewMenuProperties;
  private ToolStripMenuItem ViewMenuRefresh;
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
    ComponentResourceManager resources = new ComponentResourceManager(typeof(MainForm));
    propertyTimer = new System.Windows.Forms.Timer(components);
    splitProperties = new SplitContainer();
    splitEditor = new SplitContainer();
    tabDocuments = new TabControl();
    txtOutput = new TextBox();
    lblOutput = new Label();
    propertyGrid = new PropertyGrid();
    lblProperties = new Label();
    ViewMenuProperties = new ToolStripMenuItem();
    ViewMenuRefresh = new ToolStripMenuItem();
    MainMenu = new MenuStrip();
    FileMenu = new ToolStripMenuItem();
    FileMenuCreate = new ToolStripMenuItem();
    FileMenuCreateNewPrompt = new ToolStripMenuItem();
    FileMenuCreateNewProject = new ToolStripMenuItem();
    FileMenuCreateNewMap = new ToolStripMenuItem();
    FileMenuOpen = new ToolStripMenuItem();
    FileMenuOpenFile = new ToolStripMenuItem();
    FileMenuOpenMap = new ToolStripMenuItem();
    FileMenuAddProject = new ToolStripMenuItem();
    toolStripMenuItem1 = new ToolStripSeparator();
    FileMenuCloseTab = new ToolStripMenuItem();
    FileMenuCloseMap = new ToolStripMenuItem();
    toolStripMenuItem4 = new ToolStripSeparator();
    FileMenuSave = new ToolStripMenuItem();
    FileMenuSaveAs = new ToolStripMenuItem();
    FileMenuSaveAll = new ToolStripMenuItem();
    toolStripMenuItem2 = new ToolStripSeparator();
    FileMenuExit = new ToolStripMenuItem();
    ViewMenu = new ToolStripMenuItem();
    ViewMenuExplorer = new ToolStripMenuItem();
    ViewMenuOutput = new ToolStripMenuItem();
    HelpMenu = new ToolStripMenuItem();
    HelpMenuInfo = new ToolStripMenuItem();
    statusMain = new StatusStrip();
    lblStatus = new ToolStripStatusLabel();
    lblCount = new ToolStripStatusLabel();
    splitWorkspace = new SplitContainer();
    Explorer = new ExplorerControl();
    lblDocuments = new Label();
    MainToolbar = new ToolStrip();
    ToolbarNew = new ToolStripButton();
    ToolbarOpen = new ToolStripButton();
    ToolbarSave = new ToolStripButton();
    ToolbarSaveAll = new ToolStripButton();
    ToolbarOpenMap = new ToolStripButton();
    ToolbarCloseTab = new ToolStripButton();
    ((ISupportInitialize)splitProperties).BeginInit();
    splitProperties.Panel1.SuspendLayout();
    splitProperties.Panel2.SuspendLayout();
    splitProperties.SuspendLayout();
    ((ISupportInitialize)splitEditor).BeginInit();
    splitEditor.Panel1.SuspendLayout();
    splitEditor.Panel2.SuspendLayout();
    splitEditor.SuspendLayout();
    MainMenu.SuspendLayout();
    statusMain.SuspendLayout();
    ((ISupportInitialize)splitWorkspace).BeginInit();
    splitWorkspace.Panel1.SuspendLayout();
    splitWorkspace.Panel2.SuspendLayout();
    splitWorkspace.SuspendLayout();
    MainToolbar.SuspendLayout();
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
    splitProperties.SplitterDistance = 696;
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
    splitEditor.Size = new Size(696, 689);
    splitEditor.SplitterDistance = 510;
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
    tabDocuments.Size = new Size(696, 510);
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
    txtOutput.Size = new Size(696, 148);
    txtOutput.TabIndex = 0;
    txtOutput.WordWrap = false;
    // 
    // lblOutput
    // 
    lblOutput.Dock = DockStyle.Top;
    lblOutput.Location = new Point(0, 0);
    lblOutput.Name = "lblOutput";
    lblOutput.Padding = new Padding(5, 0, 0, 0);
    lblOutput.Size = new Size(696, 26);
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
    propertyGrid.Size = new Size(314, 663);
    propertyGrid.TabIndex = 0;
    // 
    // lblProperties
    // 
    lblProperties.Dock = DockStyle.Top;
    lblProperties.Location = new Point(0, 0);
    lblProperties.Name = "lblProperties";
    lblProperties.Padding = new Padding(5, 0, 0, 0);
    lblProperties.Size = new Size(314, 26);
    lblProperties.TabIndex = 1;
    lblProperties.Text = "Eigenschaften";
    lblProperties.TextAlign = ContentAlignment.MiddleLeft;
    // 
    // ViewMenuProperties
    // 
    ViewMenuProperties.Checked = true;
    ViewMenuProperties.CheckOnClick = true;
    ViewMenuProperties.CheckState = CheckState.Checked;
    ViewMenuProperties.Name = "ViewMenuProperties";
    ViewMenuProperties.ShortcutKeys = Keys.F4;
    ViewMenuProperties.Size = new Size(235, 22);
    ViewMenuProperties.Text = "Eigenschaften";
    // 
    // ViewMenuRefresh
    // 
    ViewMenuRefresh.Name = "ViewMenuRefresh";
    ViewMenuRefresh.ShortcutKeys = Keys.F5;
    ViewMenuRefresh.Size = new Size(235, 22);
    ViewMenuRefresh.Text = "Explorer aktualisieren";
    // 
    // MainMenu
    // 
    MainMenu.Items.AddRange(new ToolStripItem[] { FileMenu, ViewMenu, HelpMenu });
    MainMenu.Location = new Point(0, 0);
    MainMenu.Name = "MainMenu";
    MainMenu.Size = new Size(1280, 24);
    MainMenu.TabIndex = 2;
    // 
    // FileMenu
    // 
    FileMenu.DropDownItems.AddRange(new ToolStripItem[] { FileMenuCreate, FileMenuOpen, FileMenuAddProject, toolStripMenuItem1, FileMenuCloseTab, FileMenuCloseMap, toolStripMenuItem4, FileMenuSave, FileMenuSaveAs, FileMenuSaveAll, toolStripMenuItem2, FileMenuExit });
    FileMenu.Name = "FileMenu";
    FileMenu.Size = new Size(46, 20);
    FileMenu.Text = "&Datei";
    // 
    // FileMenuCreate
    // 
    FileMenuCreate.DropDownItems.AddRange(new ToolStripItem[] { FileMenuCreateNewPrompt, FileMenuCreateNewProject, FileMenuCreateNewMap });
    FileMenuCreate.Name = "FileMenuCreate";
    FileMenuCreate.Size = new Size(257, 22);
    FileMenuCreate.Text = "&Neu";
    // 
    // FileMenuCreateNewPrompt
    // 
    FileMenuCreateNewPrompt.Name = "FileMenuCreateNewPrompt";
    FileMenuCreateNewPrompt.ShortcutKeys = Keys.Control | Keys.N;
    FileMenuCreateNewPrompt.Size = new Size(194, 22);
    FileMenuCreateNewPrompt.Text = "Neuer Prompt";
    // 
    // FileMenuCreateNewProject
    // 
    FileMenuCreateNewProject.Name = "FileMenuCreateNewProject";
    FileMenuCreateNewProject.Size = new Size(194, 22);
    FileMenuCreateNewProject.Text = "Projekt …";
    // 
    // FileMenuCreateNewMap
    // 
    FileMenuCreateNewMap.Name = "FileMenuCreateNewMap";
    FileMenuCreateNewMap.Size = new Size(194, 22);
    FileMenuCreateNewMap.Text = "Projektmappe …";
    // 
    // FileMenuOpen
    // 
    FileMenuOpen.DropDownItems.AddRange(new ToolStripItem[] { FileMenuOpenFile, FileMenuOpenMap });
    FileMenuOpen.Name = "FileMenuOpen";
    FileMenuOpen.Size = new Size(257, 22);
    FileMenuOpen.Text = "Ö&ffnen";
    // 
    // FileMenuOpenFile
    // 
    FileMenuOpenFile.Name = "FileMenuOpenFile";
    FileMenuOpenFile.ShortcutKeys = Keys.Control | Keys.O;
    FileMenuOpenFile.Size = new Size(227, 22);
    FileMenuOpenFile.Text = "Datei …";
    // 
    // FileMenuOpenMap
    // 
    FileMenuOpenMap.Name = "FileMenuOpenMap";
    FileMenuOpenMap.Size = new Size(227, 22);
    FileMenuOpenMap.Text = "Projekt oder Projektmappe …";
    // 
    // FileMenuAddProject
    // 
    FileMenuAddProject.Name = "FileMenuAddProject";
    FileMenuAddProject.Size = new Size(257, 22);
    FileMenuAddProject.Text = "Vorhandenes Projekt hinzufügen …";
    // 
    // toolStripMenuItem1
    // 
    toolStripMenuItem1.Name = "toolStripMenuItem1";
    toolStripMenuItem1.Size = new Size(254, 6);
    // 
    // FileMenuCloseTab
    // 
    FileMenuCloseTab.Name = "FileMenuCloseTab";
    FileMenuCloseTab.ShortcutKeys = Keys.Control | Keys.W;
    FileMenuCloseTab.Size = new Size(257, 22);
    FileMenuCloseTab.Text = "Tab schliessen";
    // 
    // FileMenuCloseMap
    // 
    FileMenuCloseMap.Name = "FileMenuCloseMap";
    FileMenuCloseMap.Size = new Size(257, 22);
    FileMenuCloseMap.Text = "Projektmappe schliessen";
    // 
    // toolStripMenuItem4
    // 
    toolStripMenuItem4.Name = "toolStripMenuItem4";
    toolStripMenuItem4.Size = new Size(254, 6);
    // 
    // FileMenuSave
    // 
    FileMenuSave.Name = "FileMenuSave";
    FileMenuSave.Size = new Size(257, 22);
    FileMenuSave.Text = "Speichern";
    // 
    // FileMenuSaveAs
    // 
    FileMenuSaveAs.Name = "FileMenuSaveAs";
    FileMenuSaveAs.Size = new Size(257, 22);
    FileMenuSaveAs.Text = "Speichern unter …";
    // 
    // FileMenuSaveAll
    // 
    FileMenuSaveAll.Name = "FileMenuSaveAll";
    FileMenuSaveAll.Size = new Size(257, 22);
    FileMenuSaveAll.Text = "Alles speichern";
    // 
    // toolStripMenuItem2
    // 
    toolStripMenuItem2.Name = "toolStripMenuItem2";
    toolStripMenuItem2.Size = new Size(254, 6);
    // 
    // FileMenuExit
    // 
    FileMenuExit.Name = "FileMenuExit";
    FileMenuExit.Size = new Size(257, 22);
    FileMenuExit.Text = "Beenden";
    // 
    // ViewMenu
    // 
    ViewMenu.DropDownItems.AddRange(new ToolStripItem[] { ViewMenuExplorer, ViewMenuProperties, ViewMenuOutput, ViewMenuRefresh });
    ViewMenu.Name = "ViewMenu";
    ViewMenu.Size = new Size(59, 20);
    ViewMenu.Text = "&Ansicht";
    // 
    // ViewMenuExplorer
    // 
    ViewMenuExplorer.Checked = true;
    ViewMenuExplorer.CheckOnClick = true;
    ViewMenuExplorer.CheckState = CheckState.Checked;
    ViewMenuExplorer.Name = "ViewMenuExplorer";
    ViewMenuExplorer.Size = new Size(235, 22);
    ViewMenuExplorer.Text = "Explorer";
    // 
    // ViewMenuOutput
    // 
    ViewMenuOutput.Checked = true;
    ViewMenuOutput.CheckOnClick = true;
    ViewMenuOutput.CheckState = CheckState.Checked;
    ViewMenuOutput.Name = "ViewMenuOutput";
    ViewMenuOutput.Size = new Size(235, 22);
    ViewMenuOutput.Text = "Ausgabe";
    // 
    // 
    // 
    // 
    // 
    // HelpMenu
    // 
    HelpMenu.DropDownItems.AddRange(new ToolStripItem[] { HelpMenuInfo });
    HelpMenu.Name = "HelpMenu";
    HelpMenu.Size = new Size(44, 20);
    HelpMenu.Text = "&Hilfe";
    // 
    // HelpMenuInfo
    // 
    HelpMenuInfo.Name = "HelpMenuInfo";
    HelpMenuInfo.Size = new Size(174, 22);
    HelpMenuInfo.Text = "Info zu SYNAPSE …";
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
    splitWorkspace.Panel1.Controls.Add(Explorer);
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
    // Explorer
    // 
    Explorer.Dock = DockStyle.Fill;
    Explorer.Location = new Point(0, 26);
    Explorer.Name = "Explorer";
    Explorer.Size = new Size(260, 663);
    Explorer.TabIndex = 1;
    // 
    // lblDocuments
    // 
    lblDocuments.Dock = DockStyle.Top;
    lblDocuments.Location = new Point(0, 0);
    lblDocuments.Name = "lblDocuments";
    lblDocuments.Padding = new Padding(5, 0, 0, 0);
    lblDocuments.Size = new Size(260, 26);
    lblDocuments.TabIndex = 0;
    lblDocuments.Text = "Explorer";
    lblDocuments.TextAlign = ContentAlignment.MiddleLeft;
    // 
    // MainToolbar
    // 
    MainToolbar.Font = new Font("Segoe UI", 9F);
    MainToolbar.Items.AddRange(new ToolStripItem[] { ToolbarNew, ToolbarOpen, ToolbarSave, ToolbarSaveAll, ToolbarOpenMap, ToolbarCloseTab });
    MainToolbar.Location = new Point(0, 24);
    MainToolbar.Name = "MainToolbar";
    MainToolbar.Size = new Size(1280, 25);
    MainToolbar.TabIndex = 25;
    MainToolbar.Text = "MainToolbar";
    // 
    // ToolbarNew
    // 
    ToolbarNew.DisplayStyle = ToolStripItemDisplayStyle.Image;
    ToolbarNew.Image = (Image)resources.GetObject("ToolbarNew.Image");
    ToolbarNew.ImageTransparentColor = Color.Magenta;
    ToolbarNew.Name = "ToolbarNew";
    ToolbarNew.Size = new Size(23, 22);
    ToolbarNew.Text = "Neuer Prompt";
    // 
    // ToolbarOpen
    // 
    ToolbarOpen.DisplayStyle = ToolStripItemDisplayStyle.Image;
    ToolbarOpen.Image = (Image)resources.GetObject("ToolbarOpen.Image");
    ToolbarOpen.ImageTransparentColor = Color.Magenta;
    ToolbarOpen.Name = "ToolbarOpen";
    ToolbarOpen.Size = new Size(23, 22);
    ToolbarOpen.Text = "Öffnen …";
    // 
    // ToolbarSave
    // 
    ToolbarSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
    ToolbarSave.Image = (Image)resources.GetObject("ToolbarSave.Image");
    ToolbarSave.ImageTransparentColor = Color.Magenta;
    ToolbarSave.Name = "ToolbarSave";
    ToolbarSave.Size = new Size(23, 22);
    ToolbarSave.Text = "Speichern";
    // 
    // ToolbarSaveAll
    // 
    ToolbarSaveAll.DisplayStyle = ToolStripItemDisplayStyle.Image;
    ToolbarSaveAll.Image = (Image)resources.GetObject("ToolbarSaveAll.Image");
    ToolbarSaveAll.ImageTransparentColor = Color.Magenta;
    ToolbarSaveAll.Name = "ToolbarSaveAll";
    ToolbarSaveAll.Size = new Size(23, 22);
    ToolbarSaveAll.Text = "Speichern";
    // 
    // ToolbarOpenMap
    // 
    ToolbarOpenMap.DisplayStyle = ToolStripItemDisplayStyle.Text;
    ToolbarOpenMap.Name = "ToolbarOpenMap";
    ToolbarOpenMap.Size = new Size(135, 22);
    ToolbarOpenMap.Text = "Projektmappe öffnen …";
    // 
    // ToolbarCloseTab
    // 
    ToolbarCloseTab.DisplayStyle = ToolStripItemDisplayStyle.Text;
    ToolbarCloseTab.Name = "ToolbarCloseTab";
    ToolbarCloseTab.Size = new Size(86, 22);
    ToolbarCloseTab.Text = "Tab schliessen";
    // 
    // MainForm
    // 
    AutoScaleDimensions = new SizeF(96F, 96F);
    AutoScaleMode = AutoScaleMode.Dpi;
    ClientSize = new Size(1280, 760);
    Controls.Add(splitWorkspace);
    Controls.Add(statusMain);
    Controls.Add(MainToolbar);
    Controls.Add(MainMenu);
    MainMenuStrip = MainMenu;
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
    MainMenu.ResumeLayout(false);
    MainMenu.PerformLayout();
    statusMain.ResumeLayout(false);
    statusMain.PerformLayout();
    splitWorkspace.Panel1.ResumeLayout(false);
    splitWorkspace.Panel2.ResumeLayout(false);
    ((ISupportInitialize)splitWorkspace).EndInit();
    splitWorkspace.ResumeLayout(false);
    MainToolbar.ResumeLayout(false);
    MainToolbar.PerformLayout();
    ResumeLayout(false);
    PerformLayout();
  }

  private ExplorerControl Explorer;
  private ToolStrip MainToolbar;
  private ToolStripButton ToolbarNew;
  private ToolStripButton ToolbarOpen;
  private ToolStripButton ToolbarSave;
  private ToolStripMenuItem FileMenuSaveAs;
  private ToolStripMenuItem FileMenuCloseTab;
  private ToolStripMenuItem FileMenuExit;
  private ToolStripMenuItem FileMenuCreate;
  private ToolStripMenuItem FileMenuCreateNewPrompt;
  private ToolStripMenuItem FileMenuCreateNewMap;
  private ToolStripMenuItem FileMenuCreateNewProject;
  private ToolStripMenuItem FileMenuOpen;
  private ToolStripMenuItem FileMenuOpenFile;
  private ToolStripMenuItem FileMenuOpenMap;
  private ToolStripMenuItem FileMenuAddProject;
  private ToolStripSeparator toolStripMenuItem1;
  private ToolStripMenuItem FileMenuCloseMap;
  private ToolStripMenuItem FileMenuSave;
  private ToolStripMenuItem FileMenuSaveAll;
  private ToolStripSeparator toolStripMenuItem2;
  private ToolStripButton ToolbarSaveAll;
  private ToolStripMenuItem HelpMenu;
  private ToolStripMenuItem HelpMenuInfo;
  private ToolStripSeparator toolStripMenuItem4;
  private ToolStripButton ToolbarOpenMap;
  private ToolStripButton ToolbarCloseTab;
}
