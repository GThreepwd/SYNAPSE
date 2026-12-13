using Microsoft.Extensions.Options;

using SYNAPSE.Configuration;

namespace SYNAPSE.Research.Projects;

/// <summary>Verwaltet das aktive Forschungsprojekt für beide Laborbereiche.</summary>
/// <remarks>Als Singleton registrieren. Die Auswahl gilt für die aktuelle Programmlaufzeit.</remarks>
public sealed class ResearchProjectContext
{
  private readonly ResearchProjectLoader loader;
  private readonly ResearchOptions options;
  private ResearchProject? current;

  /// <summary>Initialisiert den Kontext ohne Dateioperationen.</summary>
  public ResearchProjectContext(ResearchProjectLoader loader, IOptions<ResearchOptions> options)
  {
    this.loader = loader;
    this.options = options.Value;
  }

  /// <summary>Aktuell ausgewähltes Projekt oder null, falls keine Auswahl besteht.</summary>
  public ResearchProject? Current => Volatile.Read(ref current);

  /// <summary>Gibt an, ob ein Projekt ausgewählt ist.</summary>
  public bool HasActiveProject => Current != null;

  /// <summary>Lädt das konfigurierte Standardprojekt, sofern eines angegeben wurde.</summary>
  /// <returns>Aktives Projekt oder null, falls kein Standardprojekt konfiguriert ist.</returns>
  public ResearchProject? Initialize()
  {
    if(Current is { } active)
      return active;

    return string.IsNullOrWhiteSpace(options.DefaultProject) ? null : Select(options.DefaultProject);
  }

  /// <summary>Lädt und aktiviert ein Projekt; bei einem Ladefehler bleibt die bisherige Auswahl erhalten.</summary>
  public ResearchProject Select(string projectId)
  {
    var project = loader.Load(projectId);

    Volatile.Write(ref current, project);

    return project;
  }

  /// <summary>Liefert das aktive Projekt oder meldet eine fehlende Auswahl.</summary>
  public ResearchProject RequireActiveProject() => Current
    ?? throw new InvalidOperationException("Bitte zuerst ein Forschungsprojekt auswählen.");

  /// <summary>Hebt die aktuelle Projektauswahl auf.</summary>
  public void Clear() => Volatile.Write(ref current, null);
}
