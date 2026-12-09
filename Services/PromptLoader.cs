namespace SYNAPSE.Services;

public sealed class PromptLoader
{
  private readonly string _directory;

  public PromptLoader(string? directory = null)
  {
    _directory = directory ?? Path.Combine(AppContext.BaseDirectory, "Prompts");
  }

  public async Task<string> LoadAsync(string fileName, CancellationToken cancellationToken = default)
  {
    var path = Path.Combine(_directory, fileName);

    if(!File.Exists(path))
      throw new FileNotFoundException($"Prompt file not found: {path}", path);

    return await File.ReadAllTextAsync(path, cancellationToken);
  }

  public async Task<string> LoadCombinedAsync(params string[] fileNames)
  {
    var prompts = new List<string>();

    foreach(var fileName in fileNames)
      prompts.Add(await LoadAsync(fileName));

    return string.Join("\n\n---\n\n", prompts);
  }
}
