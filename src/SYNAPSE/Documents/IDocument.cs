namespace SYNAPSE.Documents;

// Der Manager kennt nur diese Schnittstelle. Auch reine Ansichten sind möglich.
public interface IDocument
{
  event EventHandler? StateChanged;
  event EventHandler? ContentChanged;

  Control View { get; }

  string Title { get; }

  string? FilePath { get; }

  bool IsModified { get; }

  bool CanSave { get; }

  object GetProperties();

  void SaveTo(string path);

  void FileRenamed(string newPath);
}
