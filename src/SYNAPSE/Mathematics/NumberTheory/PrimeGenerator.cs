using System.Collections;

namespace SYNAPSE.Mathematics.NumberTheory;

/// <summary>
/// Stellt Methoden zur Erzeugung, Prüfung und Zählung von Primzahlen bereit.
/// </summary>
/// <remarks>
/// Für zusammenhängende Zahlenbereiche wird ein optimiertes Sieb des
/// Eratosthenes verwendet, welches nur ungerade Zahlen berücksichtigt.
/// </remarks>
public static class PrimeGenerator
{
  /// <summary>
  /// Ermittelt alle Primzahlen von 2 bis zur angegebenen Obergrenze.
  /// </summary>
  /// <param name="n">Inklusive Obergrenze des Zahlenbereichs.</param>
  /// <returns>Aufsteigend sortierte Primzahlen; bei n kleiner als 2 eine leere Liste.</returns>
  public static List<int> GetPrimes(int n)
  {
    return GetPrimes(2, n);
  }

  /// <summary>
  /// Ermittelt alle Primzahlen innerhalb eines geschlossenen Intervalls.
  /// </summary>
  /// <param name="min">Inklusive Untergrenze.</param>
  /// <param name="max">Inklusive Obergrenze.</param>
  /// <returns>Aufsteigend sortierte Primzahlen; bei leerem Intervall eine leere Liste.</returns>
  public static List<int> GetPrimes(int min, int max)
  {
    var primes = new List<int>();

    if(max < 2 || min > max)
      return primes;

    if(min <= 2)
      primes.Add(2);

    var composite = CreateSieve(max);
    long start = Math.Max(3, min);

    if(start % 2 == 0)
      start++;

    for(long i = start; i <= max; i += 2)
    {
      if(!composite[(int)(i / 2)])
        primes.Add((int)i);
    }

    return primes;
  }

  /// <summary>
  /// Prüft durch Probedivision, ob eine einzelne Ganzzahl prim ist.
  /// </summary>
  /// <param name="number">Zu prüfende Ganzzahl.</param>
  /// <returns>True bei einer Primzahl, andernfalls false.</returns>
  /// <remarks>
  /// Nach der Prüfung auf 2 und 3 werden nur Kandidaten der Form 6k ± 1
  /// bis zur Quadratwurzel der Zahl untersucht.
  /// </remarks>
  public static bool IsPrime(int number)
  {
    if(number < 2)
      return false;

    if(number == 2 || number == 3)
      return true;

    if(number % 2 == 0 || number % 3 == 0)
      return false;

    for(int i = 5; i <= number / i; i += 6)
    {
      if(number % i == 0 || number % (i + 2) == 0)
        return false;
    }

    return true;
  }

  /// <summary>
  /// Zählt alle Primzahlen bis zur angegebenen Obergrenze, ohne eine Ergebnisliste anzulegen.
  /// </summary>
  /// <param name="n">Inklusive Obergrenze.</param>
  /// <returns>Anzahl der Primzahlen im Intervall von 2 bis n.</returns>
  public static int CountPrimes(int n)
  {
    if(n < 2)
      return 0;

    var composite = CreateSieve(n);
    int count = 1;

    for(long i = 3; i <= n; i += 2)
    {
      if(!composite[(int)(i / 2)])
        count++;
    }

    return count;
  }

  /// <summary>
  /// Ermittelt die kleinste Primzahl, die strikt über der angegebenen Zahl liegt.
  /// </summary>
  /// <param name="number">Ausgangszahl.</param>
  /// <returns>Die nächstgrössere Primzahl.</returns>
  /// <exception cref="OverflowException">
  /// Im Wertebereich von Int32 existiert keine grössere Primzahl.
  /// </exception>
  public static int GetNextPrime(int number)
  {
    if(number < 2)
      return 2;

    long candidate = (long)number + 1;

    if(candidate % 2 == 0)
      candidate++;

    for(; candidate <= int.MaxValue; candidate += 2)
    {
      if(IsPrime((int)candidate))
        return (int)candidate;
    }

    throw new OverflowException("Keine grössere Primzahl im Int32-Wertebereich vorhanden.");
  }

  /// <summary>
  /// Erstellt ein kompaktes Sieb für ungerade Zahlen bis zur Obergrenze.
  /// </summary>
  /// <param name="n">Obergrenze; mindestens 2.</param>
  /// <returns>Bitfeld, in dem gesetzte Bits zusammengesetzte ungerade Zahlen markieren.</returns>
  /// <remarks>
  /// Index i entspricht der Zahl 2 * i + 1. Die Zahl 1 wird separat markiert.
  /// Laufzeit: O(n log log n); Speicherbedarf des Bitfelds: ungefähr n / 16 Bytes.
  /// </remarks>
  private static BitArray CreateSieve(int n)
  {
    var composite = new BitArray(n / 2 + 1);

    composite[0] = true;

    for(int p = 3; p <= n / p; p += 2)
    {
      if(composite[p / 2])
        continue;

      // Kleinere Vielfache wurden bereits markiert.
      // Gerade Vielfache werden nicht im Sieb gespeichert.
      for(long j = (long)p * p; j <= n; j += 2L * p)
        composite[(int)(j / 2)] = true;
    }

    return composite;
  }
}
