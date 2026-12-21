#nullable enable
using SYNAPSE.Models;

namespace SYNAPSE.Controls;

public partial class PromptDocumentControl
{
  internal WorkspaceSettingsDocument CapturePosition() => new()
  {
    FilePath = FilePath,
    EmptyPrompt = FilePath == null && !IsModified && txtPrompt.TextLength == 0,
    SelectionStart = txtPrompt.SelectionStart,
    SelectionLength = txtPrompt.SelectionLength
  };

  internal void RestorePosition(WorkspaceSettingsDocument saved)
  {
    var (start, length) = saved.SelectionFor(txtPrompt.TextLength);

    txtPrompt.Select(start, length);
    txtPrompt.ScrollToCaret();
  }
}
