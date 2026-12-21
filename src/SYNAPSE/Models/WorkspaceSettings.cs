using System.Text.Json;

namespace SYNAPSE.Models;

/// <summary>Lokale Sitzung. Enthält Pfade und UI-Zustand, keine Dokumentinhalte.</summary>
internal sealed class WorkspaceSettings
{
  public int Version { get; set; } = 1;
  public int Left { get; set; }
  public int Top { get; set; }
  public int Width { get; set; }
  public int Height { get; set; }
  public bool Maximized { get; set; }
  public string? Monitor { get; set; }

  // Die Grössen der festen Panels werden auf 96 DPI normiert.
  public int ExplorerWidth { get; set; } = 260;
  public int PropertiesWidth { get; set; } = 300;
  public int OutputHeight { get; set; } = 160;
  public bool ExplorerVisible { get; set; } = true;
  public bool PropertiesVisible { get; set; } = true;
  public bool OutputVisible { get; set; } = true;

  public string? LastWorkspacePath { get; set; }
  public string? ProjectFolder { get; set; }
  public List<string> ExpandedFolders { get; set; } = new();
  public bool OpenDocumentsExpanded { get; set; } = true;
  public List<WorkspaceSettingsDocument> Documents { get; set; } = new();
  public int ActiveTab { get; set; } = -1;

  internal static string SettingsPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SYNAPSE", "Workspace.json");

  private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

  internal static WorkspaceSettings? Load(string file, Action<string> log)
  {
    try
    {
      using var input = File.OpenRead(file);

      var state = JsonSerializer.Deserialize<WorkspaceSettings>(input, JsonOptions);

      if(state == null || state.Version != 1 || state.Documents == null || state.ExpandedFolders == null)
        throw new JsonException("Ungültiges oder unbekanntes Sitzungsformat.");

      // Null-Einträge dürfen den Tab-Index der übrigen Dateien nicht verschieben.
      for(int i = 0; i < state.Documents.Count; i++)
        state.Documents[i] ??= new WorkspaceSettingsDocument();

      state.ExpandedFolders.RemoveAll(string.IsNullOrWhiteSpace);

      return state;
    }
    catch(Exception ex) when(ex is FileNotFoundException or DirectoryNotFoundException)
    {
      return null;
    }
    catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException)
    {
      log("Arbeitsumgebung konnte nicht geladen werden – " + ex.Message);
      return null;
    }
  }

  internal void Save(string file)
  {
    var folder = Path.GetDirectoryName(Path.GetFullPath(file))!;

    Directory.CreateDirectory(folder);

    var temp = Path.Combine(folder, Path.GetRandomFileName());

    try
    {
      using(var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
      {
        JsonSerializer.Serialize(output, this, JsonOptions);
        output.Flush(true);
      }

      File.Move(temp, file, overwrite: true);
    }
    finally
    {
      if(File.Exists(temp))
        File.Delete(temp);
    }
  }

  internal Rectangle FitBounds(Rectangle area, Size minimum, Size fallback)
  {
    int w = Math.Clamp(Width > 0 ? Width : fallback.Width, Math.Min(area.Width, minimum.Width), area.Width);
    int h = Math.Clamp(Height > 0 ? Height : fallback.Height, Math.Min(area.Height, minimum.Height), area.Height);
    int x = Math.Clamp(Left, area.Left, area.Right - w);
    int y = Math.Clamp(Top, area.Top, area.Bottom - h);

    return new Rectangle(x, y, w, h);
  }

  internal static int InPixels(int logicalSize, int dpi)
    => (int)Math.Round(Math.Clamp(logicalSize, 0, 100000) * (Math.Max(1, dpi) / 96.0));

  internal static int InLogicalUnits(int pixels, int dpi)
    => (int)Math.Round(pixels * 96.0 / Math.Max(1, dpi));

  internal static int? SplitDistance(int usable, int min1, int min2, int requested, bool fixedFirst)
  {
    if(usable < min1 + min2)
      return null;

    return Math.Clamp(fixedFirst ? requested : usable - requested, min1, usable - min2);
  }
}

internal sealed class WorkspaceSettingsDocument
{
  public string? FilePath { get; set; }
  public bool EmptyPrompt { get; set; }
  public int SelectionStart { get; set; }
  public int SelectionLength { get; set; }

  internal (int Start, int Length) SelectionFor(int textLength)
  {
    int start = Math.Clamp(SelectionStart, 0, textLength);

    return (start, Math.Clamp(SelectionLength, 0, textLength - start));
  }
}
