using SYNAPSE.Models;

namespace SYNAPSE.Controls;

public partial class ProjectExplorerControl
{
  internal void CaptureExplorer(WorkspaceSettings state)
  {
    state.ProjectFolder = RootPath;

    state.OpenDocumentsExpanded = _documents.IsExpanded;

    var expanded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    Remember(_folder, expanded);

    state.ExpandedFolders = new List<string>(expanded);
  }

  internal void RestoreExplorer(WorkspaceSettings state)
  {
    if(state.ProjectFolder is not string path)
      return;

    if(!Path.IsPathFullyQualified(path) || !Directory.Exists(path))
    {
      Error?.Invoke("Projektordner nicht verfügbar – " + path);
      return;
    }

    var root = new DirectoryInfo(path);
    var expanded = new HashSet<string>(state.ExpandedFolders, StringComparer.OrdinalIgnoreCase);

    tree.BeginUpdate();

    _sync = true;

    try
    {
      _folder.Tag = root;
      _folder.Text = root.Name;
      _folder.ToolTipText = path;

      // Populate verwendet nur tatsächlich im Ordner gefundene Unterverzeichnisse.
      Populate(_folder, root, expanded);

      if(expanded.Contains(root.FullName))
        _folder.Expand();
      else
        _folder.Collapse();
    }
    finally
    {
      _sync = false;

      tree.EndUpdate();
    }
  }

  internal void RestoreDocumentGroup(bool expanded)
  {
    _sync = true;

    try
    {
      if(expanded)
        _documents.Expand();
      else
        _documents.Collapse();
    }
    finally
    {
      _sync = false;
    }
  }
}
