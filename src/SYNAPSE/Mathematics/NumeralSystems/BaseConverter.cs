using System.Numerics;

namespace SYNAPSE.Mathematics.NumeralSystems;

/// <summary>
/// Konvertiert Ganzzahlen zwischen gewöhnlichen Stellenwertsystemen.
/// Ziffernarrays beginnen immer mit der niederwertigsten Stelle.
/// </summary>
public static class BaseConverter
{
  private const string Digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

  /// <summary>Ermittelt die Ziffern einer nichtnegativen Ganzzahl.</summary>
  /// <param name="number">Nichtnegative Ganzzahl.</param>
  /// <param name="radix">Basis ab 2.</param>
  /// <returns>Ziffern in aufsteigender Stellenreihenfolge; Null ergibt [0].</returns>
  public static int[] GetDigits(BigInteger number, int radix)
  {
    ValidateBase(radix);

    if(number.Sign < 0)
      throw new ArgumentOutOfRangeException(nameof(number));

    var result = new List<int>();

    do
    {
      number = BigInteger.DivRem(number, radix, out var remainder);
      result.Add((int)remainder);
    } while(!number.IsZero);

    return result.ToArray();
  }

  /// <summary>Rekonstruiert eine Ganzzahl aus ihren Ziffern.</summary>
  /// <param name="digits">Ziffern, niederwertigste Stelle zuerst.</param>
  /// <param name="radix">Basis ab 2.</param>
  /// <returns>Numerischer Wert des Ziffernarrays.</returns>
  public static BigInteger FromDigits(IReadOnlyList<int> digits, int radix)
  {
    ValidateBase(radix);

    ArgumentNullException.ThrowIfNull(digits);

    if(digits.Count == 0)
      throw new ArgumentException("Keine Ziffern vorhanden.", nameof(digits));

    BigInteger result = 0;

    for(int i = digits.Count - 1; i >= 0; i--)
    {
      if(digits[i] < 0 || digits[i] >= radix)
        throw new ArgumentException("Ungültige Ziffer.", nameof(digits));

      result = result * radix + digits[i];
    }

    return result;
  }

  /// <summary>Formatiert eine Ganzzahl in einer Basis von 2 bis 62.</summary>
  /// <param name="number">Ganzzahl, auch negativ.</param>
  /// <param name="radix">Zielbasis von 2 bis 62.</param>
  /// <returns>Ziffernfolge mit optionalem Minuszeichen.</returns>
  public static string ToBase(BigInteger number, int radix)
  {
    ValidateTextBase(radix);

    var digits = GetDigits(BigInteger.Abs(number), radix);

    var chars = new char[digits.Length];

    for(int i = 0; i < digits.Length; i++)
      chars[digits.Length - 1 - i] = Digits[digits[i]];

    return (number.Sign < 0 ? "-" : "") + new string(chars);
  }

  /// <summary>Liest eine Ganzzahl in einer Basis von 2 bis 62.</summary>
  /// <param name="value">Ziffernfolge mit optionalem Vorzeichen.</param>
  /// <param name="radix">Quellbasis von 2 bis 62.</param>
  /// <returns>Numerischer Wert der Ziffernfolge.</returns>
  public static BigInteger FromBase(string value, int radix)
  {
    ValidateTextBase(radix);

    if(string.IsNullOrWhiteSpace(value))
      throw new ArgumentException("Keine Zahl vorhanden.", nameof(value));

    value = value.Trim();

    bool negative = value[0] == '-';

    int start = negative || value[0] == '+' ? 1 : 0;

    if(start == value.Length)
      throw new FormatException("Keine Ziffern vorhanden.");

    BigInteger result = 0;

    for(int i = start; i < value.Length; i++)
    {
      char c = radix <= 36 ? char.ToUpperInvariant(value[i]) : value[i];

      int digit = Digits.IndexOf(c);

      if(digit < 0 || digit >= radix)
        throw new FormatException($"Zeichen '{value[i]}' ist in Basis {radix} ungültig.");

      result = result * radix + digit;
    }

    return negative ? -result : result;
  }

  /// <summary>Konvertiert eine Ziffernfolge direkt zwischen zwei Basen.</summary>
  /// <param name="value">Ziffernfolge in der Quellbasis.</param>
  /// <param name="sourceBase">Quellbasis von 2 bis 62.</param>
  /// <param name="targetBase">Zielbasis von 2 bis 62.</param>
  public static string ConvertBase(string value, int sourceBase, int targetBase)
      => ToBase(FromBase(value, sourceBase), targetBase);

  /// <summary>Berechnet die Quersumme des Betrags einer Ganzzahl.</summary>
  /// <param name="number">Ganzzahl.</param>
  /// <param name="radix">Basis ab 2.</param>
  public static BigInteger GetDigitSum(BigInteger number, int radix)
  {
    BigInteger sum = 0;

    foreach(int digit in GetDigits(BigInteger.Abs(number), radix))
      sum += digit;

    return sum;
  }

  /// <summary>Berechnet die Summe der absoluten Ziffernwerte.</summary>
  public static BigInteger GetAbsoluteDigitSum(BigInteger number, int radix)
      => GetDigitSum(number, radix);

  /// <summary>Berechnet die digitale Wurzel des Betrags; Null ergibt Null.</summary>
  /// <param name="number">Ganzzahl.</param>
  /// <param name="radix">Basis ab 2.</param>
  public static BigInteger GetDigitalRoot(BigInteger number, int radix)
  {
    ValidateBase(radix);

    number = BigInteger.Abs(number);

    return number.IsZero ? BigInteger.Zero : 1 + (number - 1) % (radix - 1);
  }

  private static void ValidateBase(int radix)
  {
    if(radix < 2)
      throw new ArgumentOutOfRangeException(nameof(radix));
  }

  private static void ValidateTextBase(int radix)
  {
    if(radix < 2 || radix > Digits.Length)
      throw new ArgumentOutOfRangeException(nameof(radix), "Die Basis liegt ausserhalb von 2 bis 62.");
  }
}
