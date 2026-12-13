using System.Globalization;
using System.Numerics;

namespace SYNAPSE.Mathematics.NumeralSystems;

/// <summary>
/// Konvertiert Ganzzahlen in balancierte Stellenwertsysteme ungerader Basis.
/// Die Ziffern liegen zwischen -(Basis-1)/2 und +(Basis-1)/2.
/// Ziffernarrays beginnen mit der niederwertigsten Stelle.
/// </summary>
public static class BalancedBaseConverter
{
  /// <summary>Ermittelt die kanonischen balancierten Ziffern einer Ganzzahl.</summary>
  /// <param name="number">Ganzzahl, auch negativ.</param>
  /// <param name="radix">Ungerade Basis ab 3.</param>
  /// <returns>Ziffern in aufsteigender Stellenreihenfolge; Null ergibt [0].</returns>
  public static int[] GetDigits(BigInteger number, int radix)
  {
    ValidateBase(radix);

    int limit = radix / 2;
    var result = new List<int>();

    do
    {
      number = BigInteger.DivRem(number, radix, out var remainder);

      if(remainder > limit)
      {
        remainder -= radix;
        number++;
      }
      else if(remainder < -limit)
      {
        remainder += radix;
        number--;
      }

      result.Add((int)remainder);

    } while(!number.IsZero);

    return result.ToArray();
  }

  /// <summary>Rekonstruiert eine Ganzzahl aus balancierten Ziffern.</summary>
  /// <param name="digits">Ziffern, niederwertigste Stelle zuerst.</param>
  /// <param name="radix">Ungerade Basis ab 3.</param>
  /// <returns>Numerischer Wert, gegebenenfalls negativ.</returns>
  public static BigInteger FromDigits(IReadOnlyList<int> digits, int radix)
  {
    ValidateBase(radix);

    ArgumentNullException.ThrowIfNull(digits);

    if(digits.Count == 0)
      throw new ArgumentException("Keine Ziffern vorhanden.", nameof(digits));

    int limit = radix / 2;

    BigInteger result = 0;

    for(int i = digits.Count - 1; i >= 0; i--)
    {
      if(digits[i] < -limit || digits[i] > limit)
        throw new ArgumentException("Ungültige balancierte Ziffer.", nameof(digits));

      result = result * radix + digits[i];
    }

    return result;
  }

  /// <summary>Formatiert balancierte Ziffern mit Leerzeichen als Trennzeichen.</summary>
  /// <param name="number">Ganzzahl, auch negativ.</param>
  /// <param name="radix">Ungerade Basis ab 3.</param>
  /// <returns>Ziffernfolge, höchstwertige Stelle zuerst, z.B. "1 -1 -1".</returns>
  public static string ToBase(BigInteger number, int radix)
  {
    var digits = GetDigits(number, radix);

    Array.Reverse(digits);

    return string.Join(" ", Array.ConvertAll(digits, d => d.ToString(CultureInfo.InvariantCulture)));
  }

  /// <summary>Liest eine balancierte Ziffernfolge mit Leerzeichen als Trennzeichen.</summary>
  /// <param name="value">Ziffernfolge, höchstwertige Stelle zuerst.</param>
  /// <param name="radix">Ungerade Basis ab 3.</param>
  /// <returns>Numerischer Wert der Ziffernfolge.</returns>
  public static BigInteger FromBase(string value, int radix)
  {
    ValidateBase(radix);

    if(string.IsNullOrWhiteSpace(value))
      throw new ArgumentException("Keine Ziffern vorhanden.", nameof(value));

    var parts = value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

    var digits = new int[parts.Length];

    for(int i = 0; i < parts.Length; i++)
      digits[parts.Length - 1 - i] = int.Parse(parts[i], CultureInfo.InvariantCulture);

    return FromDigits(digits, radix);
  }

  /// <summary>Berechnet die vorzeichenbehaftete Quersumme.</summary>
  /// <param name="number">Ganzzahl.</param>
  /// <param name="radix">Ungerade Basis ab 3.</param>
  public static BigInteger GetDigitSum(BigInteger number, int radix)
  {
    BigInteger sum = 0;

    foreach(int digit in GetDigits(number, radix))
      sum += digit;

    return sum;
  }

  /// <summary>Berechnet die Summe der absoluten Ziffernwerte (L1-Norm).</summary>
  /// <param name="number">Ganzzahl.</param>
  /// <param name="radix">Ungerade Basis ab 3.</param>
  public static BigInteger GetAbsoluteDigitSum(BigInteger number, int radix)
  {
    BigInteger sum = 0;

    foreach(int digit in GetDigits(number, radix))
      sum += Math.Abs(digit);

    return sum;
  }

  private static void ValidateBase(int radix)
  {
    if(radix < 3 || radix % 2 == 0)
      throw new ArgumentOutOfRangeException(nameof(radix), "Eine ungerade Basis ab 3 ist erforderlich.");
  }
}
