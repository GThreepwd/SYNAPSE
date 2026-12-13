using SYNAPSE.Mathematics.NumberTheory;
using SYNAPSE.Mathematics.NumeralSystems;

using System.Numerics;

namespace SYNAPSE.Research.Experiments;

/// <summary>
/// Führt reproduzierbare Carry-Experimente mit sämtlichen ungeordneten
/// Primzahlpaaren eines vorgegebenen Intervalls durch.
/// </summary>
/// <remarks>
/// Die Klasse enthält weder Excel- noch KI-Abhängigkeiten. Die Faktoren
/// sind ausschliesslich für die Erhebung der Referenzdaten bekannt.
/// </remarks>
public static class CarryComplexityExperiment
{
  /// <summary>Legt den Umfang der Versuchsreihe fest.</summary>
  public sealed record Options
  {
    /// <summary>Kleinster zulässiger Primfaktor.</summary>
    public int MinPrime { get; init; } = 2;

    /// <summary>Grösster zulässiger Primfaktor.</summary>
    public int MaxPrime { get; init; } = 100;

    /// <summary>Zu untersuchende Basen.</summary>
    public IReadOnlyList<int> Bases { get; init; } = new[] { 3, 5, 7, 9, 10 };

    /// <summary>Zusätzlich balancierte Darstellungen ungerader Basen prüfen.</summary>
    public bool IncludeBalanced { get; init; } = true;

    /// <summary>Obergrenze für die absolute Carry-Summe bei Low-Carry.</summary>
    public int LowCarryThreshold { get; init; } = 2;
  }

  /// <summary>Statistische Kennzahlen je Basis und Darstellungsart.</summary>
  public sealed record BaseStatistics(
      int Radix, bool Balanced, long Count,
      double MeanCarryL1, double MeanCarryPerPosition,
      BigInteger MaxCarryL1, double MeanTopCarryPerBoundary,
      long CarryFreeCount, long LowCarryCount,
      double DigitScoreCarryCorrelation)
  {
    /// <summary>Anteil übertragsfreier Produkte zwischen null und eins.</summary>
    public double CarryFreeRate => Count == 0 ? 0 : (double)CarryFreeCount / Count;

    /// <summary>Anteil der Produkte innerhalb des Low-Carry-Budgets.</summary>
    public double LowCarryRate => Count == 0 ? 0 : (double)LowCarryCount / Count;
  }

  /// <summary>Gepaarter Vergleich normaler und balancierter Darstellungen.</summary>
  public sealed record PairedStatistics(int Radix, long Better, long Equal, long Worse)
  {
    /// <summary>Anzahl verglichener Primzahlpaare.</summary>
    public long Count => Better + Equal + Worse;

    /// <summary>Anteil mit kleinerer absoluter Carry-Summe im balancierten System.</summary>
    public double ImprovementRate => Count == 0 ? 0 : (double)Better / Count;
  }

  /// <summary>Bewertung der rein aus N berechenbaren DigitScore-Heuristik.</summary>
  /// <remarks>Bei Gleichstand entscheidet die kleinere Basis, danach Standard vor balanciert.</remarks>
  public sealed record PredictionStatistics(long Count, long OptimalHits,
      long LowCarryHits, long LowCarryPossible, double MeanRegret,
      double RandomOptimalRate, double RandomLowCarryRate)
  {
    /// <summary>Anteil der Vorhersagen mit minimaler Carry-Summe.</summary>
    public double OptimalRate => Count == 0 ? 0 : (double)OptimalHits / Count;
  }

  /// <summary>Aggregiertes Ergebnis einer vollständigen Versuchsreihe.</summary>
  public sealed record Result(long PrimeCount, long PairCount, long MeasurementCount,
      long PairsWithCarryFree, long PairsWithLowCarry,
      IReadOnlyList<BaseStatistics> Bases,
      IReadOnlyList<PairedStatistics> Comparisons,
      PredictionStatistics Prediction);

  /// <summary>Fortschritt der Versuchsreihe.</summary>
  public sealed record Progress(long CompletedPairs, long TotalPairs, long Measurements);

  /// <summary>
  /// Analysiert alle Primzahlpaare inklusive Quadrate. Messwerte werden optional
  /// einzeln an einen Empfänger weitergereicht und nicht dauerhaft gespeichert.
  /// </summary>
  /// <param name="options">Konfiguration der Versuchsreihe.</param>
  /// <param name="onMeasurement">Optionaler Empfänger für jeden einzelnen Messwert.</param>
  /// <param name="onProgress">Optionaler Empfänger für Fortschrittsmeldungen.</param>
  /// <param name="cancellationToken">Ermöglicht den Abbruch der Berechnung.</param>
  /// <returns>Aggregierte statistische Ergebnisse.</returns>
  public static Result Run(Options options, Action<CarryAnalyzer.CarryResult>? onMeasurement = null, Action<Progress>? onProgress = null, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(options);
    ArgumentNullException.ThrowIfNull(options.Bases);

    if(options.MinPrime < 2 || options.MaxPrime < options.MinPrime)
      throw new ArgumentOutOfRangeException(nameof(options), "Ungültiges Primzahlintervall.");

    if(options.LowCarryThreshold < 0)
      throw new ArgumentOutOfRangeException(nameof(options), "Ungültiges Carry-Budget.");

    var bases = options.Bases.Distinct().OrderBy(b => b).ToArray();

    if(bases.Length == 0 || bases.Any(b => b < 2))
      throw new ArgumentException("Mindestens eine gültige Basis erforderlich.", nameof(options));

    var modes = bases.SelectMany(b => options.IncludeBalanced && b % 2 != 0
        ? new[] { (Radix: b, Balanced: false), (Radix: b, Balanced: true) }
        : new[] { (Radix: b, Balanced: false) }).ToArray();

    var stats = modes.ToDictionary(m => m, _ => new Accumulator());
    var paired = modes.Where(m => m.Balanced).ToDictionary(m => m.Radix, _ => new long[3]);

    cancellationToken.ThrowIfCancellationRequested();

    var primes = PrimeGenerator.GetPrimes(options.MinPrime, options.MaxPrime);
    long total = (long)primes.Count * (primes.Count + 1L) / 2;
    long pairs = 0, measurements = 0, free = 0, low = 0, hits = 0, lowHits = 0;
    double regret = 0, randomOptimal = 0, randomLow = 0;
    var results = new CarryAnalyzer.CarryResult[modes.Length];

    onProgress?.Invoke(new Progress(0, total, 0));

    for(int i = 0; i < primes.Count; i++)
    {
      for(int j = i; j < primes.Count; j++)
      {
        cancellationToken.ThrowIfCancellationRequested();

        for(int k = 0; k < modes.Length; k++)
        {
          var mode = modes[k];
          var r = CarryAnalyzer.Analyze(primes[i], primes[j], mode.Radix, mode.Balanced);

          results[k] = r;
          stats[mode].Add(r, options.LowCarryThreshold);
          measurements++;
          onMeasurement?.Invoke(r);

          if(mode.Balanced)
          {
            int comparison = r.CarryL1.CompareTo(results[k - 1].CarryL1);
            paired[mode.Radix][comparison < 0 ? 0 : comparison == 0 ? 1 : 2]++;
          }
        }

        BigInteger minimum = results.Min(r => r.CarryL1);

        if(minimum.IsZero) free++;
        if(minimum <= options.LowCarryThreshold) low++;

        // Vorhersage nutzt nur DigitScore von N und die feste Modusreihenfolge.
        var predicted = results[0];

        foreach(var r in results)
          if(r.DigitScore > predicted.DigitScore) predicted = r;

        if(predicted.CarryL1 == minimum) hits++;
        if(predicted.CarryL1 <= options.LowCarryThreshold) lowHits++;

        regret += (double)(predicted.CarryL1 - minimum);
        randomOptimal += (double)results.Count(r => r.CarryL1 == minimum) / modes.Length;
        randomLow += (double)results.Count(r => r.CarryL1 <= options.LowCarryThreshold) / modes.Length;

        pairs++;

        if(pairs % 100 == 0 || pairs == total)
          onProgress?.Invoke(new Progress(pairs, total, measurements));
      }
    }

    return new Result(primes.Count, pairs, measurements, free, low,
        Array.AsReadOnly(modes.Select(m => stats[m].Build(m.Radix, m.Balanced)).ToArray()),
        Array.AsReadOnly(paired.Select(x => new PairedStatistics(x.Key, x.Value[0], x.Value[1], x.Value[2])).ToArray()),
        new PredictionStatistics(pairs, hits, lowHits, low,
            pairs == 0 ? 0 : regret / pairs,
            pairs == 0 ? 0 : randomOptimal / pairs,
            pairs == 0 ? 0 : randomLow / pairs));
  }

  // Online-Aggregation: konstanter Speicherbedarf je Basis und Darstellungsart.
  private sealed class Accumulator
  {
    private long count, free, low;
    private double meanX, meanY, m2X, m2Y, covariance, perPosition, top;
    private BigInteger max;

    public void Add(CarryAnalyzer.CarryResult r, int threshold)
    {
      count++;

      double x = r.DigitScore, y = (double)r.CarryL1;
      double dx = x - meanX, dy = y - meanY;

      meanX += dx / count;
      meanY += dy / count;
      m2X += dx * (x - meanX);
      m2Y += dy * (y - meanY);
      covariance += dx * (y - meanY);
      perPosition += (y / Math.Max(1, r.CarryPositionCount) - perPosition) / count;
      top += ((double)r.TopQuarterCarryL1 / (r.TopQuarterPositions + 1) - top) / count;
      max = BigInteger.Max(max, r.CarryL1);

      if(r.CarryFree) 
        free++;

      if(r.CarryL1 <= threshold)
        low++;
    }

    public BaseStatistics Build(int radix, bool balanced) => new(radix, balanced, count,
        meanY, perPosition, max, top, free, low,
        m2X > 0 && m2Y > 0 ? covariance / Math.Sqrt(m2X * m2Y) : double.NaN);
  }
}
