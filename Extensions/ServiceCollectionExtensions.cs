using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using SYNAPSE.Abstractions;
using SYNAPSE.Configuration;
using SYNAPSE.Providers;
using SYNAPSE.Services;

namespace SYNAPSE.Extensions;

public static class ServiceCollectionExtensions
{
  public static IServiceCollection AddSynapse(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    services.AddSingleton(_ => new PromptLoader());

    services.AddOpenAiProvider(configuration);

    return services;
  }

  public static IServiceCollection AddOpenAiProvider(
    this IServiceCollection services,
    IConfiguration configuration)
  {
    services.AddOptions<OpenAiOptions>()
      .Bind(configuration.GetSection(
        OpenAiOptions.SectionName))
      .Validate(
        options => !string.IsNullOrWhiteSpace(options.ApiKey),
        "OpenAI API key is missing.")
      .Validate(
        options => !string.IsNullOrWhiteSpace(options.Model),
        "OpenAI model is missing.")
      .Validate(
        options => options.MaxOutputTokens > 0,
        "MaxOutputTokens must be greater than zero.")
      .Validate(
        options => options.TimeoutSeconds > 0,
        "TimeoutSeconds must be greater than zero.")
      .ValidateOnStart();

    services.AddHttpClient<IAiProvider, OpenAiProvider>(
      (serviceProvider, client) =>
      {
        var options = serviceProvider
          .GetRequiredService<IOptions<OpenAiOptions>>()
          .Value;

        client.BaseAddress =
          new Uri("https://api.openai.com/v1/");

        client.Timeout =
          TimeSpan.FromSeconds(options.TimeoutSeconds);
      });

    return services;
  }
}
