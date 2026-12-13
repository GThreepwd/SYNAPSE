using Microsoft.Extensions.DependencyInjection;

using SYNAPSE.Research.Projects;

namespace SYNAPSE.ConsoleUI;

/// <summary>Hauptnavigation zwischen Forschung, Berechnungen und Diagnose.</summary>
internal static class MainMenu
{
  /// <summary>Zeigt das Hauptmenü bis zum Beenden der Anwendung an.</summary>
  public static async Task RunAsync(IServiceProvider services, CancellationToken cancellationToken)
  {
    var context = services.GetRequiredService<ResearchProjectContext>();

    await ExecuteAsync(() =>
    {
      context.Initialize();

      return Task.CompletedTask;

    }, cancellationToken);

    while (!cancellationToken.IsCancellationRequested)
    {
      WriteHeader("SYNAPSE - Research Laboratory");

      Console.WriteLine($"Active project: {context.Current?.Id ?? "(none)"}");
      Console.WriteLine();
      Console.WriteLine("[1] AI Research Laboratory");
      Console.WriteLine("[2] Computational Laboratory");
      Console.WriteLine("[3] API & System Diagnostics");
      Console.WriteLine("[4] Select research project");
      Console.WriteLine("[0] Exit");

      string? selection = ReadSelection();

      switch (selection)
      {
        case "1": await ResearchMenu.RunAsync(services, cancellationToken); break;
        case "2": await ExperimentMenu.RunAsync(services, cancellationToken); break;
        case "3": await DiagnosticsMenu.RunAsync(services, cancellationToken); break;
        case "4":
          await ExecuteAsync(() =>
          {
            SelectProject(services, context);
            return Task.CompletedTask;
          }, cancellationToken);
          break;
        case null:
        case "0": return;
        default: Console.WriteLine("Invalid selection."); break;
      }
    }
  }

  /// <summary>Zeigt die verfügbaren Projekte und aktiviert die gewählte Projekt-ID.</summary>
  /// <remarks>Bei einem Ladefehler bleibt die bisherige Auswahl erhalten.</remarks>
  private static void SelectProject(IServiceProvider services, ResearchProjectContext context)
  {
    var projects = services.GetRequiredService<ResearchProjectLoader>().LoadAll();

    WriteHeader("Select research project");

    for(int i = 0; i < projects.Count; i++)
    {
      var project = projects[i];

      string marker = project.Id == context.Current?.Id ? " *" : "";

      Console.WriteLine($"[{i + 1}] {project.Id} - {project.Name}{marker}");
    }

    Console.WriteLine("[0] Back");

    if(projects.Count == 0)
      Console.WriteLine("No research projects found.");

    var selection = ReadSelection();

    if(selection is null or "0") 
      return;

    if(!int.TryParse(selection, out int index) || index < 1 || index > projects.Count)
    {
      Console.WriteLine("Invalid selection.");
      return;
    }

    var selected = context.Select(projects[index - 1].Id);

    Console.WriteLine($"Active project: {selected.Id}");
  }

  /// <summary>Gibt eine einheitliche Menüüberschrift aus.</summary>
  internal static void WriteHeader(string title)
  {
    Console.WriteLine();
    Console.WriteLine(new string('=', 60));
    Console.WriteLine("  " + title);
    Console.WriteLine(new string('=', 60));
    Console.WriteLine();
  }

  /// <summary>Liest eine Auswahl; null bedeutet Ende des Eingabestroms.</summary>
  internal static string? ReadSelection()
  {
    Console.Write("Select option: ");

    var value = Console.ReadLine()?.Trim();

    Console.WriteLine();

    return value;
  }

  /// <summary>Führt eine Aktion aus, ohne bei einem Fehler die Navigation zu beenden.</summary>
  internal static async Task ExecuteAsync(Func<Task> action, CancellationToken cancellationToken)
  {
    try
    {
      cancellationToken.ThrowIfCancellationRequested();
      await action();
    }
    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
    {
      throw;
    }
    catch (Exception ex)
    {
      Console.WriteLine($"[FAIL] {ex.Message}");
      Environment.ExitCode = 1;
    }
  }
}
