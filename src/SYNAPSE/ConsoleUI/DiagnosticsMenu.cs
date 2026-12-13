using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using SYNAPSE.Abstractions;
using SYNAPSE.Models;

using System.Net.Http.Headers;
using System.Text.Json;

namespace SYNAPSE.ConsoleUI;

/// <summary>API-Tests, Modellabfragen und Konfigurationsprüfung.</summary>
internal static class DiagnosticsMenu
{
  /// <summary>Zeigt das Diagnosemenü an.</summary>
  public static async Task RunAsync(IServiceProvider services, CancellationToken cancellationToken)
  {
    while(!cancellationToken.IsCancellationRequested)
    {
      MainMenu.WriteHeader("API & System Diagnostics");

      Console.WriteLine("[1] Test OpenAI");
      Console.WriteLine("[2] Test Gemini");
      Console.WriteLine("[3] Test both providers");
      Console.WriteLine("[4] List available OpenAI models");
      Console.WriteLine("[5] List available Gemini models");
      Console.WriteLine("[6] Validate configuration");
      Console.WriteLine("[0] Back");

      switch(MainMenu.ReadSelection())
      {
        case "1": await MainMenu.ExecuteAsync(() => TestProviderAsync(services, AiProviderNames.OpenAI, cancellationToken), cancellationToken); break;
        case "2": await MainMenu.ExecuteAsync(() => TestProviderAsync(services, AiProviderNames.Gemini, cancellationToken), cancellationToken); break;
        case "3":
          foreach(var provider in new[] { AiProviderNames.OpenAI, AiProviderNames.Gemini })
            await MainMenu.ExecuteAsync(() => TestProviderAsync(services, provider, cancellationToken), cancellationToken);
          break;
        case "4": await MainMenu.ExecuteAsync(() => ListModelsAsync(services, "OpenAI", cancellationToken), cancellationToken); break;
        case "5": await MainMenu.ExecuteAsync(() => ListModelsAsync(services, "Gemini", cancellationToken), cancellationToken); break;
        case "6": await MainMenu.ExecuteAsync(() => ValidateConfigurationAsync(services, cancellationToken), cancellationToken); break;
        case null:
        case "0": return;
        default: Console.WriteLine("Invalid selection."); break;
      }
    }
  }

  private static async Task TestProviderAsync(IServiceProvider services, string providerName, CancellationToken cancellationToken)
  {
    var provider = services.GetRequiredKeyedService<IAiProvider>(providerName);

    const string systemPrompt = "You are an API connectivity test. Reply only with OK.";

    var messages = new List<AiMessage> { new(AiRole.User, "Reply with OK.") };

    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    var response = await provider.GenerateAsync(systemPrompt, messages, cancellationToken);

    stopwatch.Stop();

    Console.WriteLine();
    Console.WriteLine($"Provider: {provider.Name}");
    Console.WriteLine($"Model:    {response.Model}");
    Console.WriteLine($"Duration: {stopwatch.Elapsed.TotalSeconds:F2} s");
    Console.WriteLine("----------------------------------------");

    try
    {
      Console.ForegroundColor = providerName == AiProviderNames.OpenAI ? ConsoleColor.Cyan : ConsoleColor.Yellow;
      Console.WriteLine(response.Content);
    }
    finally
    {
      Console.ResetColor();
    }

    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"Input tokens:  {response.InputTokens}");
    Console.WriteLine($"Output tokens: {response.OutputTokens}");
    Console.WriteLine($"Total tokens:  {response.TotalTokens}");
    Console.WriteLine();
  }

  private static async Task<List<string>> GetModelsAsync(IServiceProvider services, string provider, CancellationToken cancellationToken)
  {
    var config = services.GetRequiredService<IConfiguration>();

    bool openAI = provider == "OpenAI";

    string? key = config[$"{provider}:ApiKey"];

    if(string.IsNullOrWhiteSpace(key))
      key = config[openAI ? "OPENAI_API_KEY" : "GEMINI_API_KEY"];

    if(!openAI && string.IsNullOrWhiteSpace(key))
      key = config["GOOGLE_API_KEY"];

    if(string.IsNullOrWhiteSpace(key))
      throw new InvalidOperationException($"{provider}: API key not configured.");

    using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };

    if(openAI)
      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
    else
      client.DefaultRequestHeaders.Add("x-goog-api-key", key);

    var models = new List<string>();

    string? pageToken = null;

    do
    {
      string url = openAI
        ? "https://api.openai.com/v1/models"
        : "https://generativelanguage.googleapis.com/v1beta/models?pageSize=100";

      if(!openAI && !string.IsNullOrEmpty(pageToken))
        url += "&pageToken=" + Uri.EscapeDataString(pageToken);

      using var response = await client.GetAsync(url, cancellationToken);

      response.EnsureSuccessStatusCode();

      using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));

      var root = json.RootElement;

      foreach(var model in root.GetProperty(openAI ? "data" : "models").EnumerateArray())
      {
        if(!openAI && (!model.TryGetProperty("supportedGenerationMethods", out var methods)
          || !methods.EnumerateArray().Any(m => m.GetString() == "generateContent")))
          continue;

        string? name = model.GetProperty(openAI ? "id" : "name").GetString();

        if(!string.IsNullOrWhiteSpace(name))
          models.Add(name.StartsWith("models/", StringComparison.Ordinal) ? name[7..] : name);
      }

      pageToken = !openAI && root.TryGetProperty("nextPageToken", out var next) ? next.GetString() : null;

    } while(!string.IsNullOrEmpty(pageToken));

    return models.Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal).ToList();
  }

  private static async Task ListModelsAsync(IServiceProvider services, string provider, CancellationToken cancellationToken)
  {
    var models = await GetModelsAsync(services, provider, cancellationToken);
    var config = services.GetRequiredService<IConfiguration>();
    var selected = config[$"{provider}:Model"];

    Console.WriteLine($"{provider}: {models.Count} available models");

    foreach(var model in models)
      Console.WriteLine($"  {(model == selected ? "*" : " ")} {model}");

    Console.WriteLine("* Configured model");
  }

  private static async Task ValidateConfigurationAsync(IServiceProvider services, CancellationToken cancellationToken)
  {
    var config = services.GetRequiredService<IConfiguration>();
    bool valid = true;

    foreach(string provider in new[] { "OpenAI", "Gemini" })
    {
      try
      {
        string? model = config[$"{provider}:Model"];

        if(string.IsNullOrWhiteSpace(model))
          throw new InvalidOperationException("Model not configured.");

        if(!int.TryParse(config[$"{provider}:MaxOutputTokens"], out int tokens) || tokens <= 0)
          throw new InvalidOperationException("Invalid MaxOutputTokens.");

        if(!int.TryParse(config[$"{provider}:TimeoutSeconds"], out int timeout) || timeout <= 0)
          throw new InvalidOperationException("Invalid TimeoutSeconds.");

        var models = await GetModelsAsync(services, provider, cancellationToken);

        if(!models.Contains(model, StringComparer.Ordinal))
          throw new InvalidOperationException($"Model '{model}' not listed.");

        Console.WriteLine($"[OK] {provider}: {model}");
      }
      catch(Exception ex) when(ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
      {
        valid = false;
        Console.WriteLine($"[FAIL] {provider}: {ex.Message}");
      }
    }

    foreach(string name in new[] { "MaxRounds", "MaxTotalTokens" })
    {
      if(!long.TryParse(config[$"Dialogue:{name}"], out long value) || value <= 0)
      {
        valid = false;
        Console.WriteLine($"[FAIL] Dialogue:{name}");
      }
    }

    if(!int.TryParse(config["Dialogue:DelayBetweenMessagesSeconds"], out int delay) || delay < 0)
    {
      valid = false;
      Console.WriteLine("[FAIL] Dialogue:DelayBetweenMessagesSeconds");
    }

    var initial = config["Dialogue:InitialProvider"];

    if(initial != "OpenAI" && initial != "Gemini")
    {
      valid = false;
      Console.WriteLine("[FAIL] Dialogue:InitialProvider");
    }

    Console.WriteLine(valid ? "Configuration checks passed. Use [3] for generation tests." : "Configuration checks failed.");

    if(!valid)
      Environment.ExitCode = 1;
  }
}
