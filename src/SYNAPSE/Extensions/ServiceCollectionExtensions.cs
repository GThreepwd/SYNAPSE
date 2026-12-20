using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using SYNAPSE.Abstractions;
using SYNAPSE.Configuration;
using SYNAPSE.Models;
using SYNAPSE.Providers;
using SYNAPSE.Research.Dialogue;
using SYNAPSE.Research.Projects;
using SYNAPSE.Services.Persistence;
using SYNAPSE.Services.Projects;
using SYNAPSE.Services.Workspaces;

namespace SYNAPSE.Extensions;

/// <summary>Registriert die Dienste und Konfigurationen der SYNAPSE-Anwendung.</summary>
public static class ServiceCollectionExtensions
{
  /// <summary>Registriert Projektverwaltung, Prompt-Lader, KI-Provider und Dialogdienste.</summary>
  public static IServiceCollection AddSynapse(this IServiceCollection services, IConfiguration configuration)
  {
    // Zentrale Forschungsprojektverwaltung
    services.Configure<ResearchOptions>(configuration.GetSection(ResearchOptions.SectionName));

    services.AddSingleton<ResearchPathResolver>();
    services.AddSingleton<ResearchProjectLoader>();
    services.AddSingleton<ResearchProjectContext>();

    services.AddSingleton(sp => new PromptLoader(sp.GetRequiredService<ResearchProjectContext>()));

    services.AddOpenAiProvider(configuration);
    services.AddGeminiProvider(configuration);

    services.AddDialogue(configuration);

    services.AddSingleton<JsonFileService>();
    services.AddSingleton<ProjectService>();
    services.AddSingleton<WorkspaceService>();
    services.AddSingleton<WorkspaceManager>();

    return services;
  }

  /// <summary>Registriert den OpenAI-Provider mit HTTP-Client und validierten Optionen.</summary>
  public static IServiceCollection AddOpenAiProvider(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<OpenAiOptions>().Bind(configuration.GetSection(OpenAiOptions.SectionName))
      .Validate(options => !string.IsNullOrWhiteSpace(options.ApiKey), "OpenAI API key is missing.")
      .Validate(options => !string.IsNullOrWhiteSpace(options.Model), "OpenAI model is missing.")
      .Validate(options => options.MaxOutputTokens > 0, "OpenAI MaxOutputTokens must be greater than zero.")
      .Validate(options => options.TimeoutSeconds > 0, "OpenAI TimeoutSeconds must be greater than zero.");

    services.AddHttpClient<OpenAiProvider>((serviceProvider, client) =>
      {
        var options = serviceProvider.GetRequiredService<IOptions<OpenAiOptions>>().Value;

        client.BaseAddress = new Uri("https://api.openai.com/v1/");

        client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
      });

    services.AddKeyedTransient<IAiProvider>(AiProviderNames.OpenAI, (serviceProvider, key) => serviceProvider.GetRequiredService<OpenAiProvider>());

    return services;
  }

  /// <summary>Registriert den Gemini-Provider mit HTTP-Client und validierten Optionen.</summary>
  public static IServiceCollection AddGeminiProvider(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<GeminiOptions>().Bind(configuration.GetSection(GeminiOptions.SectionName))
      .Validate(options => !string.IsNullOrWhiteSpace(options.ApiKey), "Gemini API key is missing.")
      .Validate(options => !string.IsNullOrWhiteSpace(options.Model), "Gemini model is missing.")
      .Validate(options => options.MaxOutputTokens > 0, "Gemini MaxOutputTokens must be greater than zero.")
      .Validate(options => options.TimeoutSeconds > 0, "Gemini TimeoutSeconds must be greater than zero.");

    services.AddHttpClient<GeminiProvider>((serviceProvider, client) =>
      {
        var options = serviceProvider.GetRequiredService<IOptions<GeminiOptions>>().Value;

        client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/v1beta/");

        client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
      });

    services.AddKeyedTransient<IAiProvider>(AiProviderNames.Gemini, (serviceProvider, key) => serviceProvider.GetRequiredService<GeminiProvider>());

    return services;
  }

  /// <summary>Registriert die Dialogsteuerung und projektbezogene Sitzungsablage.</summary>
  public static IServiceCollection AddDialogue(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<DialogueOptions>().Bind(configuration.GetSection(DialogueOptions.SectionName))
      .Validate(options => options.MaxRounds > 0 && options.MaxRounds <= 100000, "MaxRounds must be between 1 and 100000.")
      .Validate(options => options.MaxTotalTokens > 0, "MaxTotalTokens must be greater than zero.")
      .Validate(options => options.DelayBetweenMessagesSeconds >= 0, "DelayBetweenMessagesSeconds cannot be negative.")
      .Validate(options => options.InitialProvider is AiProviderNames.OpenAI or AiProviderNames.Gemini, "Invalid initial provider.");

    services.AddSingleton<DialogueSessionWriter>();

    services.AddTransient<DialogueOrchestrator>();

    return services;
  }
}
