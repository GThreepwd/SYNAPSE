using System.Text;

namespace SYNAPSE.Documents;

// Das Textfeld braucht CRLF. Für die Datei bleiben Kodierung und Zeilenende getrennt.
internal sealed class TextFile
{
  private static readonly Encoding[] WithBom =
  {
    new UTF32Encoding(false, true, true), new UTF32Encoding(true, true, true),
    new UTF8Encoding(true, true), new UnicodeEncoding(false, true, true),
    new UnicodeEncoding(true, true, true)
  };

  private Encoding _encoding = new UTF8Encoding(false, true);

  private string _lineEnd = "\r\n";
  private string? _original;

  public string EncodingName => _encoding.WebName.ToUpperInvariant() + (_encoding.GetPreamble().Length > 0 ? " mit BOM" : " ohne BOM");

  public string LineEndName => _lineEnd switch { "\n" => "LF", "\r" => "CR", _ => "CRLF" };

  public string Read(string path)
  {
    var bytes = File.ReadAllBytes(path);

    Encoding encoding = new UTF8Encoding(false, true);

    foreach(var candidate in WithBom)
    {
      if(!bytes.AsSpan().StartsWith(candidate.GetPreamble()))
        continue;

      encoding = candidate;
      break;
    }

    var offset = encoding.GetPreamble().Length;
    var text = encoding.GetString(bytes, offset, bytes.Length - offset);

    if(text.Contains('\0'))
      throw new InvalidDataException("Die Datei enthält Binärdaten.");

    _encoding = encoding;
    _original = text;

    int first = text.IndexOfAny(new[] { '\r', '\n' });

    _lineEnd = first < 0 ? "\r\n" : text[first] == '\n' ? "\n" :
      first + 1 < text.Length && text[first + 1] == '\n' ? "\r\n" : "\r";

    return Normalize(text, "\r\n");
  }

  private static string Normalize(string value, string end) =>
    value.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", end);

  public void Write(string path, string displayText)
  {
    string value = _original != null && Normalize(_original, "\r\n") == displayText
      ? _original : Normalize(displayText, _lineEnd);

    var temp = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!, Path.GetRandomFileName());

    using(var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
    {
      try
      {
        stream.Write(_encoding.GetPreamble());
        stream.Write(_encoding.GetBytes(value));
        stream.Flush(true);
      }
      catch
      {
        stream.Dispose();
        File.Delete(temp);
        throw;
      }
    }
    try
    {
      if(File.Exists(path))
        File.Replace(temp, path, null);
      else
        File.Move(temp, path);

      _original = value;
    }
    finally
    {
      File.Delete(temp);
    }
  }
}
