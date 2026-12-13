using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using SYNAPSE.ConsoleUI;
using SYNAPSE.Extensions;

using System.Text;

namespace SYNAPSE;

internal class Program
{
  /// <summary>Initialisiert den Host und startet die Hauptnavigation.</summary>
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

      await MainMenu.RunAsync(host.Services, lifetime.ApplicationStopping);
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
}
