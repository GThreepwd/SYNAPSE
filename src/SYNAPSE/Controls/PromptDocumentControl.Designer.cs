using System.Drawing;
using System.Windows.Forms;

namespace SYNAPSE.Controls;

partial class PromptDocumentControl
{
  private TextBox txtPrompt;

  private void InitializeComponent()
  {
    txtPrompt = new TextBox();
    SuspendLayout();
    //
    // txtPrompt
    //
    txtPrompt.AcceptsReturn = true;
    txtPrompt.AcceptsTab = true;
    txtPrompt.Dock = DockStyle.Fill;
    txtPrompt.Font = new Font("Consolas", 10.5F);
    txtPrompt.MaxLength = 0;
    txtPrompt.Multiline = true;
    txtPrompt.Name = "txtPrompt";
    txtPrompt.PlaceholderText = "Hier den Prompt eingeben …";
    txtPrompt.ScrollBars = ScrollBars.Vertical;
    txtPrompt.TabIndex = 0;
    //
    // PromptDocumentControl
    //
    AutoScaleDimensions = new SizeF(96F, 96F);
    AutoScaleMode = AutoScaleMode.Dpi;
    Controls.Add(txtPrompt);
    Name = "PromptDocumentControl";
    Padding = new Padding(8);
    Size = new Size(700, 420);
    ResumeLayout(false);
    PerformLayout();
  }
}
