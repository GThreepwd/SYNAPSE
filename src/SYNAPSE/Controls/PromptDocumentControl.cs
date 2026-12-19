using SYNAPSE.Documents;
using SYNAPSE.Models;

namespace SYNAPSE.Controls;

public partial class PromptDocumentControl : UserControl, IDocument
{
  private readonly TextFile _file = new();

  private string _title = "Prompt";

  private bool _loading;

  public event EventHandler? StateChanged;
  public event EventHandler? ContentChanged;

  public PromptDocumentControl()
  {
    InitializeComponent();

    txtPrompt.TextChanged += (_, _) =>
    {
      if(_loading)
        return;

      if(!IsModified)
      {
        IsModified = true;
        StateChanged?.Invoke(this, EventArgs.Empty);
      }

      ContentChanged?.Invoke(this, EventArgs.Empty);
    };
  }

  public bool IsModified { get; private set; }

  public string? FilePath { get; private set; }

  public string Title => FilePath == null ? _title : Path.GetFileName(FilePath);

  public bool CanSave => true;

  Control IDocument.View => this;

  public void InitializeDocument(string title, string? path)
  {
    _loading = true;

    try
    {
      _title = title;

      txtPrompt.Text = path == null ? string.Empty : _file.Read(path);
      txtPrompt.ClearUndo();
      txtPrompt.Select(0, 0);

      FilePath = path;

      IsModified = false;
    }
    finally
    {
      _loading = false;
    }
  }

  public string GetPrompt() => txtPrompt.Text;

  public void SaveTo(string path)
  {
    _file.Write(path, GetPrompt());

    IsModified = false;

    FileRenamed(path);
  }

  public void FileRenamed(string newPath)
  {
    FilePath = newPath;
    StateChanged?.Invoke(this, EventArgs.Empty);
  }

  public object GetProperties() =>
    new TextProperties(FilePath, Title, GetPrompt(), IsModified, _file.EncodingName, _file.LineEndName);
}
