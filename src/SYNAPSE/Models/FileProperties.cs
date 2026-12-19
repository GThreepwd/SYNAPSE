using System.ComponentModel;

namespace SYNAPSE.Models;

internal class FileProperties
{
  [Category("Allgemein"), DisplayName("Name")]
  public string Name { get; }

  [Category("Allgemein"), DisplayName("Typ")]
  public string Kind { get; }

  [Category("Allgemein"), DisplayName("Vollständiger Pfad")]
  public string FullPath { get; }

  [Category("Dateisystem"), DisplayName("Grösse"), Description("Gespeicherte Grösse auf dem Datenträger.")]
  public string Size { get; } = "–";

  [Category("Dateisystem"), DisplayName("Geändert am")]
  public string Modified { get; } = "–";

  [Category("Dateisystem"), DisplayName("Attribute")]
  public string Attributes { get; } = "–";

  public FileProperties(string? path, string name, bool folder = false)
  {
    Name = name;
    FullPath = path ?? "Noch nicht gespeichert";
    Kind = folder ? "Ordner" : path == null ? "Textentwurf" :
      Path.GetExtension(path).ToLowerInvariant() switch
      {
        ".md" => "Markdown", ".txt" => "Text", ".json" => "JSON",
        "" => "Datei", var ext => ext.TrimStart('.').ToUpperInvariant()
      };

    if (path == null) return;
    try
    {
      FileSystemInfo item = folder ? new DirectoryInfo(path) : new FileInfo(path);
      if (!item.Exists) { Attributes = "Nicht verfügbar"; return; }
      if (item is FileInfo file) Size = $"{file.Length:N0} Bytes";
      Modified = item.LastWriteTime.ToString("dd.MM.yyyy HH:mm:ss");
      Attributes = item.Attributes.ToString();
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
      Attributes = "Nicht verfügbar";
    }
  }
}

internal sealed class TextProperties : FileProperties
{
  [Category("Editor"), DisplayName("Zeilen")]
  public int Lines { get; }

  [Category("Editor"), DisplayName("Zeichen"), Description("Anzahl UTF-16-Codeeinheiten im Editor inklusive Zeilenumbrüchen.")]
  public int Characters { get; }

  [Category("Editor"), DisplayName("Ungespeichert")]
  public string Dirty { get; }

  [Category("Editor"), DisplayName("Kodierung")]
  public string EncodingName { get; }

  [Category("Editor"), DisplayName("Zeilenende"), Description("Bei gemischten Zeilenenden gilt nach Bearbeitung das erste Format.")]
  public string LineEnd { get; }

  public TextProperties(string? path, string title, string text, bool dirty, string encoding, string lineEnd)
    : base(path, title)
  {
    Lines = text.Length == 0 ? 0 : 1;
    foreach (char ch in text) if (ch == '\n') Lines++;
    Characters = text.Length;
    Dirty = dirty ? "Ja" : "Nein";
    EncodingName = encoding;
    LineEnd = lineEnd;
  }
}
