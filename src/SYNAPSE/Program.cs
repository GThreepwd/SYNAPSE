using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using SYNAPSE.Extensions;
using SYNAPSE.Forms;

namespace SYNAPSE;

internal static class Program
{
  /// <summary>Initialisiert den Host und startet die Hauptnavigation.</summary>
  [STAThread]
  private static void Main(string[] args)
  {
    try
    {
      Application.EnableVisualStyles();

      Application.SetCompatibleTextRenderingDefault(false);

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
      builder.Logging.AddDebug();

      builder.Services.AddSynapse(builder.Configuration);

      builder.Services.AddSingleton<MainForm>();

      using var host = builder.Build();

      // Auf dem STA-Thread bleiben, bis die WinForms-Nachrichtenschleife läuft.
      host.Start();

      try
      {
        Application.Run(host.Services.GetRequiredService<MainForm>());
      }
      finally
      {
        host.StopAsync().GetAwaiter().GetResult();
      }
    }
    catch(Exception ex)
    {
      System.Diagnostics.Debug.WriteLine(ex);

      MessageBox.Show(ex.GetBaseException().Message, "SYNAPSE", MessageBoxButtons.OK, MessageBoxIcon.Error);

      Environment.ExitCode = 1;
    }
  }
}
