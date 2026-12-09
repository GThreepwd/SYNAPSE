using System.Text;

using SYNAPSE.Abstractions;
using SYNAPSE.Extensions;
using SYNAPSE.Models;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using SYNAPSE.Services;

namespace SYNAPSE;

internal class Program
{
  static async Task Main(string[] args)
  {
    Console.OutputEncoding = Encoding.UTF8;
    Console.Title = "SYNAPSE";

    var builder = Host.CreateApplicationBuilder(
      new HostApplicationBuilderSettings
      {
        Args = args,
        ContentRootPath = AppContext.BaseDirectory
      });

    builder.Configuration
      .AddUserSecrets<Program>(optional: true)
      .AddEnvironmentVariables()
      .AddCommandLine(args);

    builder.Logging.ClearProviders();

    builder.Logging.AddSimpleConsole(options =>
    {
      options.SingleLine = true;
      options.TimestampFormat = "HH:mm:ss ";
    });

    builder.Services.AddSynapse(builder.Configuration);

    using var host = builder.Build();

    var logger = host.Services
      .GetRequiredService<ILogger<Program>>();

    try
    {
      await host.StartAsync();

      var lifetime = host.Services
        .GetRequiredService<IHostApplicationLifetime>();

      await RunAsync(
        host.Services,
        lifetime.ApplicationStopping);
    }
    catch(OperationCanceledException)
    {
      logger.LogInformation("Operation cancelled.");
    }
    catch(Exception ex)
    {
      logger.LogError(ex, "SYNAPSE terminated with an error.");
      Environment.ExitCode = 1;
    }
    finally
    {
      await host.StopAsync();
    }
  }

  private static async Task RunAsync(    IServiceProvider services,    CancellationToken cancellationToken)
  {
    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine("  SYNAPSE - Inter-AI Research Laboratory");
    Console.WriteLine("========================================");
    Console.WriteLine();

    var provider = services
      .GetRequiredService<IAiProvider>();

    var promptLoader = services
      .GetRequiredService<PromptLoader>();

    var systemPrompt =
      await promptLoader.LoadCombinedAsync(
        "Research.md",
        "OpenAI.md");

    var initialMessage =
      await promptLoader.LoadAsync(
        "InitialMessage.md",
        cancellationToken);

    var messages = new List<AiMessage>
    {
      new(AiRole.User, initialMessage)
    };

    var response = await provider.GenerateAsync(
      systemPrompt,
      messages,
      cancellationToken);

    Console.WriteLine();
    Console.WriteLine($"Provider: {provider.Name}");
    Console.WriteLine($"Model:    {response.Model}");
    Console.WriteLine("----------------------------------------");

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(response.Content);
    Console.ResetColor();

    Console.WriteLine("----------------------------------------");
    Console.WriteLine($"Input tokens:  {response.InputTokens}");
    Console.WriteLine($"Output tokens: {response.OutputTokens}");
    Console.WriteLine($"Total tokens:  {response.TotalTokens}");
    Console.WriteLine();
  }
}
