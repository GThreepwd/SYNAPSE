using System.Drawing;
using System.Windows.Forms;

namespace SYNAPSE.Controls;

partial class ProjectExplorerControl
{
  private TreeView tree;
  private System.ComponentModel.IContainer components;
  private ContextMenuStrip commands;

  protected override void Dispose(bool disposing)
  {
    if (disposing) components?.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    components = new System.ComponentModel.Container();
    tree = new TreeView();
    commands = new ContextMenuStrip(components);
    SuspendLayout();
    tree.Name = "tree";
    tree.Dock = DockStyle.Fill;
    tree.HideSelection = false;
    tree.LabelEdit = true;
    tree.ShowNodeToolTips = true;
    tree.ContextMenuStrip = commands;
    tree.TabIndex = 0;
    tree.FullRowSelect = true;
    tree.ShowLines = false;
    tree.PathSeparator = "/";
    AutoScaleDimensions = new SizeF(96F, 96F);
    AutoScaleMode = AutoScaleMode.Dpi;
    Controls.Add(tree);
    Name = "ProjectExplorerControl";
    Size = new Size(260, 640);
    ResumeLayout(false);
  }
}
