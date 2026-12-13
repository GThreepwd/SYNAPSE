using System.Numerics;

namespace SYNAPSE.Mathematics.NumeralSystems;

/// <summary>
/// Analysiert die kanonischen Stellenüberträge bei der Multiplikation
/// positiver Ganzzahlen in normalen oder balancierten Zahlensystemen.
/// Die Berechnung erfolgt unabhängig von Excel und den Forschungsdiensten.
/// </summary>
/// <remarks>
/// Alle Ziffern und Polynomkoeffizienten sind aufsteigend nach Stellenwert
/// angeordnet. Die Berechnung verwendet BigInteger, um Überläufe bei
/// grossen Faktoren und Basen zu vermeiden.
/// </remarks>
public static class CarryAnalyzer
{
  /// <summary>Beschreibt eine einzelne Position der Carry-Normalisierung.</summary>
  /// <param name="Position">Stellenindex, beginnend bei null.</param>
  /// <param name="Coefficient">Unnormalisierter Faltungskoeffizient.</param>
  /// <param name="CarryIn">Eingehender Übertrag.</param>
  /// <param name="Digit">Normalisierte Ziffer.</param>
  /// <param name="CarryOut">Ausgehender Übertrag.</param>
  public sealed record CarryStep(
      int Position, BigInteger Coefficient, BigInteger CarryIn,
      int Digit, BigInteger CarryOut)
  {
    /// <summary>Summe aus Faltungskoeffizient und eingehendem Übertrag.</summary>
    public BigInteger Value => Coefficient + CarryIn;
  }

  /// <summary>Enthält die exakten Ergebnisse einer Carry-Analyse.</summary>
  public sealed class CarryResult
  {
    internal CarryResult(BigInteger p, BigInteger q, int radix, bool balanced,
        int[] a, int[] b, int[] digits, BigInteger[] convolution,
        List<CarryStep> steps)
    {
      P = p;
      Q = q;
      N = p * q;
      Radix = radix;
      Balanced = balanced;
      DigitsP = Array.AsReadOnly(a);
      DigitsQ = Array.AsReadOnly(b);
      DigitsN = Array.AsReadOnly(digits);
      Convolution = Array.AsReadOnly(convolution);
      Steps = steps.AsReadOnly();

      // K(x) = c1 + c2*x + ...; der letzte Übertrag ist null.
      var coefficients = steps.Select(s => s.CarryOut).ToArray();

      int length = coefficients.Length;

      while(length > 1 && coefficients[length - 1].IsZero)
        length--;

      Array.Resize(ref coefficients, length);

      CarryPolynomial = Array.AsReadOnly(coefficients);

      DigitSumP = SumDigits(a, false);
      DigitSumQ = SumDigits(b, false);
      DigitSumN = SumDigits(digits, false);
      AbsoluteDigitSumP = SumDigits(a, true);
      AbsoluteDigitSumQ = SumDigits(b, true);
      AbsoluteDigitSumN = SumDigits(digits, true);

      // Innere Grenzen: c1 bis c(L-1), ohne c0 und cL.
      int internalCount = steps.Count - 1;

      BigInteger signed = 0, l1 = 0, max = 0;

      int nonzero = 0;

      for(int i = 0; i < internalCount; i++)
      {
        BigInteger c = steps[i].CarryOut;
        signed += c;

        BigInteger magnitude = BigInteger.Abs(c);
        l1 += magnitude;

        max = BigInteger.Max(max, magnitude);

        if(!c.IsZero)
          nonzero++;
      }

      CarrySum = signed;
      CarryL1 = l1;
      CarryMax = max;
      CarryCount = nonzero;
      CarryZeroCount = internalCount - nonzero;

      // Oberste m Positionen samt beiden Randüberträgen.
      TopQuarterPositions = (steps.Count - 1) / 4 + 1;

      int first = steps.Count - TopQuarterPositions;

      BigInteger top = BigInteger.Abs(steps[first].CarryIn);

      for(int i = first; i < steps.Count; i++)
        top += BigInteger.Abs(steps[i].CarryOut);

      TopQuarterCarryL1 = top;

      int maxDigit = balanced ? radix / 2 : radix - 1;

      DigitScore = (double)AbsoluteDigitSumN /
          ((double)digits.Length * maxDigit);
    }

    /// <summary>Produkt der beiden Faktoren.</summary>
    public BigInteger N { get; }

    /// <summary>Erster Faktor.</summary>
    public BigInteger P { get; }

    /// <summary>Zweiter Faktor.</summary>
    public BigInteger Q { get; }

    /// <summary>Verwendete Basis.</summary>
    public int Radix { get; }

    /// <summary>Gibt an, ob balancierte Ziffern verwendet werden.</summary>
    public bool Balanced { get; }

    /// <summary>Ziffern des ersten Faktors, niederwertigste Stelle zuerst.</summary>
    public IReadOnlyList<int> DigitsP { get; }

    /// <summary>Ziffern des zweiten Faktors, niederwertigste Stelle zuerst.</summary>
    public IReadOnlyList<int> DigitsQ { get; }

    /// <summary>Kanonische Ziffern des Produkts.</summary>
    public IReadOnlyList<int> DigitsN { get; }

    /// <summary>Koeffizienten des unnormalisierten Polynomprodukts.</summary>
    public IReadOnlyList<BigInteger> Convolution { get; }

    /// <summary>Alle Normalisierungsschritte, inklusive zusätzlicher Stellen.</summary>
    public IReadOnlyList<CarryStep> Steps { get; }

    /// <summary>Koeffizienten von K(x), ohne führende Nullen.</summary>
    public IReadOnlyList<BigInteger> CarryPolynomial { get; }

    /// <summary>Anzahl Ziffern des ersten Faktors.</summary>
    public int DigitCountP => DigitsP.Count;

    /// <summary>Anzahl Ziffern des zweiten Faktors.</summary>
    public int DigitCountQ => DigitsQ.Count;

    /// <summary>Anzahl kanonischer Produktziffern.</summary>
    public int DigitCountN => DigitsN.Count;

    /// <summary>Vorzeichenbehaftete Quersumme des ersten Faktors.</summary>
    public BigInteger DigitSumP { get; }

    /// <summary>Vorzeichenbehaftete Quersumme des zweiten Faktors.</summary>
    public BigInteger DigitSumQ { get; }

    /// <summary>Vorzeichenbehaftete Quersumme des Produkts.</summary>
    public BigInteger DigitSumN { get; }

    /// <summary>Absolute Quersumme des ersten Faktors.</summary>
    public BigInteger AbsoluteDigitSumP { get; }

    /// <summary>Absolute Quersumme des zweiten Faktors.</summary>
    public BigInteger AbsoluteDigitSumQ { get; }

    /// <summary>Absolute Quersumme des Produkts.</summary>
    public BigInteger AbsoluteDigitSumN { get; }

    /// <summary>Vorzeichenbehaftete Summe aller Überträge, K(1).</summary>
    public BigInteger CarrySum { get; }

    /// <summary>Summe der absoluten Überträge (L1-Norm).</summary>
    public BigInteger CarryL1 { get; }

    /// <summary>Grösster absoluter Einzelübertrag.</summary>
    public BigInteger CarryMax { get; }

    /// <summary>Anzahl der inneren Überträge ungleich null.</summary>
    public int CarryCount { get; }

    /// <summary>Anzahl der inneren Überträge gleich null.</summary>
    public int CarryZeroCount { get; }

    /// <summary>Anzahl der inneren Carry-Positionen.</summary>
    public int CarryPositionCount => CarryCount + CarryZeroCount;

    /// <summary>Anzahl der Positionen im oberen Viertel, aufgerundet.</summary>
    public int TopQuarterPositions { get; }

    /// <summary>
    /// Absolute Carry-Summe im oberen Viertel der Rechenpositionen,
    /// inklusive der angrenzenden unteren und oberen Carry-Grenze.
    /// </summary>
    public BigInteger TopQuarterCarryL1 { get; }

    /// <summary>Gibt an, ob alle Überträge null sind.</summary>
    public bool CarryFree => CarryL1.IsZero;

    /// <summary>
    /// Normierte absolute Produktquersumme zwischen null und eins.
    /// Diese experimentelle Kennzahl ist allein aus N berechenbar.
    /// </summary>
    public double DigitScore { get; }
  }

  /// <summary>
  /// Multipliziert die Ziffernpolynome zweier positiver Ganzzahlen und
  /// normalisiert das Ergebnis mittels kanonischer Stellenüberträge.
  /// </summary>
  /// <param name="p">Erster positiver Faktor, nicht zwingend prim.</param>
  /// <param name="q">Zweiter positiver Faktor, nicht zwingend prim.</param>
  /// <param name="radix">Basis ab 2; balanciert nur ungerade Basen ab 3.</param>
  /// <param name="balanced">Aktiviert die balancierte Zifferndarstellung.</param>
  /// <returns>Exakte Analyse mit Ziffern, Faltung und Carry-Kennzahlen.</returns>
  /// <exception cref="ArgumentOutOfRangeException">Ungültiger Faktor oder Basis.</exception>
  /// <exception cref="InvalidOperationException">Eine mathematische Kontrolle ist fehlgeschlagen.</exception>
  public static CarryResult Analyze(BigInteger p, BigInteger q, int radix, bool balanced = false)
  {
    if(p.Sign <= 0) throw new ArgumentOutOfRangeException(nameof(p));
    if(q.Sign <= 0) throw new ArgumentOutOfRangeException(nameof(q));

    if(radix < 2 || (balanced && radix % 2 == 0))
      throw new ArgumentOutOfRangeException(nameof(radix));

    int[] a = GetDigits(p, radix, balanced);
    int[] b = GetDigits(q, radix, balanced);

    int[] expected = GetDigits(p * q, radix, balanced);

    var convolution = new BigInteger[checked(a.Length + b.Length - 1)];

    // Faltung: Koeffizient k = Summe aller a_i * b_j mit i+j=k.
    for(int i = 0; i < a.Length; i++)
      for(int j = 0; j < b.Length; j++)
        convolution[i + j] += (BigInteger)a[i] * b[j];

    var steps = new List<CarryStep>();

    BigInteger carry = 0;

    for(int i = 0; i < convolution.Length || !carry.IsZero; i++)
    {
      BigInteger coefficient = i < convolution.Length ? convolution[i] : BigInteger.Zero;
      BigInteger value = coefficient + carry;
      BigInteger digit = value % radix;

      if(digit.Sign < 0)
        digit += radix;

      if(balanced && digit > radix / 2)
        digit -= radix;

      BigInteger next = (value - digit) / radix;

      steps.Add(new CarryStep(i, coefficient, carry, (int)digit, next));

      carry = next;
    }

    var normalized = steps.Select(s => s.Digit).ToList();

    while(normalized.Count > 1 && normalized[^1] == 0)
      normalized.RemoveAt(normalized.Count - 1);

    if(!normalized.SequenceEqual(expected))
      throw new InvalidOperationException("Die Carry-Normalisierung ist fehlerhaft.");

    var result = new CarryResult(p, q, radix, balanced, a, b, expected, convolution, steps);

    if(result.DigitSumP * result.DigitSumQ - result.DigitSumN != (radix - 1) * result.CarrySum)
      throw new InvalidOperationException("Die Quersummenidentität ist verletzt.");

    // Koeffizientenweise Prüfung: Pp*Pq - Pn = (b-x)*K.
    for(int i = 0; i < steps.Count; i++)
    {
      BigInteger digit = i < expected.Length ? expected[i] : 0;

      if(steps[i].Coefficient - digit != radix * steps[i].CarryOut - steps[i].CarryIn)
        throw new InvalidOperationException("Die Carry-Polynomidentität ist verletzt.");
    }

    return result;
  }

  private static int[] GetDigits(BigInteger value, int radix, bool balanced)
      => balanced ? BalancedBaseConverter.GetDigits(value, radix)
                  : BaseConverter.GetDigits(value, radix);

  private static BigInteger SumDigits(IEnumerable<int> digits, bool absolute)
  {
    BigInteger sum = 0;

    foreach(int digit in digits)
      sum += absolute ? Math.Abs(digit) : digit;

    return sum;
  }
}
