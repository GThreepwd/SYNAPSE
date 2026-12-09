using System.Text;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using SYNAPSE.Abstractions;
using SYNAPSE.Extensions;
using SYNAPSE.Models;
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

    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false)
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

    var logger = host.Services.GetRequiredService<ILogger<Program>>();

    try
    {
      await host.StartAsync();

      var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();

      await RunAsync(host.Services, lifetime.ApplicationStopping);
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

  private static async Task RunAsync(IServiceProvider services, CancellationToken cancellationToken)
  {
    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine("  SYNAPSE - Inter-AI Research Laboratory");
    Console.WriteLine("========================================");
    Console.WriteLine();

    Console.WriteLine("[1] Test OpenAI");
    Console.WriteLine("[2] Test Gemini");
    Console.WriteLine("[3] Test both providers");
    Console.WriteLine("[0] Exit");
    Console.WriteLine();

    Console.Write("Select option: ");

    var selection = Console.ReadLine();

    Console.WriteLine();

    switch(selection)
    {
      case "1":

        await TestProviderAsync(services, AiProviderNames.OpenAI, "OpenAI.md", cancellationToken);
        break;

      case "2":

        await TestProviderAsync(services, AiProviderNames.Gemini, "Gemini.md", cancellationToken);
        break;

      case "3":

        await TestProviderAsync(services, AiProviderNames.OpenAI, "OpenAI.md", cancellationToken);
        await TestProviderAsync(services, AiProviderNames.Gemini, "Gemini.md", cancellationToken);
        break;

      case "0":
        return;

      default:
        Console.WriteLine("Invalid selection.");
        return;
    }
  }

  private static async Task TestProviderAsync(IServiceProvider services, string providerName, string promptFile, CancellationToken cancellationToken)
  {
    var provider = services.GetRequiredKeyedService<IAiProvider>(providerName);

    var promptLoader = services.GetRequiredService<PromptLoader>();

    var systemPrompt = await promptLoader.LoadCombinedAsync("Research.md", promptFile);

    var initialMessage = await promptLoader.LoadAsync("InitialMessage.md", cancellationToken);

    var messages = new List<AiMessage> { new(AiRole.User, initialMessage) };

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
}
