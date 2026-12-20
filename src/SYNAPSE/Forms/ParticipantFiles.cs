using SYNAPSE.Forms.PropertyViews;
using SYNAPSE.Services.Workspaces;

using System.Text.RegularExpressions;

namespace SYNAPSE.Forms;

/// <summary>Die ID bleibt stabil. Der Dateiname ist unabhängig vom Anzeigenamen.</summary>
internal static class ParticipantFiles
{
  private const string Prefix = "Participants/";

  private static bool Reserved(string name) =>
    Regex.IsMatch(name.Split('.')[0].TrimEnd(), @"^(CON|PRN|AUX|NUL|CONIN\$|CONOUT\$|(?:COM|LPT)[0-9¹²³])$",
      RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

  private static bool Invalid(char c) => c < 32 || "<>:\"/\\|?*".Contains(c);

  private static string Stem(string name)
  {
    var stem = new string(name.Select(c => Invalid(c) ? '_' : c).ToArray()).Trim().TrimEnd('.', ' ');

    if(stem.EndsWith(".md", StringComparison.OrdinalIgnoreCase))
      stem = stem[..^3].TrimEnd('.', ' ');

    if(stem.Length > 100) 
      stem = stem[..(char.IsHighSurrogate(stem[99]) ? 99 : 100)].TrimEnd('.', ' ');

    if(stem.Length == 0)
      return "Teilnehmer";

    return Reserved(stem) ? "_" + stem : stem;
  }

  private static string FileName(string value)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(value);

    var name = value.Trim().Replace('\\', '/');

    if(name.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
      name = name[Prefix.Length..];

    if(name.EndsWith(".md", StringComparison.OrdinalIgnoreCase)) 
      name = name[..^3];

    if(string.IsNullOrWhiteSpace(name) || name.Any(Invalid) || name.EndsWith('.') ||
      name != name.Trim() || Reserved(name) || name.Length > 240)
      throw new ArgumentException("Bitte einen gültigen Windows-Dateinamen ohne Unterordner eingeben, z. B. OpenAI.md.");

    return name + ".md";
  }

  private static string Folder(WorkspaceProject entry) =>
    Path.Combine(Path.GetDirectoryName(entry.FullPath)!, "Participants");

  private static void CheckFolder(string folder)
  {
    if(Path.Exists(folder) && (File.GetAttributes(folder) & FileAttributes.ReparsePoint) != 0)
      throw new IOException("Der Ordner Participants darf keine Verknüpfung sein.");
  }

  internal static HashSet<string> Existing(WorkspaceProject entry)
  {
    var folder = Folder(entry);

    CheckFolder(folder);

    var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    if(Directory.Exists(folder))
    {
      foreach(var path in Directory.EnumerateFileSystemEntries(folder))
        used.Add(Prefix + Path.GetFileName(path));
    }

    foreach(var p in entry.Project!.Participants) 
      used.Add(p.SystemPromptFile.Replace('\\', '/'));

    return used;
  }

  internal static string Available(WorkspaceProject entry, string name, string? custom = null)
  {
    var used = Existing(entry);

    if(custom != null)
    {
      var file = FileName(custom);

      if(used.Contains(Prefix + file))
        throw new IOException($"«{file}» ist bereits belegt. Bitte einen anderen Namen wählen.");

      return file;
    }

    return Suggest(used, name);
  }

  internal static string Suggest(HashSet<string> used, string name)
  {
    var stem = Stem(name);

    string candidate = stem + ".md";

    for(int i = 2; used.Contains(Prefix + candidate); i++)
      candidate = $"{stem} ({i}).md";

    return candidate;
  }

  internal static string Destination(WorkspaceProject entry, string file)
  {
    var folder = Folder(entry);

    Directory.CreateDirectory(folder);

    CheckFolder(folder);

    return Path.Combine(folder, FileName(file));
  }

  // Der bisherige Pfad muss bis zum Speichern und auch bei «Verwerfen» funktionieren.
  internal static void Change(ParticipantSelection selection, string value, Action<string, string>? beforeCopy = null)
  {
    var file = FileName(value);

    var relative = Prefix + file;

    if(string.Equals(selection.Participant.SystemPromptFile.Replace('\\', '/'), relative,
        StringComparison.OrdinalIgnoreCase)) return;

    var source = ParticipantEditor.PromptPath(selection);

    var target = Destination(selection.Entry, Available(selection.Entry, "", file));

    beforeCopy?.Invoke(source, target);

    File.Copy(source, target, overwrite: false);

    selection.Participant.SystemPromptFile = relative;
  }
}
