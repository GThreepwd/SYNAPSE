using System.Text;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using SYNAPSE.Abstractions;
using SYNAPSE.Configuration;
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

    // PrimeExcelExporter.Export(n: 5000, minBase: 5, maxBase: 7, fileName: "Primzahlen.xlsx");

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
    Console.WriteLine("[4] Start dialogue experiment");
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

      case "4":

        await RunDialogueAsync(services, cancellationToken);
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

  private static async Task RunDialogueAsync(IServiceProvider services, CancellationToken cancellationToken)
  {
    var orchestrator = services.GetRequiredService<DialogueOrchestrator>();

    var sessionWriter = services.GetRequiredService<DialogueSessionWriter>();

    Console.WriteLine();
    Console.WriteLine("Starting SYNAPSE dialogue experiment...");
    Console.WriteLine("Press Ctrl+C to stop.");
    Console.WriteLine();

    orchestrator.MessageReceived += OnDialogueMessageReceived;

    try
    {
      var session = await orchestrator.RunAsync(cancellationToken);

      Console.WriteLine();
      Console.WriteLine("========================================");
      Console.WriteLine("  SYNAPSE - Session Summary");
      Console.WriteLine("========================================");

      Console.WriteLine($"Session:       {session.Id}");
      Console.WriteLine($"Status:        {session.Status}");
      Console.WriteLine($"Stop reason:   {session.StopReason}");
      Console.WriteLine($"Rounds:        {session.CompletedRounds}");
      Console.WriteLine($"Messages:      {session.MessageCount}");
      Console.WriteLine($"Input tokens:  {session.TotalInputTokens:N0}");
      Console.WriteLine($"Output tokens: {session.TotalOutputTokens:N0}");
      Console.WriteLine($"Total tokens:  {session.TotalTokens:N0}");

      Console.WriteLine($"Duration:      {session.Duration:hh\\:mm\\:ss}");

      Console.WriteLine($"Usage complete: {session.HasCompleteTokenUsage}");

      var options = services.GetRequiredService<IOptions<DialogueOptions>>().Value;

      if(options.SaveTranscript)
      {
        Console.WriteLine();
        Console.WriteLine("Session directory:");
        Console.WriteLine(sessionWriter.GetSessionDirectory(session));
      }

      Console.WriteLine("========================================");

      if(session.Status == "Failed")
        Environment.ExitCode = 1;
    }
    finally
    {
      orchestrator.MessageReceived -= OnDialogueMessageReceived;
    }
  }

  private static void OnDialogueMessageReceived(DialogueEntry entry)
  {
    Console.WriteLine();
    Console.WriteLine("============================================================");

    try
    {
      Console.ForegroundColor = entry.Provider == AiProviderNames.OpenAI ? ConsoleColor.Cyan : ConsoleColor.Yellow;

      Console.WriteLine(
        $"MESSAGE {entry.Sequence:D3} | " +
        $"ROUND {entry.Round:D3} | " +
        $"{entry.Provider.ToUpperInvariant()}");

      Console.WriteLine("------------------------------------------------------------");

      Console.WriteLine();
      Console.WriteLine(entry.Content);
      Console.WriteLine();
    }
    finally
    {
      Console.ResetColor();
    }

    Console.WriteLine("------------------------------------------------------------");

    Console.WriteLine($"Model:    {entry.Model}");
    Console.WriteLine($"Duration: {entry.DurationSeconds:F2} s");
    Console.WriteLine(
      $"Tokens:   {entry.InputTokens} + " +
      $"{entry.OutputTokens} = " +
      $"{entry.TotalTokens}");

    Console.WriteLine("============================================================");
    Console.WriteLine();
  }
}
