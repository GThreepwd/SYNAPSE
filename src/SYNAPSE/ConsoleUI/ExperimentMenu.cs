using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using SYNAPSE.Research.Experiments;
using SYNAPSE.Research.Exporters;
using SYNAPSE.Research.Projects;
using SYNAPSE.Research.Reports;

namespace SYNAPSE.ConsoleUI;

/// <summary>Navigation für lokale Berechnungen ohne KI-Anfragen.</summary>
internal static class ExperimentMenu
{
  /// <summary>Zeigt die vorhandenen rechnerischen Versuche an.</summary>
  public static async Task RunAsync(IServiceProvider services, CancellationToken cancellationToken)
  {
    var config = services.GetRequiredService<IConfiguration>();
    var context = services.GetRequiredService<ResearchProjectContext>();

    while(!cancellationToken.IsCancellationRequested)
    {
      MainMenu.WriteHeader("Computational Laboratory");

      Console.WriteLine($"Active project: {context.Current?.Id ?? "(none)"}");

      Console.WriteLine("[1] Prime number / numeral system analysis (Excel)");
      Console.WriteLine("[2] Carry complexity experiment (statistics + report)");
      Console.WriteLine("[3] Carry complexity experiment (Excel + report)");
      Console.WriteLine("[0] Back");

      var selection = MainMenu.ReadSelection();

      if(selection is null or "0")
        return;

      await MainMenu.ExecuteAsync(() =>
      {
        switch(selection)
        {
          case "1": ExportPrimes(config, context.RequireActiveProject()); break;
          case "2": RunCarryExperiment(config, context.RequireActiveProject(), cancellationToken); break;
          case "3": ExportCarry(config, context.RequireActiveProject(), cancellationToken); break;
          default: Console.WriteLine("Invalid selection."); break;
        }

        return Task.CompletedTask;

      }, cancellationToken);
    }
  }

  /// <summary>Erzeugt einen eindeutigen Ausgabepfad für einen neuen Export.</summary>
  private static string CreateOutputPath(ResearchProject project, string name)
  {
    string root = Path.Combine(project.ExperimentPath, name);

    Directory.CreateDirectory(root);

    return Path.Combine(root, $"{name}_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.xlsx");
  }

  /// <summary>Startet den vorhandenen Primzahlenexport.</summary>
  private static void ExportPrimes(IConfiguration config, ResearchProject project)
  {
    int n = config.GetValue("Experiments:PrimeAnalysis:MaxNumber", 5000);
    int minBase = config.GetValue("Experiments:PrimeAnalysis:MinBase", 5);
    int maxBase = config.GetValue("Experiments:PrimeAnalysis:MaxBase", 7);
    string path = CreateOutputPath(project, "PrimeAnalysis");

    PrimeExcelExporter.Export(n: n, minBase: minBase, maxBase: maxBase, fileName: path);

    Console.WriteLine($"File: {path}");
  }

  /// <summary>Exportiert Messwerte und Statistik mit den Experimentparametern.</summary>
  private static void ExportCarry(IConfiguration config, ResearchProject project, CancellationToken cancellationToken)
  {
    var options = ReadCarryOptions(config);

    string path = CreateOutputPath(project, "CarryComplexity");

    var result = CarryResearchExporter.Export(options, path,
      onProgress: p => Console.WriteLine($"Pairs: {p.CompletedPairs:N0}/{p.TotalPairs:N0} | Measurements: {p.Measurements:N0}"),
      cancellationToken: cancellationToken);

    Console.WriteLine($"File: {path}");

    WriteReport(project, options, result, path, cancellationToken);
    PrintStatistics(result);
  }

  /// <summary>Liest die gemeinsamen Parameter beider Carry-Menüpunkte.</summary>
  private static CarryComplexityExperiment.Options ReadCarryOptions(IConfiguration config)
  {
    var section = config.GetSection("Experiments:CarryComplexity");

    return new CarryComplexityExperiment.Options
    {
      MinPrime = section.GetValue("MinPrime", 2),
      MaxPrime = section.GetValue("MaxPrime", 100),
      Bases = section.GetSection("Bases").Get<int[]>() ?? new[] { 3, 5, 7, 9, 10 },
      IncludeBalanced = section.GetValue("IncludeBalanced", true),
      LowCarryThreshold = section.GetValue("LowCarryThreshold", 2)
    };
  }

  /// <summary>Führt das Experiment ohne Excel aus.</summary>
  private static void RunCarryExperiment(IConfiguration config, ResearchProject project, CancellationToken cancellationToken)
  {
    var options = ReadCarryOptions(config);

    Console.WriteLine($"Prime interval: {options.MinPrime} - {options.MaxPrime}");
    Console.WriteLine("Bases: " + string.Join(", ", options.Bases));

    var result = CarryComplexityExperiment.Run(options,
      onProgress: p => Console.WriteLine($"Pairs: {p.CompletedPairs:N0}/{p.TotalPairs:N0} | Measurements: {p.Measurements:N0}"),
      cancellationToken: cancellationToken);

    WriteReport(project, options, result, null, cancellationToken);
    PrintStatistics(result);
  }

  /// <summary>Schreibt die Statistik des abgeschlossenen Versuchs als Markdown und JSON.</summary>
  private static void WriteReport(ResearchProject project, CarryComplexityExperiment.Options options,
    CarryComplexityExperiment.Result result, string? measurementFile, CancellationToken cancellationToken)
  {
    var report = ResearchReportWriter.Write(project, options, result, measurementFile, cancellationToken);

    Console.WriteLine($"Report: {report.MarkdownPath}");
    Console.WriteLine($"Statistics: {report.StatisticsPath}");
  }

  /// <summary>Gibt die aggregierten Messergebnisse und den Zufallsvergleich aus.</summary>
  private static void PrintStatistics(CarryComplexityExperiment.Result result)
  {
    Console.WriteLine($"Pairs: {result.PairCount:N0} | Measurements: {result.MeasurementCount:N0}");

    foreach(var s in result.Bases)
      Console.WriteLine($"Base {s.Radix,2} | {(s.Balanced ? "Balanced" : "Standard"),-8} | Mean: {s.MeanCarryL1:F2} | Free: {s.CarryFreeRate:P2} | Low: {s.LowCarryRate:P2}");

    foreach(var c in result.Comparisons)
      Console.WriteLine($"Base {c.Radix}: Better {c.Better:N0}, Equal {c.Equal:N0}, Worse {c.Worse:N0}");

    Console.WriteLine($"Prediction: {result.Prediction.OptimalRate:P2} | Random: {result.Prediction.RandomOptimalRate:P2}");
    Console.WriteLine($"Mean regret: {result.Prediction.MeanRegret:F4}");
  }
}
