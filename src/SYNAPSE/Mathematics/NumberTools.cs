namespace SYNAPSE.Mathematics;

using System;
using System.Collections.Generic;
using System.Numerics;

public static class NumberTools
{
  private const string Digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

  /// <summary>
  /// Konvertiert eine Dezimalzahl in eine beliebige
  /// Basis zwischen 2 und 62.
  /// </summary>
  public static string ToBase(BigInteger number, int radix)
  {
    ValidateBase(radix);

    if(number.IsZero)
      return "0";

    bool negative = number.Sign < 0;

    number = BigInteger.Abs(number);

    var result = new List<char>();

    while(number > 0)
    {
      number = BigInteger.DivRem(
          number, radix, out BigInteger remainder);

      result.Add(Digits[(int)remainder]);
    }

    if(negative)
      result.Add('-');

    result.Reverse();

    return new string(result.ToArray());
  }

  /// <summary>
  /// Konvertiert eine Zahl aus einer beliebigen Basis
  /// zurück in eine Dezimalzahl.
  /// </summary>
  public static BigInteger FromBase(string value, int radix)
  {
    ValidateBase(radix);

    if(string.IsNullOrWhiteSpace(value))
      throw new ArgumentException("Ungültige Zahl.", nameof(value));

    value = value.Trim();

    bool negative = value[0] == '-';
    int start = negative ? 1 : 0;

    if(start == value.Length)
      throw new FormatException("Keine Ziffern vorhanden.");

    BigInteger result = BigInteger.Zero;

    for(int i = start; i < value.Length; i++)
    {
      char c = radix <= 36
          ? char.ToUpperInvariant(value[i])
          : value[i];

      int digit = Digits.IndexOf(c);

      if(digit < 0 || digit >= radix)
      {
        throw new FormatException(
            $"Zeichen '{value[i]}' ist in Basis {radix} ungültig.");
      }

      result = result * radix + digit;
    }

    return negative ? -result : result;
  }

  /// <summary>
  /// Konvertiert direkt zwischen zwei Zahlensystemen.
  /// </summary>
  public static string ConvertBase(
      string value, int sourceBase, int targetBase)
  {
    return ToBase(FromBase(value, sourceBase), targetBase);
  }

  private static void ValidateBase(int radix)
  {
    if(radix < 2 || radix > Digits.Length)
    {
      throw new ArgumentOutOfRangeException(
          nameof(radix),
          "Die Basis muss zwischen 2 und 62 liegen.");
    }
  }
}
