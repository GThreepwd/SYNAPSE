using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Forms;

/// <summary>Ordnet offene Dateien anhand der Projektdefinitionen zu, unabhängig vom aktiven Projekt.</summary>
internal static class SaveScope
{
  internal static bool Includes(WorkspaceDocument map, WorkspaceProject? selected, string? path)
  {
    if(string.IsNullOrWhiteSpace(path))
      return false;

    var file = Path.GetFullPath(path);

    if(file.EndsWith(".synproj", StringComparison.OrdinalIgnoreCase) ||
       file.EndsWith(".synws", StringComparison.OrdinalIgnoreCase)) return false;

    // Explizite Dateiverweise haben Vorrang vor Ordnern. Bei verschachtelten
    // Ordnern gewinnt der genaueste Treffer. Geteilte Dateien zählen für beide.
    int best = 0;
    bool matches = false;

    foreach(var entry in map.Projects)
    {
      if(entry.Project == null) 
        continue;

      int score = Match(entry, file);

      if(score == 0 || score < best)
        continue;

      if(score > best) 
        matches = false;

      best = score;

      matches |= selected == null || selected.ProjectId == entry.ProjectId;
    }
    return matches;
  }

  private static int Match(WorkspaceProject entry, string file)
  {
    var project = entry.Project!;

    var root = Path.GetDirectoryName(entry.FullPath)!;

    string Resolve(string name) => Path.GetFullPath(name.Replace('\\', '/'), root);

    bool Same(string? relative) => relative != null &&
      string.Equals(Resolve(relative), file, StringComparison.OrdinalIgnoreCase);

    var docs = project.Documents;

    if(Same(docs.Research) || Same(docs.InitialMessage) || Same(docs.Instructions) ||
      project.Participants.Any(p => Same(p.SystemPromptFile))) return int.MaxValue;

    int Depth(string directory)
    {
      var prefix = Path.EndsInDirectorySeparator(directory) ? directory : directory + Path.DirectorySeparatorChar;

      return file.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? prefix.Length : 0;
    }

    var dirs = project.Directories;

    int depth = Depth(root);

    foreach(var dir in new[] { dirs.Documents, dirs.Sessions, dirs.Attachments, dirs.Exports, dirs.Results })
      depth = Math.Max(depth, Depth(Resolve(dir)));

    return depth;
  }
}
