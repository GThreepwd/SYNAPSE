using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using SYNAPSE.Abstractions;
using SYNAPSE.Configuration;
using SYNAPSE.Models;
using SYNAPSE.Providers;
using SYNAPSE.Services;

namespace SYNAPSE.Extensions;

public static class ServiceCollectionExtensions
{
  public static IServiceCollection AddSynapse(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddSingleton(_ => new PromptLoader());

    services.AddOpenAiProvider(configuration);
    services.AddGeminiProvider(configuration);

    services.AddDialogue(configuration);

    return services;
  }

  public static IServiceCollection AddOpenAiProvider(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<OpenAiOptions>().Bind(configuration.GetSection(OpenAiOptions.SectionName))
      .Validate(options => !string.IsNullOrWhiteSpace(options.ApiKey), "OpenAI API key is missing.")
      .Validate(options => !string.IsNullOrWhiteSpace(options.Model), "OpenAI model is missing.")
      .Validate(options => options.MaxOutputTokens > 0, "OpenAI MaxOutputTokens must be greater than zero.")
      .Validate(options => options.TimeoutSeconds > 0, "OpenAI TimeoutSeconds must be greater than zero.")
      .ValidateOnStart();

    services.AddHttpClient<OpenAiProvider>((serviceProvider, client) =>
      {
        var options = serviceProvider.GetRequiredService<IOptions<OpenAiOptions>>().Value;

        client.BaseAddress = new Uri("https://api.openai.com/v1/");

        client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
      });

    services.AddKeyedTransient<IAiProvider>(AiProviderNames.OpenAI, (serviceProvider, key) => serviceProvider.GetRequiredService<OpenAiProvider>());

    return services;
  }

  public static IServiceCollection AddGeminiProvider(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<GeminiOptions>().Bind(configuration.GetSection(GeminiOptions.SectionName))
      .Validate(options => !string.IsNullOrWhiteSpace(options.ApiKey), "Gemini API key is missing.")
      .Validate(options => !string.IsNullOrWhiteSpace(options.Model), "Gemini model is missing.")
      .Validate(options => options.MaxOutputTokens > 0, "Gemini MaxOutputTokens must be greater than zero.")
      .Validate(options => options.TimeoutSeconds > 0, "Gemini TimeoutSeconds must be greater than zero.")
      .ValidateOnStart();

    services.AddHttpClient<GeminiProvider>((serviceProvider, client) =>
      {
        var options = serviceProvider.GetRequiredService<IOptions<GeminiOptions>>().Value;

        client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/v1beta/");

        client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
      });

    services.AddKeyedTransient<IAiProvider>(AiProviderNames.Gemini, (serviceProvider, key) => serviceProvider.GetRequiredService<GeminiProvider>());

    return services;
  }

  public static IServiceCollection AddDialogue(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<DialogueOptions>().Bind(configuration.GetSection(DialogueOptions.SectionName))
      .Validate(options => options.MaxRounds > 0 && options.MaxRounds <= 100000, "MaxRounds must be between 1 and 100000.")
      .Validate(options => options.MaxTotalTokens > 0, "MaxTotalTokens must be greater than zero.")
      .Validate(options => options.DelayBetweenMessagesSeconds >= 0, "DelayBetweenMessagesSeconds cannot be negative.")
      .Validate(options => options.InitialProvider is AiProviderNames.OpenAI or AiProviderNames.Gemini, "Invalid initial provider.")
      .Validate(options => !string.IsNullOrWhiteSpace(options.OutputDirectory), "OutputDirectory is missing.")
      .ValidateOnStart();

    services.AddSingleton<DialogueSessionWriter>();

    services.AddTransient<DialogueOrchestrator>();

    return services;
  }
}
