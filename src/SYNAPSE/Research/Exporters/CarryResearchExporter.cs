using ClosedXML.Excel;

using SYNAPSE.Mathematics.NumeralSystems;
using SYNAPSE.Research.Experiments;

using System.Globalization;
using System.Numerics;

namespace SYNAPSE.Research.Exporters;

/// <summary>
/// Exportiert Messwerte und aggregierte Ergebnisse eines Carry-Experiments nach Excel.
/// Die mathematische Berechnung erfolgt ausschliesslich in der Experimentklasse.
/// </summary>
public static class CarryResearchExporter
{
  private const int MaxDataRows = 1_048_575;

  /// <summary>Startet einen Export mit den bisherigen Standardparametern.</summary>
  /// <param name="maxPrime">Obere Grenze der Primfaktoren.</param>
  /// <param name="fileName">Pfad zur Excel-Datei.</param>
  public static void Export(int maxPrime, string fileName)
      => Export(new CarryComplexityExperiment.Options { MaxPrime = maxPrime }, fileName);

  /// <summary>Führt genau einen Versuch durch und exportiert dessen Ergebnisse.</summary>
  /// <param name="options">Parameter des Experiments.</param>
  /// <param name="fileName">Pfad zur Excel-Datei.</param>
  /// <param name="onProgress">Optionaler Empfänger der Fortschrittsmeldungen.</param>
  /// <param name="cancellationToken">Abbruchsignal für die Berechnung.</param>
  /// <returns>Aggregierte Ergebnisse für die weitere Verarbeitung.</returns>
  public static CarryComplexityExperiment.Result Export(
      CarryComplexityExperiment.Options options, string fileName,
      Action<CarryComplexityExperiment.Progress>? onProgress = null,
      CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(options);
    ArgumentNullException.ThrowIfNull(options.Bases);
    ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

    var bases = options.Bases.Distinct().OrderBy(x => x).ToArray();

    options = options with { Bases = bases };

    int modes = bases.Length + (options.IncludeBalanced ? bases.Count(b => b % 2 != 0) : 0);

    cancellationToken.ThrowIfCancellationRequested();

    using var workbook = new XLWorkbook();

    var config = workbook.Worksheets.Add("Configuration");
    var measurements = workbook.Worksheets.Add("Measurements");
    var statistics = workbook.Worksheets.Add("Statistics");
    var comparison = workbook.Worksheets.Add("Comparison");
    var prediction = workbook.Worksheets.Add("Prediction");

    Header(measurements, "N", "P", "Q", "Base", "Balanced", "DigitCountP", "DigitCountQ", "DigitCountN", "DigitSumP", "DigitSumQ", "DigitSumN", "CarryL1", "CarryMax", "CarryCount", "CarryZeroCount", "TopQuarterCarryL1", "CarryFree", "DigitScore", "AbsoluteDigitSumP", "AbsoluteDigitSumQ", "AbsoluteDigitSumN", "CarrySum", "CarryPositionCount", "TopQuarterPositions");

    int row = 2;
    var started = DateTimeOffset.UtcNow;

    var result = CarryComplexityExperiment.Run(options,
        onMeasurement: r =>
        {
          cancellationToken.ThrowIfCancellationRequested();

          WriteMeasurement(measurements, row++, r);
        },
        onProgress: p =>
        {
          if(p.TotalPairs > MaxDataRows / Math.Max(1, modes))
            throw new InvalidOperationException("Excel-Zeilenlimit überschritten. Bitte das Primzahlintervall verkleinern.");

          onProgress?.Invoke(p);

        }, cancellationToken: cancellationToken);

    Header(config, "Parameter", "Value");

    var entries = new (string, object)[] {
            ("StartedUtc", started.ToString("O", CultureInfo.InvariantCulture)),
            ("FinishedCalculationUtc", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture)),
            ("MinPrime", options.MinPrime), ("MaxPrime", options.MaxPrime),
            ("Bases", string.Join(", ", bases)), ("IncludeBalanced", options.IncludeBalanced),
            ("LowCarryThreshold", options.LowCarryThreshold), ("PrimeCount", result.PrimeCount),
            ("PairCount", result.PairCount), ("MeasurementCount", result.MeasurementCount),
            ("PairsWithCarryFree", result.PairsWithCarryFree), ("PairsWithLowCarry", result.PairsWithLowCarry),
            ("PairSelection", "Unordered pairs including squares"),
            ("PredictionRule", "Maximum DigitScore; ties: smaller base, standard first"),
            ("IntegerEncoding", "Integers exceeding 15 decimal digits stored as text"),
            ("UndefinedStatistic", "N/A") };

    int i = 2;
    foreach(var (key, value) in entries)
      Write(config, i++, key, value);

    Header(statistics, "Base", "Balanced", "Count", "MeanCarryL1", "MeanCarryPerPosition", "MaxCarryL1", "MeanTopCarryPerBoundary", "CarryFreeCount", "CarryFreeRate", "LowCarryCount", "LowCarryRate", "DigitScoreCarryCorrelation");

    i = 2;
    foreach(var s in result.Bases)
      Write(statistics, i++, s.Radix, s.Balanced, s.Count, s.MeanCarryL1, s.MeanCarryPerPosition, s.MaxCarryL1, s.MeanTopCarryPerBoundary, s.CarryFreeCount, Rate(s.CarryFreeRate, s.Count), s.LowCarryCount, Rate(s.LowCarryRate, s.Count), s.DigitScoreCarryCorrelation);

    Header(comparison, "Base", "Count", "Better", "Equal", "Worse", "ImprovementRate");

    i = 2;
    foreach(var c in result.Comparisons)
      Write(comparison, i++, c.Radix, c.Count, c.Better, c.Equal, c.Worse, Rate(c.ImprovementRate, c.Count));

    Header(prediction, "Metric", "Value", "Description");

    var t = result.Prediction;

    Write(prediction, 2, "Count", t.Count, "Number of evaluated products");
    Write(prediction, 3, "OptimalHits", t.OptimalHits, "Predicted mode reaches minimum CarryL1");
    Write(prediction, 4, "OptimalRate", Rate(t.OptimalRate, t.Count), "Fraction of all products");
    Write(prediction, 5, "RandomOptimalRate", Rate(t.RandomOptimalRate, t.Count), "Expected rate under uniform random mode selection");
    Write(prediction, 6, "LowCarryHits", t.LowCarryHits, "Predicted mode within carry budget");
    Write(prediction, 7, "LowCarryPossible", t.LowCarryPossible, "At least one mode within carry budget");
    Write(prediction, 8, "LowCarryRate", Ratio(t.LowCarryHits, t.Count), "Fraction of all products");
    Write(prediction, 9, "RandomLowCarryRate", Rate(t.RandomLowCarryRate, t.Count), "Expected rate under uniform random mode selection");
    Write(prediction, 10, "ConditionalLowCarryRate", Ratio(t.LowCarryHits, t.LowCarryPossible), "Success among products with a low-carry mode");
    Write(prediction, 11, "MeanRegret", Rate(t.MeanRegret, t.Count), "Mean excess CarryL1 above optimum");

    foreach(var ws in workbook.Worksheets)
      Format(ws);

    measurements.SheetView.FreezeColumns(3);
    measurements.Column(18).Style.NumberFormat.Format = "0.0000";

    foreach(int col in new[] { 4, 5, 7, 12 })
      statistics.Column(col).Style.NumberFormat.Format = "0.0000";

    foreach(int col in new[] { 9, 11 })
      statistics.Column(col).Style.NumberFormat.Format = "0.00%";

    comparison.Column(6).Style.NumberFormat.Format = "0.00%";

    foreach(int r in new[] { 4, 5, 8, 9, 10 })
      prediction.Cell(r, 2).Style.NumberFormat.Format = "0.00%";

    prediction.Cell(11, 2).Style.NumberFormat.Format = "0.0000";

    config.Column(1).Width = 30; config.Column(2).Width = 78;

    prediction.Column(1).Width = 30;
    prediction.Column(3).Width = 78;

    if(row > 2)
      measurements.Range(2, 17, row - 1, 17).AddConditionalFormat().WhenEquals(1).Fill.SetBackgroundColor(XLColor.LightGreen);

    cancellationToken.ThrowIfCancellationRequested();

    string path = Path.GetFullPath(fileName);

    Directory.CreateDirectory(Path.GetDirectoryName(path)!);

    string temporary = Path.Combine(Path.GetDirectoryName(path)!, $".{Guid.NewGuid():N}.xlsx");

    try
    {
      workbook.SaveAs(temporary);

      cancellationToken.ThrowIfCancellationRequested();

      File.Move(temporary, path, overwrite: true);
    }
    finally
    {
      if(File.Exists(temporary))
        File.Delete(temporary);
    }

    return result;
  }

  private static double Rate(double value, long count) => count == 0 ? double.NaN : value;
  private static double Ratio(long numerator, long denominator) => denominator == 0 ? double.NaN : (double)numerator / denominator;

  private static void WriteMeasurement(IXLWorksheet ws, int row, CarryAnalyzer.CarryResult r)
  {
    Write(ws, row, r.N, r.P, r.Q, r.Radix, r.Balanced, r.DigitCountP, r.DigitCountQ, r.DigitCountN,
        r.DigitSumP, r.DigitSumQ, r.DigitSumN, r.CarryL1, r.CarryMax, r.CarryCount, r.CarryZeroCount,
        r.TopQuarterCarryL1, r.CarryFree, r.DigitScore, r.AbsoluteDigitSumP, r.AbsoluteDigitSumQ,
        r.AbsoluteDigitSumN, r.CarrySum, r.CarryPositionCount, r.TopQuarterPositions);
  }

  private static void Header(IXLWorksheet ws, params string[] titles)
  {
    for(int i = 0; i < titles.Length; i++)
      ws.Cell(1, i + 1).Value = titles[i];
  }

  // Excel speichert Zahlen mit maximal 15 signifikanten Dezimalstellen.
  private static void Write(IXLWorksheet ws, int row, params object[] values)
  {
    for(int i = 0; i < values.Length; i++)
    {
      var cell = ws.Cell(row, i + 1);

      switch(values[i])
      {
        case BigInteger b: WriteInteger(cell, b); break;
        case long l: WriteInteger(cell, l); break;
        case int n: cell.Value = n; break;
        case bool flag: cell.Value = flag ? 1 : 0; break;
        case double d when double.IsFinite(d): cell.Value = d; break;
        case double _: cell.Value = "N/A"; break;
        case string s: cell.Value = s; break;
        default: throw new InvalidOperationException("Nicht unterstützter Zelltyp.");
      }
    }
  }

  private static void WriteInteger(IXLCell cell, BigInteger value)
  {
    if(BigInteger.Abs(value) <= 999_999_999_999_999L)
      cell.Value = (double)value;
    else
      cell.Value = value.ToString(CultureInfo.InvariantCulture);
  }

  private static void Format(IXLWorksheet ws)
  {
    var used = ws.RangeUsed()!;
    var header = ws.Range(1, 1, 1, used.ColumnCount());

    header.Style.Font.Bold = true;
    header.Style.Font.FontColor = XLColor.White;
    header.Style.Fill.BackgroundColor = XLColor.DarkBlue;

    ws.SheetView.FreezeRows(1);

    used.SetAutoFilter();

    for(int i = 1; i <= used.ColumnCount(); i++)
      ws.Column(i).Width = Math.Max(16, ws.Cell(1, i).GetString().Length + 3);
  }
}
