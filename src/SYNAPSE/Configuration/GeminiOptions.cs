namespace SYNAPSE.Configuration;

/// <summary>Konfiguration des Gemini-Providers.</summary>
public sealed class GeminiOptions
{
  /// <summary>Name des Konfigurationsabschnitts.</summary>
  public const string SectionName = "Gemini";

  /// <summary>API-Schlüssel. Nur lokal oder über Umgebungsvariablen konfigurieren.</summary>
  public string ApiKey { get; set; } = string.Empty;

  /// <summary>Modell-ID der Gemini API.</summary>
  public string Model { get; set; } = "gemini-3.8-flash";

  /// <summary>Maximales Ausgabebudget pro Antwort über alle Segmente; bei Thinking-Modellen inklusive interner Denktokens.</summary>
  public int MaxOutputTokens { get; set; } = 4096;

  /// <summary>Bei CONTINUATION automatisch weitere Segmente abrufen.</summary>
  public bool AutoContinuation { get; set; } = false;

  /// <summary>Maximale Anzahl zusätzlicher Anfragen pro Antwort. Null deaktiviert die Fortsetzung.</summary>
  public int MaxContinuations { get; set; } = 5;

  /// <summary>HTTP-Zeitlimit in Sekunden.</summary>
  public int TimeoutSeconds { get; set; } = 180;

  /// <summary>Optionale Denktiefe: MINIMAL, LOW, MEDIUM oder HIGH, abhängig vom Modell.</summary>
  /// <remarks>Null oder leer verwendet die serverseitige Standardeinstellung.</remarks>
  public string? ThinkingLevel { get; set; }
}
