using SYNAPSE.Documents;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Forms;

public partial class MainForm
{
  private bool _writingDocuments;
  private bool _writingMap;

  private Task SaveCurrentAsync()
  {
    var target = SaveTarget();

    return SaveSelectionAsync(target, false);
  }

  private Task SaveCurrentAsAsync()
  {
    var target = SaveTarget();

    return SaveSelectionAsync(target, true);
  }

  private async Task SaveAllAsync()
  {
    await SaveSessionAsync(true);
  }

  private async Task SaveAndExitAsync()
  {
    if(!await SaveSessionAsync(true))
      return;

    BeginInvoke(new Action(Close));
  }

  private async Task SaveSelectionAsync(object? target, bool saveAs)
  {
    switch(target)
    {
      case IDocument doc:
        if(saveAs ? _documents.SaveAs(doc, GetDefaultDirectory()) : _documents.Save(doc, GetDefaultDirectory())) Inspect(doc);
        break;
      case WorkspaceProject { Project: not null } project when !saveAs:
        await SaveSessionAsync(false, project);
        break;
      case WorkspaceDocument:
        await SaveSessionAsync(false, saveAs: saveAs);
        break;
    }
  }

  private bool InScope(IDocument doc, bool all, WorkspaceProject? project = null) =>
    doc.IsModified && (all || (_manager.CurrentWorkspace is { } map && SaveScope.Includes(map, project, doc.FilePath)));

  // Erst die untergeordneten Dateien, danach Projektdefinitionen und zuletzt die Mappe.
  // Ein Abbruch beendet den Lauf. Erfolgreich gespeicherte Dateien bleiben gespeichert.
  private async Task<bool> SaveSessionAsync(bool all, WorkspaceProject? project = null, bool saveAs = false)
  {
    var map = _manager.CurrentWorkspace;

    var saveMap = map != null && project == null && (!all || _manager.IsDirty);

    string? destination = null;

    if(saveMap && (saveAs || map!.FilePath == null))
    {
      destination = NewPath("Projektmappe speichern unter", MapFilter, "synws");

      if(destination == null)
        return false;
    }

    var documents = _documents.OpenDocuments.Where(doc => InScope(doc, all, project))
      .OrderBy(doc => doc.FilePath != null).ToArray();

    try
    {
      _writingDocuments = true;

      foreach(var doc in documents)
        if(!_documents.Save(doc, GetDefaultDirectory())) return false;

      _writingDocuments = false;

      await SaveProjectPropertiesAsync(project);

      if(saveMap)
      {
        _writingMap = true;

        if(destination != null)
          await _manager.SaveWorkspaceAsAsync(destination);
        else
          await _manager.SaveWorkspaceAsync();

        Log("Projektmappe gespeichert – " + _manager.WorkspaceFilePath);
      }
      return true;
    }
    finally
    {
      _writingDocuments = _writingMap = false;

      UpdateProperties();

      RefreshFileCommands();
    }
  }

  private bool Pending(bool all) => _manager.IsDirty || _editedProjects.Count > 0 ||
    _documents.OpenDocuments.Any(doc => InScope(doc, all));

  private async Task<bool> ConfirmMapChangeAsync()
  {
    if(!_manager.IsOpen || !Pending(false))
      return true;

    var answer = MessageBox.Show(this,
      $"Änderungen an «{_manager.CurrentWorkspace!.Name}», ihren Projekten und zugehörigen Dateien speichern?\n" +
      "Bei Nein bleiben offene Dokumente mit ihren Änderungen im Editor erhalten.",
      "SYNAPSE", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

    return answer == DialogResult.No || (answer == DialogResult.Yes && await SaveSessionAsync(false));
  }

  private bool CanExitProjectMap()
  {
    if(_mapBusy || _manager.IsBusy)
      return false;

    if(!Pending(true))
      return true;

    var answer = MessageBox.Show(this,
      "Alle Änderungen vor dem Beenden speichern?\nBei Nein werden ungespeicherte Änderungen verworfen.",
      "SYNAPSE", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

    if(answer == DialogResult.No)
      return true;

    if(answer == DialogResult.Yes)
      _ = RunProjectCommandAsync(SaveAndExitAsync);

    return false;
  }
}
