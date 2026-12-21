using SYNAPSE.Forms.PropertyViews;

using System.ComponentModel;
using System.Diagnostics;

namespace SYNAPSE.Controls;

public partial class ExplorerControl
{
  private static readonly string[] IconKeys =
  [
    "Workspace", "Project", "ProjectActive", "FolderClosed", "FolderOpen",
    "Research", "InitialMessage", "Instructions", "Team", "Participant",
    "ParticipantStart", "ParticipantDisabled", "Documents", "Dialogues", "Results",
    "Attachments", "Exports", "File", "TextFile", "Code",
    "Settings", "Provider", "Model", "Warning", "FileMissing"
  ];

  private readonly List<Bitmap> _iconSources = new();
  private ImageList? _icons;

  private void InitializeIcons()
  {
    if(LicenseManager.UsageMode == LicenseUsageMode.Designtime)
      return;

    tree.AfterExpand += OnTree_AfterExpand;
    tree.AfterCollapse += OnTree_AfterCollapse;
    tree.DpiChangedAfterParent += OnTree_DpiChangedAfterParent;
    tree.HandleCreated += OnTree_HandleCreated;
    Disposed += OnIcons_Disposed;

    if(tree.IsHandleCreated)
      LoadIcons();
  }

  private void OnTree_HandleCreated(object? sender, EventArgs e)
  {
    LoadIcons();
  }

  private void OnTree_DpiChangedAfterParent(object? sender, EventArgs e)
  {
    LoadIcons();
  }

  private void LoadIcons()
  {
    if(DesignMode || tree.IsDisposed)
      return;

    int pixels = Math.Clamp((int)Math.Round(tree.DeviceDpi / 6.0), 16, 128);

    if(_icons?.ImageSize.Width == pixels)
      return;

    int source = pixels switch
    {
      <= 16 => 16, <= 20 => 20, <= 24 => 24, <= 32 => 32,
      <= 40 => 40, <= 48 => 48, <= 64 => 64, _ => 128
    };

    var assembly = typeof(ExplorerControl).Assembly;
    var images = new ImageList { ColorDepth = ColorDepth.Depth32Bit, ImageSize = new Size(pixels, pixels) };
    var originals = new List<Bitmap>();

    try
    {
      foreach(var key in IconKeys)
      {
        string name = $"SYNAPSE.Explorer.{source}.{key}.png";

        using var stream = assembly.GetManifestResourceStream(name);

        if(stream == null)
        {
          Trace.TraceWarning($"Explorer-Ressource fehlt: {name}");
          return;
        }

        using var image = new Bitmap(stream);

        var bitmap = new Bitmap(image, pixels, pixels);

        originals.Add(bitmap);

        images.Images.Add(key, bitmap);
      }

      tree.ImageList = images;

      ReleaseIcons();

      _icons = images;

      _iconSources.AddRange(originals);
    }
    finally
    {
      if(_icons != images)
      {
        images.Dispose();

        foreach(var bitmap in originals)
          bitmap.Dispose();
      }
    }
  }

  private void OnIcons_Disposed(object? sender, EventArgs e)
  {
    ReleaseIcons();
  }

  private void ReleaseIcons()
  {
    _icons?.Dispose();
    _icons = null;

    foreach(var bitmap in _iconSources)
      bitmap.Dispose();

    _iconSources.Clear();
  }

  private static void SetIcon(TreeNode node, string key)
  {
    node.ImageKey = key;
    node.SelectedImageKey = key;
  }

  private void OnTree_AfterExpand(object? sender, TreeViewEventArgs e)
  {
    if(e.Node?.Tag is DirectoryInfo && e.Node.Parent?.Tag is DirectoryInfo)
      SetIcon(e.Node, "FolderOpen");
  }

  private void OnTree_AfterCollapse(object? sender, TreeViewEventArgs e)
  {
    if(e.Node?.Tag is DirectoryInfo && e.Node.Parent?.Tag is DirectoryInfo)
      SetIcon(e.Node, "FolderClosed");
  }

  private static string FileIcon(FileSystemInfo item)
  {
    if(item is DirectoryInfo)
      return "FolderClosed";

    return item.Extension.ToLowerInvariant() switch
    {
      ".md" or ".txt" or ".log" or ".rtf" => "TextFile",
      ".json" or ".xml" or ".cs" or ".js" or ".py" or ".html" or ".yaml" or ".yml" => "Code",
      ".synproj" => "Project",
      ".synws" => "Workspace",
      _ => "File"
    };
  }

  private static string ParticipantIcon(ParticipantSelection selection, string path)
  {
    if(!File.Exists(path))
      return "FileMissing";

    var member = selection.Participant;

    if(!member.Enabled)
      return "ParticipantDisabled";

    var project = selection.Entry.Project!;

    var first = project.Dialogue.InitialParticipantId ?? project.Participants.FirstOrDefault(x => x.Enabled)?.Id;

    return first == member.Id ? "ParticipantStart" : "Participant";
  }
}
