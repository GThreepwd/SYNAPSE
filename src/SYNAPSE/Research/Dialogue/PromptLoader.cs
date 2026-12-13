using SYNAPSE.Research.Projects;

namespace SYNAPSE.Research.Dialogue;

/// <summary>Lädt projektbezogene Forschungsaufträge und zentrale Teilnehmer-Prompts.</summary>
public sealed class PromptLoader
{
  private readonly ResearchProjectContext _context;
  private readonly string _directory;

  /// <summary>Initialisiert den Prompt-Lader mit dem gemeinsamen Projektkontext.</summary>
  /// <param name="context">Kontext des aktuell ausgewählten Forschungsprojekts.</param>
  /// <param name="directory">Optionaler Ordner der zentralen Teilnehmer-Prompts.</param>
  public PromptLoader(ResearchProjectContext context, string? directory = null)
  {
    _context = context;
    _directory = Path.GetFullPath(directory ?? Path.Combine(AppContext.BaseDirectory, "Prompts"));
  }

  /// <summary>Lädt einen Prompt; Forschungsauftrag und Startnachricht stammen aus dem aktiven Projekt.</summary>
  public Task<string> LoadAsync(string fileName, CancellationToken cancellationToken = default)
  {
    return fileName switch
    {
      "Research.md" => LoadResearchAsync(_context.RequireActiveProject(), cancellationToken),
      "InitialMessage.md" => LoadInitialMessageAsync(_context.RequireActiveProject(), cancellationToken),
      _ => LoadParticipantAsync(fileName, cancellationToken)
    };
  }

  /// <summary>Lädt den Forschungsauftrag des angegebenen Projekts.</summary>
  public Task<string> LoadResearchAsync(ResearchProject project, CancellationToken cancellationToken = default)
    => ReadAsync(project.ResearchPromptPath, cancellationToken);

  /// <summary>Lädt die initiale Nachricht des angegebenen Projekts.</summary>
  public Task<string> LoadInitialMessageAsync(ResearchProject project, CancellationToken cancellationToken = default)
    => ReadAsync(project.InitialMessagePath, cancellationToken);

  /// <summary>Lädt einen zentralen Teilnehmer-Prompt aus dem Prompts-Ordner.</summary>
  public Task<string> LoadParticipantAsync(string fileName, CancellationToken cancellationToken = default)
    => ReadAsync(ResearchPathResolver.ResolveWithin(_directory, fileName), cancellationToken);

  /// <summary>Verbindet mehrere Prompts in der angegebenen Reihenfolge.</summary>
  public async Task<string> LoadCombinedAsync(params string[] fileNames)
  {
    var prompts = new List<string>();

    foreach(var fileName in fileNames)
      prompts.Add(await LoadAsync(fileName));

    return Combine(prompts.ToArray());
  }

  /// <summary>Verbindet Prompt-Texte mit einer Markdown-Trennlinie.</summary>
  public static string Combine(params string[] prompts) => string.Join("\n\n---\n\n", prompts);

  /// <summary>Liest eine Prompt-Datei und meldet fehlende Dateien eindeutig.</summary>
  private static async Task<string> ReadAsync(string path, CancellationToken cancellationToken)
  {
    cancellationToken.ThrowIfCancellationRequested();

    if(!File.Exists(path))
      throw new FileNotFoundException($"Prompt file not found: {path}", path);

    return await File.ReadAllTextAsync(path, cancellationToken);
  }
}
