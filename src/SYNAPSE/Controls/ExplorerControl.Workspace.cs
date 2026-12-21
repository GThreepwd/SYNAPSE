using SYNAPSE.Models;

namespace SYNAPSE.Controls;

public partial class ExplorerControl
{
  // Die Mappe wird asynchron nach dem Layout geladen. Erst beim Aufbau
  // des passenden Baums anwenden. Alte absolute Ordnerpfade ignorieren.
  private const string StatePrefix = "explorer:v1/";
  private HashSet<string>? _pendingExpansion;

  internal void RestoreExplorer(WorkspaceSettings state)
  {
    _pendingExpansion = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    foreach(var key in state.ExpandedFolders)
    {
      if(key.StartsWith(StatePrefix, StringComparison.Ordinal))
        _pendingExpansion.Add(key);
    }
  }

  internal void CaptureExplorer(WorkspaceSettings state)
  {
    state.ExpandedFolders.Clear();

    if(_mapNode != null)
      RememberExpansion(_mapNode, state.ExpandedFolders);
  }

  private static void RememberExpansion(TreeNode node, ICollection<string> keys)
  {
    // Auch bei vollständig eingeklappter Mappe einen Eintrag speichern.
    if(node.Parent == null)
      keys.Add(node.Name + "/state");

    if(node.Tag is DirectoryInfo && node.Nodes.Count > 0 && node.Nodes[0].Tag != null)
      keys.Add(node.Name + "/loaded");

    if(node.IsExpanded)
      keys.Add(node.Name);

    foreach(TreeNode child in node.Nodes)
    {
      if(child.Name.Length > 0 && child.Nodes.Count > 0)
        RememberExpansion(child, keys);
    }
  }

  private void ApplyExpansion(TreeNode node, HashSet<string> keys)
  {
    // Ein gespeicherter Schlüssel ist nie ein Dateipfad zum Öffnen.
    // Nur vorhandene Kinder eines bekannten Projektordners nachladen.
    if(node.Tag is DirectoryInfo directory && keys.Contains(node.Name + "/loaded"))
      PopulateIfNeeded(node, directory);

    foreach(TreeNode child in node.Nodes)
    {
      if(child.Name.Length > 0 && child.Nodes.Count > 0)
        ApplyExpansion(child, keys);
    }

    if(keys.Contains(node.Name))
      node.Expand();
    else if(node.IsExpanded)
      node.Collapse(true);
  }

  private static TreeNode? FindNode(TreeNode node, string key)
  {
    if(string.Equals(node.Name, key, StringComparison.OrdinalIgnoreCase))
      return node;

    foreach(TreeNode child in node.Nodes)
    {
      var match = FindNode(child, key);

      if(match != null)
        return match;
    }

    return null;
  }
}
