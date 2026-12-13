using SYNAPSE.Research.Experiments;
using SYNAPSE.Research.Projects;

using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SYNAPSE.Research.Reports;

/// <summary>
/// Erstellt kompakte, reproduzierbare Berichte aus bereits berechneten
/// Carry-Experimenten. Führt weder Berechnungsversuche noch KI-Anfragen aus.
/// </summary>
public static class ResearchReportWriter
{
  private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
  private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

  /// <summary>Verweist auf die erzeugten Berichtsdateien.</summary>
  /// <param name="Directory">Absoluter Pfad des Berichtsordners.</param>
  /// <param name="MarkdownPath">Pfad des lesbaren Forschungsberichts.</param>
  /// <param name="StatisticsPath">Pfad der maschinenlesbaren Statistik.</param>
  public sealed record ReportFiles(string Directory, string MarkdownPath, string StatisticsPath);

  /// <summary>
  /// Speichert einen neuen Bericht im Berichtsverzeichnis des Forschungsprojekts.
  /// Die Statistik wird unverändert aus dem Experiment übernommen.
  /// </summary>
  /// <param name="project">Aktives, geladenes Forschungsprojekt.</param>
  /// <param name="options">Tatsächlich verwendete Versuchsparameter.</param>
  /// <param name="result">Vollständiges aggregiertes Ergebnis.</param>
  /// <param name="measurementFile">Optionaler Pfad zur zugehörigen Excel-Datei.</param>
  /// <param name="cancellationToken">Ermöglicht den Abbruch vor der Veröffentlichung.</param>
  /// <returns>Pfade der erzeugten Dateien.</returns>
  public static ReportFiles Write(ResearchProject project,
    CarryComplexityExperiment.Options options,
    CarryComplexityExperiment.Result result,
    string? measurementFile = null,
    CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(project);
    ArgumentNullException.ThrowIfNull(options);
    ArgumentNullException.ThrowIfNull(result);

    cancellationToken.ThrowIfCancellationRequested();

    var timestamp = DateTimeOffset.UtcNow;

    string runId = $"CarryComplexity_{timestamp:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}";
    string root = project.ReportPath;
    string directory = Path.Combine(root, runId);
    string temporary = directory + ".tmp";
    string? relativeMeasurement = null;

    if(measurementFile != null)
    {
      string full = Path.GetFullPath(measurementFile);

      if(!File.Exists(full))
        throw new FileNotFoundException("Messdatei nicht gefunden.", full);

      relativeMeasurement = Path.GetRelativePath(project.ProjectDirectory, full).Replace('\\', '/');

      if(relativeMeasurement == ".." || relativeMeasurement.StartsWith("../", StringComparison.Ordinal) || Path.IsPathRooted(relativeMeasurement))
        throw new ArgumentException("Die Messdatei liegt ausserhalb des Projekts.", nameof(measurementFile));
    }

    var payload = new
    {
      SchemaVersion = 1,
      Experiment = "CarryComplexity",
      RunId = runId,
      CreatedAtUtc = timestamp,
      Project = new { project.Id, project.Name, project.Version },
      MeasurementFile = relativeMeasurement,
      Options = options,
      Result = result,
      Definitions = new
      {
        RateUnit = "fraction_0_to_1",
        UndefinedCorrelation = "null",
        BigIntegerEncoding = "decimal_string",
        Sampling = "all_unordered_prime_pairs_including_squares"
      }
    };

    // Erst beide Dateien vollständig schreiben, dann den Ordner veröffentlichen.
    Directory.CreateDirectory(root);
    Directory.CreateDirectory(temporary);

    try
    {
      File.WriteAllText(Path.Combine(temporary, "statistics.json"), JsonSerializer.Serialize(payload, JsonOptions), new UTF8Encoding(false));
      File.WriteAllText(Path.Combine(temporary, "summary.md"), BuildMarkdown(project, options, result, runId, timestamp, relativeMeasurement), new UTF8Encoding(false));

      cancellationToken.ThrowIfCancellationRequested();

      Directory.Move(temporary, directory);
    }
    finally
    {
      if(Directory.Exists(temporary))
        Directory.Delete(temporary, recursive: true);
    }

    return new ReportFiles(directory, Path.Combine(directory, "summary.md"), Path.Combine(directory, "statistics.json"));
  }

  /// <summary>Formatiert die Messergebnisse ohne unbelegte wissenschaftliche Schlussfolgerungen.</summary>
  private static string BuildMarkdown(ResearchProject project,
    CarryComplexityExperiment.Options options, CarryComplexityExperiment.Result result,
    string runId, DateTimeOffset timestamp, string? measurementFile)
  {
    var s = new StringBuilder();

    s.AppendLine("# SYNAPSE – Carry-Komplexität");
    s.AppendLine();
    s.AppendLine($"- Projekt: {Cell(project.Id)} – {Cell(project.Name)}");
    s.AppendLine($"- Version des Forschungsauftrags: {Cell(project.Version)}");
    s.AppendLine($"- Berichts-ID: `{runId}`");
    s.AppendLine($"- Erstellt (UTC): {timestamp:O}");
    s.AppendLine($"- Messdatei (relativ zum Projekt): {Cell(measurementFile ?? "Keine (nur Statistik)")}");
    s.AppendLine();
    s.AppendLine("## Versuchsaufbau");
    s.AppendLine();
    s.AppendLine($"- Primzahlintervall: {options.MinPrime} bis {options.MaxPrime}");
    s.AppendLine($"- Basen: {string.Join(", ", options.Bases.Distinct().OrderBy(b => b))}");
    s.AppendLine($"- Balancierte Darstellung: {(options.IncludeBalanced ? "Ja, bei ungeraden Basen" : "Nein")}");
    s.AppendLine($"- Low-Carry-Schwelle: {options.LowCarryThreshold}");
    s.AppendLine("- Stichprobe: alle ungeordneten Primzahlpaare inklusive Quadrate.");
    s.AppendLine();
    s.AppendLine("## Gesamtergebnis");
    s.AppendLine();
    s.AppendLine($"- Primzahlen: {result.PrimeCount}");
    s.AppendLine($"- Primzahlpaare: {result.PairCount}");
    s.AppendLine($"- Messdatensätze: {result.MeasurementCount}");
    s.AppendLine($"- Paare mit mindestens einer Carry-Free-Darstellung: {result.PairsWithCarryFree} ({Rate(result.PairsWithCarryFree, result.PairCount)})");
    s.AppendLine($"- Paare mit mindestens einer Low-Carry-Darstellung: {result.PairsWithLowCarry} ({Rate(result.PairsWithLowCarry, result.PairCount)})");
    s.AppendLine();
    s.AppendLine("## Statistik je Basis");
    s.AppendLine();
    s.AppendLine("| Basis | Modus | Anzahl | Mittel L1 | L1/Position | Max L1 | Top/ Grenze | Carry-Free (n; %) | Low-Carry (n; %) | Pearson r |");
    s.AppendLine("|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|");

    foreach(var b in result.Bases)
      s.AppendLine($"| {b.Radix} | {(b.Balanced ? "Balanciert" : "Standard")} | {b.Count} | {Num(b.MeanCarryL1)} | {Num(b.MeanCarryPerPosition)} | {b.MaxCarryL1.ToString(Invariant)} | {Num(b.MeanTopCarryPerBoundary)} | {b.CarryFreeCount}; {Rate(b.CarryFreeCount, b.Count)} | {b.LowCarryCount}; {Rate(b.LowCarryCount, b.Count)} | {Num(b.DigitScoreCarryCorrelation)} |");

    s.AppendLine();
    s.AppendLine("## Gepaarter Vergleich (H01)");
    s.AppendLine();
    s.AppendLine("Kleiner, gleich und grösser beziehen sich auf die absolute Carry-Summe der balancierten Darstellung gegenüber der normalen Darstellung desselben Produkts.");
    s.AppendLine();
    s.AppendLine("| Basis | Kleiner | Gleich | Grösser | Anteil kleiner |");
    s.AppendLine("|---:|---:|---:|---:|---:|");

    foreach(var c in result.Comparisons)
      s.AppendLine($"| {c.Radix} | {c.Better} | {c.Equal} | {c.Worse} | {Rate(c.Better, c.Count)} |");

    if(result.Comparisons.Count == 0)
      s.AppendLine("\nKeine balancierten Vergleiche vorhanden.");

    s.AppendLine();
    s.AppendLine("## Vorhersage (H04)");
    s.AppendLine();

    var p = result.Prediction;

    s.AppendLine($"- Optimale Treffer: {p.OptimalHits}/{p.Count} ({Rate(p.OptimalHits, p.Count)})");
    s.AppendLine($"- Erwartete optimale Treffer bei Zufallsauswahl: {(p.Count == 0 ? "N/A" : Percent(p.RandomOptimalRate))}");
    s.AppendLine($"- Low-Carry-Treffer: {p.LowCarryHits}/{p.Count} ({Rate(p.LowCarryHits, p.Count)})");
    s.AppendLine($"- Erwartete Low-Carry-Treffer bei Zufallsauswahl: {(p.Count == 0 ? "N/A" : Percent(p.RandomLowCarryRate))}");
    s.AppendLine($"- Low-Carry-Treffer unter Paaren mit vorhandener Low-Carry-Variante: {p.LowCarryHits}/{p.LowCarryPossible} ({Rate(p.LowCarryHits, p.LowCarryPossible)})");
    s.AppendLine($"- Mittlerer Abstand zum Carry-Optimum: {(p.Count == 0 ? "N/A" : Num(p.MeanRegret))}");
    s.AppendLine();
    s.AppendLine("## Methodik und Grenzen");
    s.AppendLine();
    s.AppendLine("- Die Faktoren sind für die Referenzmessung bekannt. DigitScore verwendet nur N und die jeweilige Darstellung.");
    s.AppendLine("- Die Vorhersage maximiert DigitScore; bei Gleichstand gewinnt die kleinere Basis, danach Standard vor balanciert.");
    s.AppendLine("- Ein optimaler Treffer umfasst auch Gleichstände beim minimalen CarryL1. Die Zufallsreferenz wählt gleichverteilt aus allen untersuchten Varianten.");
    s.AppendLine("- Pearson r beschreibt eine lineare Korrelation, nicht Kausalität. N/A bedeutet nicht definiert.");
    s.AppendLine("- Top/ Grenze bezeichnet den mittleren absoluten Carry an den Grenzen des oberen Viertels; ein Vergleich gegen mittlere Stellen fehlt (H03 offen).");
    s.AppendLine("- H01, H02 und H04 werden für diese Stichprobe beschrieben, nicht allgemein bewiesen.");
    s.AppendLine("- Ein Vergleich mit festen Basisstrategien und unabhängigen, grösseren Primfaktoren fehlt.");
    s.AppendLine("- Die Ergebnisse belegen keinen Laufzeitvorteil einer Faktorisierung aus N allein.");
    s.AppendLine("- Die vollständigen aggregierten Zahlen stehen in statistics.json. JSON-Raten sind Anteile zwischen 0 und 1.");

    return s.ToString();
  }

  private static string Cell(string value) => value.Replace("\r", " ").Replace("\n", " ").Replace("|", "\\|");

  private static string Num(double value) => double.IsFinite(value) ? value.ToString("F4", Invariant) : "N/A";

  private static string Percent(double value) => double.IsFinite(value) ? value.ToString("P2", Invariant) : "N/A";

  private static string Rate(long numerator, long denominator) => denominator == 0 ? "N/A" : Percent((double)numerator / denominator);

  /// <summary>Konfiguriert interoperables JSON ohne NaN oder gerundete Ganzzahlen.</summary>
  private static JsonSerializerOptions CreateJsonOptions()
  {
    var options = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    options.Converters.Add(new BigIntegerConverter());
    options.Converters.Add(new FiniteDoubleConverter());

    return options;
  }

  private sealed class BigIntegerConverter : JsonConverter<BigInteger>
  {
    public override BigInteger Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
      BigInteger.Parse(reader.GetString()!, Invariant);

    public override void Write(Utf8JsonWriter writer, BigInteger value, JsonSerializerOptions options) =>
      writer.WriteStringValue(value.ToString(Invariant));
  }

  private sealed class FiniteDoubleConverter : JsonConverter<double>
  {
    public override bool HandleNull => true;

    public override double Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
      reader.TokenType == JsonTokenType.Null ? double.NaN : reader.GetDouble();

    public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options)
    {
      if(double.IsFinite(value))
        writer.WriteNumberValue(value);
      else
        writer.WriteNullValue();
    }
  }
}
