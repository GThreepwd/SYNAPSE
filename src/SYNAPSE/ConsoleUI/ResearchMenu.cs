using Microsoft.Extensions.DependencyInjection;

using Microsoft.Extensions.Options;

using SYNAPSE.Configuration;
using SYNAPSE.Models;
using SYNAPSE.Research.Dialogue;
using SYNAPSE.Research.Projects;
using SYNAPSE.Research.Reports;

namespace SYNAPSE.ConsoleUI;

/// <summary>Navigation und Ausführung der KI-Forschungsdialoge.</summary>
internal static class ResearchMenu
{
  /// <summary>Zeigt die verfügbaren Forschungsfunktionen an.</summary>
  public static async Task RunAsync(IServiceProvider services, CancellationToken cancellationToken)
  {
    while (!cancellationToken.IsCancellationRequested)
    {
      MainMenu.WriteHeader("AI Research Laboratory");

      Console.WriteLine("[1] Start research dialogue");
      Console.WriteLine("[2] Start research dialogue with experiment results");
      Console.WriteLine("[3] View available research reports");
      Console.WriteLine("[0] Back");

      switch (MainMenu.ReadSelection())
      {
        case "1":
          await MainMenu.ExecuteAsync(() => RunDialogueAsync(services, cancellationToken), cancellationToken);
          break;
        case "2":
          await MainMenu.ExecuteAsync(async () =>
          {
            var project = services.GetRequiredService<ResearchProjectContext>().RequireActiveProject();
            var reports = ShowReports(project);

            if (reports.Count == 0) 
              return;

            Console.Write("Select report numbers (comma separated, 0 = Back): ");

            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input) || input == "0") 
              return;

            var ids = new List<string>();

            foreach (var part in input.Split(','))
            {
              if (!int.TryParse(part.Trim(), out int i) || i < 1 || i > reports.Count)
                throw new ArgumentException("Invalid report selection.");

              ids.Add(reports[i - 1].Id);
            }

            Console.Write("Include statistics.json as well? [y/N]: ");

            bool includeJson = string.Equals(Console.ReadLine()?.Trim(), "y", StringComparison.OrdinalIgnoreCase);

            var evidence = await ResearchEvidenceLoader.LoadAsync(project, ids, includeJson, cancellationToken);

            Console.WriteLine($"Selected reports: {string.Join(", ", ids.Distinct())}");
            Console.WriteLine($"Evidence size: {System.Text.Encoding.UTF8.GetByteCount(evidence.Content):N0} UTF-8 bytes");
            Console.Write("Send these reports to both AI providers? [y/N]: ");

            if (string.Equals(Console.ReadLine()?.Trim(), "y", StringComparison.OrdinalIgnoreCase))
              await RunDialogueAsync(services, cancellationToken, evidence);

          }, cancellationToken);
          break;
        case "3":
          await MainMenu.ExecuteAsync(() =>
          {
            ShowReports(services.GetRequiredService<ResearchProjectContext>().RequireActiveProject());
            return Task.CompletedTask;
          }, cancellationToken);
          break;
        case null:
        case "0": return;
        default: Console.WriteLine("Invalid selection."); break;
      }
    }
  }

  /// <summary>Zeigt die veröffentlichten Berichte des ausgewählten Projekts an.</summary>
  private static System.Collections.Generic.IReadOnlyList<ResearchEvidenceLoader.ReportInfo> ShowReports(ResearchProject project)
  {
    var reports = ResearchEvidenceLoader.ListReports(project);

    Console.WriteLine($"Project: {project.Id}");

    for (int i = 0; i < reports.Count; i++)
      Console.WriteLine($"[{i + 1}] {reports[i].Id}");

    if (reports.Count == 0) 
      Console.WriteLine("No research reports available. Run a computational experiment first.");

    return reports;
  }

  /// <summary>Startet einen Forschungsdialog mit optionalen Messberichten und zeigt dessen Ergebnis an.</summary>
  private static async Task RunDialogueAsync(IServiceProvider services, CancellationToken cancellationToken, ResearchEvidenceLoader.Evidence? evidence = null)
  {
    var orchestrator = services.GetRequiredService<DialogueOrchestrator>();

    var sessionWriter = services.GetRequiredService<DialogueSessionWriter>();

    Console.WriteLine();
    Console.WriteLine("Starting SYNAPSE research dialogue...");
    Console.WriteLine("Press Ctrl+C to stop.");
    Console.WriteLine();

    orchestrator.MessageReceived += OnDialogueMessageReceived;

    try
    {
      var session = evidence == null
        ? await orchestrator.RunAsync(cancellationToken)
        : await orchestrator.RunWithEvidenceAsync(evidence, cancellationToken);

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

  /// <summary>Gibt einen neuen Forschungsbeitrag mit Modell- und Tokeninformationen aus.</summary>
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
