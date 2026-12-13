namespace SYNAPSE.Models;

/// <summary>Antwort eines KI-Providers inklusive Tokenstatistik und Abschlussstatus.</summary>
/// <param name="Content">Sichtbarer Antworttext; bei einem Abbruch möglicherweise leer.</param>
/// <param name="Model">Vom Provider gemeldete Modell-ID.</param>
/// <param name="InputTokens">Eingabetokens, sofern bekannt.</param>
/// <param name="OutputTokens">Ausgabetokens inklusive Thinking, sofern bekannt.</param>
public sealed record AiResponse(
    string Content,
    string Model,
    int? InputTokens = null,
    int? OutputTokens = null)
{
  /// <summary>Abschlussgrund. Null steht für Provider ohne explizite Statusangabe.</summary>
  public string? FinishReason { get; init; }

  /// <summary>Anzahl sichtbarer Kandidatentokens laut API.</summary>
  public int? VisibleOutputTokens { get; init; }

  /// <summary>Anzahl interner Denktokens laut API; null bedeutet unbekannt.</summary>
  public int? ThinkingTokens { get; init; }

  /// <summary>Von der API explizit gemeldete Gesamtanzahl der Tokens.</summary>
  public int? ReportedTotalTokens { get; init; }

  /// <summary>Gesamter Tokenverbrauch, bevorzugt direkt aus der API.</summary>
  public int? TotalTokens => ReportedTotalTokens ?? (InputTokens + OutputTokens);

  /// <summary>Gibt an, ob eine verwendbare, regulär abgeschlossene Textantwort vorliegt.</summary>
  public bool IsComplete => !string.IsNullOrWhiteSpace(Content) && (FinishReason is null or "STOP");
}
