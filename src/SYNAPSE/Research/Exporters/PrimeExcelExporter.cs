using ClosedXML.Excel;

using SYNAPSE.Mathematics;
using SYNAPSE.Mathematics.NumberTheory;
using SYNAPSE.Mathematics.NumeralSystems;

namespace SYNAPSE.Research.Exporters;

public static class PrimeExcelExporter
{
  public static void Export(int n, int minBase, int maxBase, string fileName)
  {
    if(n < 1 || n > 1_048_575)
      throw new ArgumentOutOfRangeException(nameof(n));

    if(minBase < 2 || minBase > 10)
      throw new ArgumentOutOfRangeException(nameof(minBase));

    if(maxBase < minBase || maxBase > 10)
      throw new ArgumentOutOfRangeException(nameof(maxBase));

    // HashSet für effiziente Primzahlenerkennung
    var primes = new HashSet<int>(PrimeGenerator.GetPrimes(n));

    using var workbook = new XLWorkbook();

    var ws = workbook.Worksheets.Add("Zahlenanalyse");

    int baseCount = maxBase - minBase + 1;

    // Startpositionen der Spaltengruppen
    int colBase = 3;
    int colDeviation = colBase + baseCount;
    int colDelta = colDeviation + baseCount;

    int columnCount = 2 + 3 * baseCount;

    // ========================================
    // Spaltenüberschriften
    // ========================================

    ws.Cell(1, 1).Value = "Dezimal";
    ws.Cell(1, 2).Value = "P";

    for(int i = 0; i < baseCount; i++)
    {
      int radix = minBase + i;

      ws.Cell(1, colBase + i).Value = $"B{radix}";
      ws.Cell(1, colDeviation + i).Value = $"B{radix}-A";
      ws.Cell(1, colDelta + i).Value = $"B{radix}-D";
    }

    // ========================================
    // Natürliche Zahlen von 1 bis N
    // ========================================

    for(int number = 1; number <= n; number++)
    {
      int row = number + 1;

      ws.Cell(row, 1).Value = number;

      // Primzahlen markieren
      if(primes.Contains(number))
      {
        ws.Cell(row, 2).Value = "P";

        var primeRange = ws.Range(row, 1, row, 2);

        primeRange.Style.Fill.BackgroundColor = XLColor.LightGreen;
        primeRange.Style.Font.Bold = true;
      }

      for(int i = 0; i < baseCount; i++)
      {
        int radix = minBase + i;

        int bCol = colBase + i;
        int aCol = colDeviation + i;
        int dCol = colDelta + i;

        // Numerische Darstellung der Basis
        string value = BaseConverter.ToBase(number, radix);

        // Excel unterstützt maximal 15 signifikante Stellen
        if(value.Length > 15)
          throw new InvalidOperationException(
              $"Excel precision exceeded: {number}, Basis {radix}");

        ws.Cell(row, bCol).Value = long.Parse(value);

        // Abweichung: Basiswert - Dezimalwert
        ws.Cell(row, aCol).FormulaR1C1 =
            $"RC{bCol}-RC1";

        // Delta: Aktuelle - vorherige Abweichung
        if(number > 1)
        {
          ws.Cell(row, dCol).FormulaR1C1 =
              $"RC{aCol}-R[-1]C{aCol}";
        }
      }
    }

    // ========================================
    // Allgemeine Formatierung
    // ========================================

    ws.Style.Font.FontName = "Consolas";

    ws.Range(2, 1, n + 1, columnCount)
        .Style.NumberFormat.Format = "0";

    var header = ws.Range(1, 1, 1, columnCount);

    header.Style.Font.Bold = true;
    header.Style.Font.FontColor = XLColor.White;
    header.Style.Fill.BackgroundColor = XLColor.DarkBlue;

    // Abweichungen: Orange
    var deviationHeader = ws.Range(
        1, colDeviation,
        1, colDeviation + baseCount - 1);

    deviationHeader.Style.Fill.BackgroundColor = XLColor.Orange;
    deviationHeader.Style.Font.FontColor = XLColor.Black;

    // Delta: Violett
    var deltaHeader = ws.Range(
        1, colDelta,
        1, colDelta + baseCount - 1);

    deltaHeader.Style.Fill.BackgroundColor = XLColor.Purple;
    deltaHeader.Style.Font.FontColor = XLColor.White;

    // Primzahlenspalte
    ws.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

    // Filter und fixierte Spalten
    ws.RangeUsed().SetAutoFilter();

    ws.SheetView.FreezeRows(1);
    ws.SheetView.FreezeColumns(2);

    ws.Columns(1, columnCount).AdjustToContents();
    ws.Column(2).Width = 5;

    // ========================================
    // Datei speichern
    // ========================================

    workbook.SaveAs(fileName);

    Console.WriteLine($"Zahlen:    {n:N0}");
    Console.WriteLine($"Primzahlen: {primes.Count:N0}");
    Console.WriteLine($"Basis:      {minBase} - {maxBase}");
    Console.WriteLine($"Spalten:    {columnCount}");
    Console.WriteLine($"Datei:      {Path.GetFullPath(fileName)}");
  }
}
