// Энкодер CODABLOCK F — перенос алгоритма GoLabel GenCodablockF
// (QLabelSDK/GenCodablockF.cs — спецификация Codablock F / AIM BC4-1995).
// Чистый C# без лицензируемого Neodynamic SDK (в нём этой символики нет). Раскладка кодовых
// слов и рисунок строки повторяют GoLabel, чтобы картинка в редакторе совпадала с GoLabel2.
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using System.Text;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

public static class CodablockFEncoder
{
    public const int MinColumns = 4;
    public const int MaxColumns = 62;
    public const int MinRows = 2;
    public const int MaxRows = 44;

    private static readonly int[,] Code128Patterns =
    {
        { 2, 1, 2, 2, 2, 2, 0, 0 },
        { 2, 2, 2, 1, 2, 2, 0, 0 },
        { 2, 2, 2, 2, 2, 1, 0, 0 },
        { 1, 2, 1, 2, 2, 3, 0, 0 },
        { 1, 2, 1, 3, 2, 2, 0, 0 },
        { 1, 3, 1, 2, 2, 2, 0, 0 },
        { 1, 2, 2, 2, 1, 3, 0, 0 },
        { 1, 2, 2, 3, 1, 2, 0, 0 },
        { 1, 3, 2, 2, 1, 2, 0, 0 },
        { 2, 2, 1, 2, 1, 3, 0, 0 },
        { 2, 2, 1, 3, 1, 2, 0, 0 },
        { 2, 3, 1, 2, 1, 2, 0, 0 },
        { 1, 1, 2, 2, 3, 2, 0, 0 },
        { 1, 2, 2, 1, 3, 2, 0, 0 },
        { 1, 2, 2, 2, 3, 1, 0, 0 },
        { 1, 1, 3, 2, 2, 2, 0, 0 },
        { 1, 2, 3, 1, 2, 2, 0, 0 },
        { 1, 2, 3, 2, 2, 1, 0, 0 },
        { 2, 2, 3, 2, 1, 1, 0, 0 },
        { 2, 2, 1, 1, 3, 2, 0, 0 },
        { 2, 2, 1, 2, 3, 1, 0, 0 },
        { 2, 1, 3, 2, 1, 2, 0, 0 },
        { 2, 2, 3, 1, 1, 2, 0, 0 },
        { 3, 1, 2, 1, 3, 1, 0, 0 },
        { 3, 1, 1, 2, 2, 2, 0, 0 },
        { 3, 2, 1, 1, 2, 2, 0, 0 },
        { 3, 2, 1, 2, 2, 1, 0, 0 },
        { 3, 1, 2, 2, 1, 2, 0, 0 },
        { 3, 2, 2, 1, 1, 2, 0, 0 },
        { 3, 2, 2, 2, 1, 1, 0, 0 },
        { 2, 1, 2, 1, 2, 3, 0, 0 },
        { 2, 1, 2, 3, 2, 1, 0, 0 },
        { 2, 3, 2, 1, 2, 1, 0, 0 },
        { 1, 1, 1, 3, 2, 3, 0, 0 },
        { 1, 3, 1, 1, 2, 3, 0, 0 },
        { 1, 3, 1, 3, 2, 1, 0, 0 },
        { 1, 1, 2, 3, 1, 3, 0, 0 },
        { 1, 3, 2, 1, 1, 3, 0, 0 },
        { 1, 3, 2, 3, 1, 1, 0, 0 },
        { 2, 1, 1, 3, 1, 3, 0, 0 },
        { 2, 3, 1, 1, 1, 3, 0, 0 },
        { 2, 3, 1, 3, 1, 1, 0, 0 },
        { 1, 1, 2, 1, 3, 3, 0, 0 },
        { 1, 1, 2, 3, 3, 1, 0, 0 },
        { 1, 3, 2, 1, 3, 1, 0, 0 },
        { 1, 1, 3, 1, 2, 3, 0, 0 },
        { 1, 1, 3, 3, 2, 1, 0, 0 },
        { 1, 3, 3, 1, 2, 1, 0, 0 },
        { 3, 1, 3, 1, 2, 1, 0, 0 },
        { 2, 1, 1, 3, 3, 1, 0, 0 },
        { 2, 3, 1, 1, 3, 1, 0, 0 },
        { 2, 1, 3, 1, 1, 3, 0, 0 },
        { 2, 1, 3, 3, 1, 1, 0, 0 },
        { 2, 1, 3, 1, 3, 1, 0, 0 },
        { 3, 1, 1, 1, 2, 3, 0, 0 },
        { 3, 1, 1, 3, 2, 1, 0, 0 },
        { 3, 3, 1, 1, 2, 1, 0, 0 },
        { 3, 1, 2, 1, 1, 3, 0, 0 },
        { 3, 1, 2, 3, 1, 1, 0, 0 },
        { 3, 3, 2, 1, 1, 1, 0, 0 },
        { 3, 1, 4, 1, 1, 1, 0, 0 },
        { 2, 2, 1, 4, 1, 1, 0, 0 },
        { 4, 3, 1, 1, 1, 1, 0, 0 },
        { 1, 1, 1, 2, 2, 4, 0, 0 },
        { 1, 1, 1, 4, 2, 2, 0, 0 },
        { 1, 2, 1, 1, 2, 4, 0, 0 },
        { 1, 2, 1, 4, 2, 1, 0, 0 },
        { 1, 4, 1, 1, 2, 2, 0, 0 },
        { 1, 4, 1, 2, 2, 1, 0, 0 },
        { 1, 1, 2, 2, 1, 4, 0, 0 },
        { 1, 1, 2, 4, 1, 2, 0, 0 },
        { 1, 2, 2, 1, 1, 4, 0, 0 },
        { 1, 2, 2, 4, 1, 1, 0, 0 },
        { 1, 4, 2, 1, 1, 2, 0, 0 },
        { 1, 4, 2, 2, 1, 1, 0, 0 },
        { 2, 4, 1, 2, 1, 1, 0, 0 },
        { 2, 2, 1, 1, 1, 4, 0, 0 },
        { 4, 1, 3, 1, 1, 1, 0, 0 },
        { 2, 4, 1, 1, 1, 2, 0, 0 },
        { 1, 3, 4, 1, 1, 1, 0, 0 },
        { 1, 1, 1, 2, 4, 2, 0, 0 },
        { 1, 2, 1, 1, 4, 2, 0, 0 },
        { 1, 2, 1, 2, 4, 1, 0, 0 },
        { 1, 1, 4, 2, 1, 2, 0, 0 },
        { 1, 2, 4, 1, 1, 2, 0, 0 },
        { 1, 2, 4, 2, 1, 1, 0, 0 },
        { 4, 1, 1, 2, 1, 2, 0, 0 },
        { 4, 2, 1, 1, 1, 2, 0, 0 },
        { 4, 2, 1, 2, 1, 1, 0, 0 },
        { 2, 1, 2, 1, 4, 1, 0, 0 },
        { 2, 1, 4, 1, 2, 1, 0, 0 },
        { 4, 1, 2, 1, 2, 1, 0, 0 },
        { 1, 1, 1, 1, 4, 3, 0, 0 },
        { 1, 1, 1, 3, 4, 1, 0, 0 },
        { 1, 3, 1, 1, 4, 1, 0, 0 },
        { 1, 1, 4, 1, 1, 3, 0, 0 },
        { 1, 1, 4, 3, 1, 1, 0, 0 },
        { 4, 1, 1, 1, 1, 3, 0, 0 },
        { 4, 1, 1, 3, 1, 1, 0, 0 },
        { 1, 1, 3, 1, 4, 1, 0, 0 },
        { 1, 1, 4, 1, 3, 1, 0, 0 },
        { 3, 1, 1, 1, 4, 1, 0, 0 },
        { 4, 1, 1, 1, 3, 1, 0, 0 },
        { 2, 1, 1, 4, 1, 2, 0, 0 },
        { 2, 1, 1, 2, 1, 4, 0, 0 },
        { 2, 1, 1, 2, 3, 2, 0, 0 },
        { 2, 3, 3, 1, 1, 1, 2, 0 }
    };

    private enum SubsetMode
    {
        ShiftA,
        LatchA,
        ShiftB,
        LatchB,
        ShiftC,
        LatchC,
        Aorb,
        Aborc,
    }

    private enum CharMode
    {
        ModeA,
        ModeB,
        ModeC,
    }

    private sealed class LayoutResult
    {
        public int Columns;
        public int Rows;
        public int[][] SymbolRows = [];
    }

    /// <summary>Первый фрагмент до перевода строки (GetData_CodaBlockF в GoLabel).</summary>
    public static string FirstLine(string? data)
    {
        if (string.IsNullOrEmpty(data)) return "";
        int cut = data.IndexOfAny(['\r', '\n']);
        return cut >= 0 ? data.Substring(0, cut) : data;
    }

    /// <summary>
    /// Кодовые слова каждой строки символа (каждая строка начинается с 103 и набора A/B/C 98/100/99,
    /// далее rowIndicator, данные, построчная контрольная сумма mod 103 и стоп 106). Возвращает null,
    /// если строка пустая или не помещается в сетку Codablock F (44 строки × 62 кода данных).
    /// </summary>
    public static int[][]? BuildSymbolRows(string? content, int colsPerRow, int rows,
        out int columnsUsed, out int rowsUsed)
    {
        var layout = Layout(content, colsPerRow, rows);
        columnsUsed = layout?.Columns ?? 0;
        rowsUsed = layout?.Rows ?? 0;
        return layout?.SymbolRows;
    }

    /// <summary>
    /// Естественный размер растра в точках (ширина, высота) без построения битмапа — для рамки
    /// и пересчёта размера. null, если данные пустые или не помещаются в Codablock F.
    /// </summary>
    public static (int Width, int Height)? NaturalSize(string? content, int narrow, int rowHeight, int colsPerRow, int rows)
    {
        narrow = Math.Clamp(narrow, 1, 64);
        rowHeight = Math.Clamp(rowHeight, narrow, 1024);
        var layout = Layout(content, colsPerRow, rows);
        if (layout == null) return null;
        return (((layout.Columns + 2) * 11 + 35) * narrow, layout.Rows * rowHeight + narrow);
    }

    /// <summary>
    /// Растр Codablock F в точках (до поворота объекта): narrow — ширина узкого модуля (Narrow),
    /// rowHeight — высота строки (Height). null — если строку нельзя закодировать.
    /// </summary>
    [SupportedOSPlatform("windows")]
    public static Bitmap? Render(string? content, int narrow, int rowHeight, int colsPerRow, int rows)
    {
        narrow = Math.Clamp(narrow, 1, 64);
        rowHeight = Math.Clamp(rowHeight, narrow, 1024);
        var layout = Layout(content, colsPerRow, rows);
        if (layout == null) return null;
        int width = ((layout.Columns + 2) * 11 + 35) * narrow;
        int height = layout.Rows * rowHeight + narrow;
        if (width < 1 || height < 1 || width > 16384 || height > 16384) return null;

        var bmp = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        bmp.SetResolution(96f, 96f);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.White);
            using var black = new SolidBrush(Color.Black);
            int rowTop = 0;
            foreach (var rowSymbols in layout.SymbolRows)
            {
                DrawRow(g, black, rowSymbols, rowTop, narrow, rowHeight);
                rowTop += rowHeight;
            }
            g.FillRectangle(black, 0, 0, width, narrow);
            g.FillRectangle(black, 0, rowTop, width, narrow);
        }
        return bmp;
    }

    [SupportedOSPlatform("windows")]
    private static void DrawRow(Graphics g, Brush brush, int[] codes, int rowTop, int narrow, int rowHeight)
    {
        int x = 0;
        int topBarWidth = ((codes.Length - 3) * 11 + 35) * narrow - 24 * narrow;
        if (topBarWidth > 0) g.FillRectangle(brush, 11 * narrow, rowTop, topBarWidth, narrow);
        foreach (int code in codes)
        {
            for (int j = 0; j < 8; j += 2)
            {
                int bar = Code128Patterns[code, j] * narrow;
                int space = Code128Patterns[code, j + 1] * narrow;
                if (bar > 0) g.FillRectangle(brush, x, rowTop, bar, rowHeight);
                x += bar + space;
            }
        }
    }

    private static LayoutResult? Layout(string? content, int colsPerRow, int rows)
    {
        content = FirstLine(content);
        if (content.Length == 0 || content.Length > 5450) return null;
        if (colsPerRow < 1) colsPerRow = MinColumns;
        if (rows < 1) rows = MinRows;

        int length = content.Length;
        var finalMode = CharMode.ModeA;
        byte[] bytes = Encoding.ASCII.GetBytes(content);
        // Дополнительные нули в хвосте: в ветках сдвига читаются source[pos+1] и source[pos+2],
        // как у GoLabel на нулевом sentinel source[length].
        var source = new int[length + 8];
        for (int i = 0; i < length; i++) source[i] = bytes[i];

        double units = 0.0;
        var prev = SubsetMode.Aorb;
        for (int i = 0; i < length; i++)
        {
            var cur = FindSubset(source[i]);
            if (cur != prev) units++;
            units += cur == SubsetMode.Aborc ? 0.5 : 1.0;
            if (source[i] > 127) units++;
            prev = cur;
        }

        int rowsNeeded = (int)(0.5 + Math.Sqrt((units + 2.0) / 1.45));
        if (rowsNeeded < MinRows) rowsNeeded = MinRows;
        if (rowsNeeded <= rows) rowsNeeded = rows;
        if (rowsNeeded > MaxRows) rowsNeeded = MaxRows;

        int columnsNeeded = (int)(units + 2.0) / rowsNeeded;
        if (columnsNeeded < MinColumns) columnsNeeded = MinColumns;
        if (columnsNeeded <= colsPerRow) columnsNeeded = colsPerRow;
        if (columnsNeeded > MaxColumns) return null;

        var subsetSelector = new CharMode[MaxRows + 4];
        var blockmatrix = new int[MaxRows + 4, MaxColumns];
        if (!EncodeMatrix(source, length, ref rowsNeeded, ref columnsNeeded, ref subsetSelector, blockmatrix, ref finalMode))
            return null;

        long sumA = 0, sumB = 0;
        for (int i = 0; i < length; i++)
        {
            sumA += (i + 1L) * source[i];
            sumB += i * (long)source[i];
        }
        int k1 = (int)(sumA % 86);
        int k2 = (int)(sumB % 86);
        if (finalMode is CharMode.ModeA or CharMode.ModeB)
        {
            k1 += 64;
            if (k1 > 95) k1 -= 96;
            k2 += 64;
            if (k2 > 95) k2 -= 96;
        }
        blockmatrix[rowsNeeded - 1, columnsNeeded - 2] = k1;
        blockmatrix[rowsNeeded - 1, columnsNeeded - 1] = k2;

        var indicator = new int[MaxRows + 4];
        if (subsetSelector[0] == CharMode.ModeC) indicator[0] = rowsNeeded - 2;
        else
        {
            indicator[0] = rowsNeeded + 62;
            if (indicator[0] > 95) indicator[0] -= 95;
        }
        for (int i = 1; i < rowsNeeded; i++)
        {
            if (subsetSelector[i] == CharMode.ModeC) indicator[i] = i + 42;
            else if (i < 6) indicator[i] = i + 10;
            else indicator[i] = i + 20;
        }

        var rowChecksum = new int[rowsNeeded];
        var symbolRows = new int[rowsNeeded][];
        for (int i = 0; i < rowsNeeded; i++)
        {
            int sum = 103 + (subsetSelector[i] == CharMode.ModeA ? 98 : subsetSelector[i] == CharMode.ModeB ? 100 : 99) + 2 * indicator[i];
            for (int j = 0; j < columnsNeeded; j++) sum += (j + 3) * blockmatrix[i, j];
            rowChecksum[i] = sum % 103;

            var row = new int[columnsNeeded + 5];
            int p = 0;
            row[p++] = 103;
            row[p++] = subsetSelector[i] == CharMode.ModeA ? 98 : subsetSelector[i] == CharMode.ModeB ? 100 : 99;
            row[p++] = indicator[i];
            for (int j = 0; j < columnsNeeded; j++) row[p++] = blockmatrix[i, j];
            row[p++] = rowChecksum[i];
            row[p] = 106;
            symbolRows[i] = row;
        }

        return new LayoutResult { Columns = columnsNeeded, Rows = rowsNeeded, SymbolRows = symbolRows };
    }

    private static SubsetMode FindSubset(int letter)
    {
        if (letter <= 31) return SubsetMode.ShiftA;
        if (letter is >= 48 and <= 57) return SubsetMode.Aborc;
        if (letter <= 95) return SubsetMode.Aorb;
        if (letter <= 127) return SubsetMode.ShiftB;
        if (letter <= 159) return SubsetMode.ShiftA;
        if (letter <= 223) return SubsetMode.Aorb;
        return SubsetMode.ShiftB;
    }

    private static CharMode CharacterSubsetSelect(int[] source, int inputPosition)
    {
        if (source[inputPosition] >= 48 && source[inputPosition + 1] <= 57) return CharMode.ModeC;
        if (source[inputPosition] is >= 128 and <= 160) return CharMode.ModeA;
        if (source[inputPosition] is >= 0 and <= 31) return CharMode.ModeA;
        return CharMode.ModeB;
    }

    private static int A3Convert(int value)
    {
        if (value < 32) return value + 64;
        if (value is >= 32 and <= 127) return value - 32;
        if (value is >= 128 and <= 159) return value - 128 + 64;
        return value - 128 - 32;
    }

    // Дословный перенос data_encode_blockf из GenCodablockF (bGS1 у CodaBlockF всегда false).
    // Важен порядок веток и их побочные изменения colLeft/pos/consumed — не переставлять условия.
    private static bool EncodeMatrix(int[] source, int length, ref int rowsNeeded, ref int columnsNeeded,
        ref CharMode[] subsetSelector, int[,] blockmatrix, ref CharMode finalMode)
    {
        bool done = false;
        int row = 0;
        int colIndex = 0;
        int colLeft = 0;
        int pos = 0;
        CharMode mode = CharMode.ModeA;
        int iterations = 0;

        do
        {
            if (++iterations > 500000) return false;
            bool consumed = false;
            if (colIndex == 0)
            {
                colLeft = columnsNeeded;
                mode = CharacterSubsetSelect(source, pos);
                subsetSelector[row] = mode;
            }

            if (!consumed && colLeft <= 2)
            {
                switch (mode)
                {
                    case CharMode.ModeA:
                        if (FindSubset(source[pos]) == SubsetMode.Aborc)
                        {
                            blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                            colLeft--; pos++;
                            consumed = true;
                        }
                        if (FindSubset(source[pos]) == SubsetMode.ShiftB && colLeft == 1)
                        {
                            blockmatrix[row, colIndex++] = 100;
                            colLeft--;
                            consumed = true;
                        }
                        if (source[pos] >= 244 && !consumed)
                        {
                            blockmatrix[row, colIndex++] = 100;
                            colLeft--;
                            if (colLeft == 1) { blockmatrix[row, colIndex++] = 101; colLeft--; }
                            consumed = true;
                        }
                        if (source[pos] >= 128 && !consumed && colLeft == 1)
                        {
                            blockmatrix[row, colIndex++] = 100;
                            colLeft--;
                            consumed = true;
                        }
                        break;
                    case CharMode.ModeB:
                        if (FindSubset(source[pos]) == SubsetMode.Aborc)
                        {
                            blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                            colLeft--; pos++;
                            consumed = true;
                        }
                        if (FindSubset(source[pos]) == SubsetMode.ShiftA && colLeft == 1)
                        {
                            blockmatrix[row, colIndex++] = 101;
                            colLeft--;
                            consumed = true;
                        }
                        if (source[pos] is >= 128 and <= 159 && !consumed)
                        {
                            blockmatrix[row, colIndex++] = 101;
                            colLeft--;
                            if (colLeft == 1) { blockmatrix[row, colIndex++] = 100; colLeft--; }
                            consumed = true;
                        }
                        if (source[pos] >= 160 && !consumed && colLeft == 1)
                        {
                            blockmatrix[row, colIndex++] = 101;
                            colLeft--;
                            consumed = true;
                        }
                        break;
                    case CharMode.ModeC:
                        if (FindSubset(source[pos]) != SubsetMode.Aborc && colLeft == 1)
                        {
                            blockmatrix[row, colIndex++] = 101;
                            colLeft--;
                            consumed = true;
                        }
                        if (FindSubset(source[pos]) == SubsetMode.Aborc && FindSubset(source[pos + 1]) != SubsetMode.Aborc && colLeft == 1)
                        {
                            blockmatrix[row, colIndex++] = 101;
                            colLeft--;
                            consumed = true;
                        }
                        if (source[pos] >= 128)
                        {
                            blockmatrix[row, colIndex++] = 101;
                            colLeft--;
                            if (colLeft == 1) { blockmatrix[row, colIndex++] = 100; colLeft--; }
                        }
                        break;
                }
            }

            if (!consumed && (FindSubset(source[pos]) == SubsetMode.Aorb || FindSubset(source[pos]) == SubsetMode.ShiftA) && mode == CharMode.ModeA)
            {
                if (source[pos] >= 128) { blockmatrix[row, colIndex++] = 101; colLeft--; }
                blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                colLeft--; pos++;
                consumed = true;
            }
            if (!consumed && (FindSubset(source[pos]) == SubsetMode.Aorb || FindSubset(source[pos]) == SubsetMode.ShiftB) && mode == CharMode.ModeB)
            {
                if (source[pos] >= 128) { blockmatrix[row, colIndex++] = 100; colLeft--; }
                blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                colLeft--; pos++;
                consumed = true;
            }
            if (!consumed && FindSubset(source[pos]) == SubsetMode.Aborc && FindSubset(source[pos + 1]) == SubsetMode.Aborc && mode == CharMode.ModeC)
            {
                blockmatrix[row, colIndex++] = (source[pos] - 48) * 10 + (source[pos + 1] - 48);
                colLeft--; pos += 2;
                consumed = true;
            }
            if (!consumed && (mode is CharMode.ModeA or CharMode.ModeB) && FindSubset(source[pos]) == SubsetMode.Aborc)
            {
                int num5 = 0, steps = 0;
                do
                {
                    num5++;
                    steps++;
                } while (FindSubset(source[pos + steps]) == SubsetMode.Aborc);
                num5--;
                if (num5 >= 4)
                {
                    if (num5 % 2 == 1)
                    {
                        blockmatrix[row, colIndex++] = 99; colLeft--;
                        blockmatrix[row, colIndex++] = (source[pos] - 48) * 10 + (source[pos + 1] - 48);
                        colLeft--; pos += 2;
                        mode = CharMode.ModeC;
                    }
                    else
                    {
                        blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                        colLeft--; pos++;
                    }
                    consumed = true;
                }
                else
                {
                    blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                    colLeft--; pos++;
                    consumed = true;
                }
            }
            if (!consumed && mode == CharMode.ModeB && FindSubset(source[pos]) == SubsetMode.ShiftA)
            {
                if (source[pos + 1] is >= 96 and <= 127)
                {
                    blockmatrix[row, colIndex++] = 98; colLeft--;
                    if (source[pos] >= 128) { blockmatrix[row, colIndex++] = 100; colLeft--; }
                    blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                    colLeft--; pos++;
                }
                else
                {
                    blockmatrix[row, colIndex++] = 101; colLeft--;
                    if (source[pos] >= 128) { blockmatrix[row, colIndex++] = 100; colLeft--; }
                    blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                    colLeft--; pos++;
                    mode = CharMode.ModeA;
                }
                consumed = true;
            }
            if (!consumed && mode == CharMode.ModeA && FindSubset(source[pos]) == SubsetMode.ShiftB)
            {
                if (FindSubset(source[pos + 1]) == SubsetMode.ShiftA && FindSubset(source[pos + 2]) == SubsetMode.ShiftB)
                {
                    blockmatrix[row, colIndex++] = 98; colLeft--;
                    if (source[pos] >= 128) { blockmatrix[row, colIndex++] = 101; colLeft--; }
                    blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                    colLeft--; pos++;
                }
                else
                {
                    blockmatrix[row, colIndex++] = 100; colLeft--;
                    if (source[pos] >= 128) { blockmatrix[row, colIndex++] = 101; colLeft--; }
                    blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                    colLeft--; pos++;
                    mode = CharMode.ModeB;
                }
                consumed = true;
            }
            if (!consumed && mode == CharMode.ModeC && (FindSubset(source[pos]) != SubsetMode.Aborc || FindSubset(source[pos + 1]) != SubsetMode.Aborc))
            {
                if (FindSubset(source[pos]) == SubsetMode.ShiftA)
                {
                    blockmatrix[row, colIndex++] = 101; colLeft--;
                    if (source[pos] >= 128) { blockmatrix[row, colIndex++] = 101; colLeft--; }
                    blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                    colLeft--; pos++;
                    mode = CharMode.ModeA;
                }
                else
                {
                    blockmatrix[row, colIndex++] = 100; colLeft--;
                    if (source[pos] >= 128) { blockmatrix[row, colIndex++] = 100; colLeft--; }
                    blockmatrix[row, colIndex++] = A3Convert(source[pos]);
                    colLeft--; pos++;
                    mode = CharMode.ModeB;
                }
                consumed = true;
            }

            if (pos == length)
            {
                if (colLeft == 1)
                {
                    if (mode == CharMode.ModeA) { blockmatrix[row, colIndex] = 100; mode = CharMode.ModeB; }
                    else { blockmatrix[row, colIndex] = 101; mode = CharMode.ModeA; }
                    colIndex++;
                    colLeft--;
                }
                if (colLeft == 0)
                {
                    colIndex = 0;
                    colLeft = columnsNeeded;
                    row++;
                    subsetSelector[row] = CharMode.ModeA;
                    mode = CharMode.ModeA;
                }
                if (colLeft > 2)
                {
                    do
                    {
                        if (mode == CharMode.ModeA) { blockmatrix[row, colIndex] = 100; mode = CharMode.ModeB; }
                        else { blockmatrix[row, colIndex] = 101; mode = CharMode.ModeA; }
                        colIndex++;
                        colLeft--;
                    } while (colLeft > 2);
                }
                done = true;
                finalMode = mode;
            }
            else if (colLeft <= 0)
            {
                colIndex = 0;
                row++;
                if (row > MaxRows - 1) return false;
            }
        } while (!done);

        if (row == 0)
        {
            for (int c = colIndex; c < columnsNeeded; c++)
            {
                if (mode == CharMode.ModeA) { blockmatrix[0, c] = 100; mode = CharMode.ModeB; }
                else { blockmatrix[0, c] = 101; mode = CharMode.ModeA; }
            }
            row++;
            subsetSelector[row] = CharMode.ModeA;
            mode = CharMode.ModeA;
            for (int c = 0; c <= columnsNeeded - 2; c++)
            {
                if (mode == CharMode.ModeA) { blockmatrix[row, c] = 100; mode = CharMode.ModeB; }
                else { blockmatrix[row, c] = 101; mode = CharMode.ModeA; }
            }
        }
        rowsNeeded = row + 1;
        return true;
    }
}
