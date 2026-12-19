using System.Text.RegularExpressions;

namespace SYNAPSE.Documents;

internal static class FileOperations
{
  public static string Rename(string source, string name, Func<string, bool> isOpen)
  {
    if(string.IsNullOrWhiteSpace(name) || name != name.Trim() || name.EndsWith('.') ||
        name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.IndexOfAny(new[] { '/', '\\', ':' }) >= 0 ||
        Regex.IsMatch(name, @"^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])(\.|$)", RegexOptions.IgnoreCase))
      throw new ArgumentException("Bitte einen gültigen Dateinamen ohne Pfad eingeben.");

    string target = Path.Combine(Path.GetDirectoryName(source)!, name);

    if(target == source)
      return source;

    if(isOpen(target) || File.Exists(target) || Directory.Exists(target))
      throw new IOException("Der neue Name ist bereits belegt. Es wurde nichts überschrieben.");

    File.Move(source, target, overwrite: false);

    return target;
  }
}
