using SYNAPSE.Controls;

using System.Text;

namespace SYNAPSE.Documents;

internal sealed class DocumentManager
{
  public const string Filter = "Textdateien|*.md;*.txt;*.json;*.xml;*.yaml;*.yml;*.csv;*.log|Alle Dateien|*.*";

  private readonly TabControl _tabs;
  private readonly Form _owner;
  private readonly Action<string> _log;

  private int _counter;

  public event Action? Changed;

  public event Action? Saved;

  public event Action<IDocument>? ContentChanged;

  public DocumentManager(Form owner, TabControl tabs, Action<string> log)
  {
    _owner = owner;
    _tabs = tabs;
    _log = log;
    _tabs.SelectedIndexChanged += (_, _) => Changed?.Invoke();
  }

  public IDocument? Active => _tabs.SelectedTab?.Tag as IDocument;

  public IEnumerable<IDocument> OpenDocuments =>
    _tabs.TabPages.Cast<TabPage>().Select(p => p.Tag).OfType<IDocument>();

  public IDocument? Find(string path) => OpenDocuments.FirstOrDefault(d =>
    string.Equals(d.FilePath, path, StringComparison.OrdinalIgnoreCase));

  private TabPage? Page(IDocument doc) =>
    _tabs.TabPages.Cast<TabPage>().FirstOrDefault(p => ReferenceEquals(p.Tag, doc));

  public void Activate(IDocument doc)
  {
    if(Page(doc) is not TabPage page) 
      return;

    _tabs.SelectedTab = page;

    doc.View.Select();
  }

  public void NewPrompt() => OpenText(null);

  public void OpenText(string? path)
  {
    if(path != null && Find(path) is IDocument existing)
    {
      Activate(existing);
      return;
    }

    var editor = new PromptDocumentControl();

    try
    {
      editor.InitializeDocument(path == null ? $"Prompt {++_counter}" : Path.GetFileName(path), path);
    }
    catch(Exception ex) when(IsFileError(ex))
    {
      editor.Dispose();
      ShowError(ex);
      return;
    }

    Add(editor);

    if(path != null)
      _log("Geöffnet – " + path);
  }

  public void Add(IDocument doc)
  {
    if(Page(doc) != null)
    {
      Activate(doc);
      return;
    }

    if(doc.FilePath is string path && Find(path) != null)
      throw new InvalidOperationException("Die Datei ist bereits geöffnet.");

    var page = new TabPage { Tag = doc };

    doc.View.Dock = DockStyle.Fill;

    page.Controls.Add(doc.View);

    doc.StateChanged += OnStateChanged;
    doc.ContentChanged += OnContentChanged;

    SetCaption(page, doc);

    _tabs.TabPages.Add(page);
    _tabs.SelectedTab = page;

    Changed?.Invoke();

    doc.View.Select();
  }

  private static void SetCaption(TabPage page, IDocument doc)
  {
    page.Text = doc.Title + (doc.IsModified ? " *" : "");
    page.ToolTipText = doc.FilePath ?? doc.Title;
  }

  private void OnStateChanged(object? sender, EventArgs e)
  {
    if(sender is IDocument doc && Page(doc) is TabPage page)
      SetCaption(page, doc);

    Changed?.Invoke();
  }

  private void OnContentChanged(object? sender, EventArgs e)
  {
    if(sender is IDocument doc)
      ContentChanged?.Invoke(doc);
  }

  public bool Save(IDocument doc, string? initialFolder)
  {
    if(doc.FilePath == null)
      return SaveAs(doc, initialFolder);

    if(!doc.CanSave)
      return false;

    return !doc.IsModified || WriteDocument(doc, doc.FilePath);
  }

  public bool SaveAs(IDocument doc, string? initialFolder)
  {
    if(!doc.CanSave)
      return false;

    using var dialog = new SaveFileDialog
    {
      Filter = "Markdown (*.md)|*.md|Text (*.txt)|*.txt|Alle Dateien|*.*",
      FilterIndex = 3,
      DefaultExt = "txt",
      OverwritePrompt = true,
      Title = "Speichern unter",
      FileName = doc.FilePath == null ? doc.Title + ".txt" : doc.Title,
      InitialDirectory = Path.GetDirectoryName(doc.FilePath) ?? initialFolder ?? string.Empty
    };

    if(dialog.ShowDialog(_owner) != DialogResult.OK)
      return false;

    if(Find(dialog.FileName) is IDocument other && other != doc)
    {
      MessageBox.Show(_owner, "Die Zieldatei ist bereits in einem anderen Tab geöffnet.", "SYNAPSE");
      return false;
    }

    return WriteDocument(doc, dialog.FileName);
  }

  private bool WriteDocument(IDocument doc, string path)
  {
    if(path.EndsWith(".synproj", StringComparison.OrdinalIgnoreCase) ||
        path.EndsWith(".synws", StringComparison.OrdinalIgnoreCase))
    {
      MessageBox.Show(_owner, "Für Dokumente bitte eine andere Dateiendung wählen.", "SYNAPSE");
      return false;
    }

    try
    {
      doc.SaveTo(path);
    }
    catch(Exception ex) when(IsFileError(ex))
    {
      ShowError(ex);
      return false;
    }

    _log("Gespeichert – " + path);

    Saved?.Invoke();

    return true;
  }

  private bool CanClose(IDocument doc, string? folder)
  {
    if(!doc.IsModified)
      return true;

    Activate(doc);

    var answer = MessageBox.Show(_owner, $"Änderungen an «{doc.Title}» speichern?",
      "SYNAPSE", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

    return answer == DialogResult.No || (answer == DialogResult.Yes && Save(doc, folder));
  }

  public bool CanCloseAll(string? folder) => OpenDocuments.ToArray().All(d => CanClose(d, folder));

  public void Close(IDocument doc, string? folder)
  {
    if(Page(doc) is not TabPage page || !CanClose(doc, folder))
      return;

    doc.StateChanged -= OnStateChanged;
    doc.ContentChanged -= OnContentChanged;

    _tabs.TabPages.Remove(page);

    page.Dispose();

    Changed?.Invoke();
  }

  public bool Rename(string path, string newName)
  {
    try
    {
      var target = FileOperations.Rename(path, newName, p => Find(p) != null);

      if(target == path)
        return true;

      Find(path)?.FileRenamed(target);

      _log($"Umbenannt – {path} → {newName}");

      return true;
    }
    catch(Exception ex) when(IsFileError(ex)) { ShowError(ex); return false; }
  }

  private static bool IsFileError(Exception ex) => ex is IOException or UnauthorizedAccessException
    or InvalidDataException or ArgumentException or NotSupportedException;

  private void ShowError(Exception ex)
  {
    var message = ex is DecoderFallbackException ? "Unbekannte Textkodierung oder Binärdatei." : ex.Message;

    _log(message);

    MessageBox.Show(_owner, message, "Datei", MessageBoxButtons.OK, MessageBoxIcon.Warning);
  }
}
