// Штрихкод Code39 с подписью шрифтом Windows — растром, как его рисует GoLabel через Neodynamic
// (BarCode.PrintBmpBarcode → Render2Bmp → BarcodeProfessional.GetBarcodeImage, QLabelSDK/BarCode.cs:3261,
// :1841). Код Neodynamic не переносится: кодер свой, раскладка подписи выведена по эталонам П2
// (docs/printing/p5-plan.md, «Шаг 4»).
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.Versioning;
using System.Text;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

[SupportedOSPlatform("windows")]
internal static class Code39Raster
{
    // Code39: на знак 5 полос и 4 промежутка, w — широкий элемент, n — узкий.
    private static readonly Dictionary<char, string> Patterns = new()
    {
        ['0'] = "nnnwwnwnn", ['1'] = "wnnwnnnnw", ['2'] = "nnwwnnnnw", ['3'] = "wnwwnnnnn",
        ['4'] = "nnnwwnnnw", ['5'] = "wnnwwnnnn", ['6'] = "nnwwwnnnn", ['7'] = "nnnwnnwnw",
        ['8'] = "wnnwnnwnn", ['9'] = "nnwwnnwnn", ['A'] = "wnnnnwnnw", ['B'] = "nnwnnwnnw",
        ['C'] = "wnwnnwnnn", ['D'] = "nnnnwwnnw", ['E'] = "wnnnwwnnn", ['F'] = "nnwnwwnnn",
        ['G'] = "nnnnnwwnw", ['H'] = "wnnnnwwnn", ['I'] = "nnwnnwwnn", ['J'] = "nnnnwwwnn",
        ['K'] = "wnnnnnnww", ['L'] = "nnwnnnnww", ['M'] = "wnwnnnnwn", ['N'] = "nnnnwnnww",
        ['O'] = "wnnnwnnwn", ['P'] = "nnwnwnnwn", ['Q'] = "nnnnnnwww", ['R'] = "wnnnnnwwn",
        ['S'] = "nnwnnnwwn", ['T'] = "nnnnwnwwn", ['U'] = "wwnnnnnnw", ['V'] = "nwwnnnnnw",
        ['W'] = "wwwnnnnnn", ['X'] = "nwnnwnnnw", ['Y'] = "wwnnwnnnn", ['Z'] = "nwwnwnnnn",
        ['-'] = "nwnnnnwnw", ['.'] = "wwnnnnwnn", [' '] = "nwwnnnwnn", ['*'] = "nwnnwnwnn",
        ['$'] = "nwnwnwnnn", ['/'] = "nwnwnnnwn", ['+'] = "nwnnnwnwn", ['%'] = "nnnwnwnwn",
    };

    /// <summary>Повернутый битмап штрихкода (до порога), 24 бит. Положение Q — у вызывающего.</summary>
    public static Bitmap Render(EzpxBarCode b, string data, float dpi)
    {
        if (!EzpxBarcodeDimensions.CanEdit(b))
            throw new NotSupportedException($"Штрихкод растром {b.Symbology} ({b.Direction}, {b.CaptionAlignment}) не перенесён.");
        int narrow = b.NarrowInPixel;
        int wide = b.WidthInPixel;
        string encoded = b.Symbology == BarCodeType.Code39Extended ? FullAscii(data) : data;
        string code = "*" + encoded + "*";
        var bars = new List<(int X, int Width)>();
        int x = 0;
        foreach (char c in code)
        {
            if (!Patterns.TryGetValue(c, out var pattern))
                throw new NotSupportedException($"Знак «{c}» не кодируется Code39.");
            for (int k = 0; k < 9; k++)
            {
                int w = pattern[k] == 'w' ? wide : narrow;
                if (k % 2 == 0) bars.Add((x, w));
                x += w;
            }
            x += narrow;
        }
        int width = x - narrow;
        int barsHeight = (int)Math.Ceiling(b.Height);
        if (b.CaptionAlignment == CaptionType.None)
        {
            var barsOnly = NewBitmap(barsHeight);
            using (var g = Graphics.FromImage(barsOnly)) DrawBars(g, 0);
            return Rotate(barsOnly, b.Direction);
        }

        var (family, emPoints, style) = b.CaptionFont;
        if (b.GraphicMode) (family, emPoints, style) = ("Microsoft Sans Serif", 22f * dpi / 203f, FontStyle.Regular);
        else if (b.BuiltinFont) (family, emPoints, style) = ("Microsoft Sans Serif", dpi < 350f ? 23f : 46f, FontStyle.Regular);
        float offset = b.BuiltinFont ? 1f : b.Offset;
        using var fontFamily = new FontFamily(family);
        float emPixels = emPoints * 96f / 72f;
        float lineHeight = emPixels * fontFamily.GetLineSpacing(style) / fontFamily.GetEmHeight(style);
        int height = (int)Math.Round(b.Height + offset + lineHeight, 0);
        bool top = b.CaptionAlignment is CaptionType.TopAndLeft or CaptionType.TopAndCenter
            or CaptionType.TopAndRight or CaptionType.TopAndJustify;
        using var font = new Font(fontFamily, emPixels, style, GraphicsUnit.Pixel);
        using var format = new StringFormat(StringFormat.GenericTypographic);
        float textWidth;
        using (var probe = new Bitmap(1, 1, PixelFormat.Format24bppRgb))
        {
            probe.SetResolution(96f, 96f);
            using var measure = Graphics.FromImage(probe);
            measure.TextRenderingHint = TextRenderingHint.AntiAlias;
            textWidth = measure.MeasureString(data, font, 32767, format).Width;
        }
        // В оригинале широкая подпись расширяет рамку, не меняя ширину полос.
        width = Math.Max(width, (int)Math.Ceiling(textWidth));
        var bitmap = NewBitmap(height);
        using (var g = Graphics.FromImage(bitmap))
        {
            DrawBars(g, top ? height - barsHeight : 0);
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            float textY = top ? 0f : b.Height + offset;
            float textX = b.CaptionAlignment switch
            {
                CaptionType.TopAndCenter or CaptionType.BottomAndCenter => (width - textWidth) / 2f,
                CaptionType.TopAndRight or CaptionType.BottomAndRight => width - textWidth,
                _ => 0f,
            };
            if (b.CaptionAlignment is CaptionType.TopAndJustify or CaptionType.BottomAndJustify && data.Length > 1)
            {
                // Above/BelowJustify: одиночный знак остаётся слева, остальные
                // распределяем по ширине, не растягивая сами глифы.
                format.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
                var glyphs = data.Select(c => c.ToString()).ToArray();
                var advances = glyphs.Select(c => g.MeasureString(c, font, 32767, format).Width).ToArray();
                float extra = Math.Max(0, width - advances.Sum()) / (data.Length - 1);
                float advance = 0;
                for (int i = 0; i < glyphs.Length; i++)
                {
                    g.DrawString(glyphs[i], font, Brushes.Black, advance, textY, format);
                    advance += advances[i] + extra;
                }
            }
            else g.DrawString(data, font, Brushes.Black, textX, textY, format);
        }
        return Rotate(bitmap, b.Direction);

        Bitmap NewBitmap(int h)
        {
            var result = new Bitmap(width, h, PixelFormat.Format24bppRgb);
            result.SetResolution(96f, 96f);
            return result;
        }

        void DrawBars(Graphics g, int y)
        {
            g.Clear(Color.White);
            foreach (var bar in bars)
                g.FillRectangle(Brushes.Black, bar.X, y, bar.Width, barsHeight);
        }
    }

    // Code 39 Full ASCII: управляющие, строчные и знаки сдвига кодируются парами.
    // В подписи остаётся Data, а не промежуточные символы или ограничители *.
    private static string FullAscii(string data)
    {
        var encoded = new StringBuilder(data.Length);
        foreach (char c in data)
        {
            switch (c)
            {
                case '\0': encoded.Append("%U"); break;
                case <= '\x1A': encoded.Append('$').Append((char)('A' + c - 1)); break;
                case <= '\x1F': encoded.Append('%').Append((char)('A' + c - 27)); break;
                case ' ' or '-' or '.' or (>= '0' and <= '9') or (>= 'A' and <= 'Z'): encoded.Append(c); break;
                case <= '/': encoded.Append('/').Append((char)('A' + c - '!')); break;
                case ':': encoded.Append("/Z"); break;
                case <= '?': encoded.Append('%').Append((char)('F' + c - ';')); break;
                case '@': encoded.Append("%V"); break;
                case <= '_': encoded.Append('%').Append((char)('K' + c - '[')); break;
                case '`': encoded.Append("%W"); break;
                case >= 'a' and <= 'z': encoded.Append('+').Append((char)('A' + c - 'a')); break;
                case <= '\x7F': encoded.Append('%').Append((char)('P' + c - '{')); break;
                default: throw new NotSupportedException($"Знак «{c}» не кодируется Code 39 Extended (только ASCII).");
            }
        }
        return encoded.ToString();
    }

    private static Bitmap Rotate(Bitmap bitmap, Orientation direction)
    {
        switch (direction)
        {
            case Orientation.Angle90: bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone); break;
            case Orientation.Angle180: bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone); break;
            case Orientation.Angle270: bitmap.RotateFlip(RotateFlipType.Rotate270FlipNone); break;
        }
        return bitmap;
    }

    // GoLabel BarCode.Draw / PrintBmpBarcode: поворот вокруг X/Y, не центра растра.
    public static (int X, int Y) RasterOffset(Orientation direction, Bitmap rotated) => direction switch
    {
        Orientation.Angle90 => (-rotated.Width, 0),
        Orientation.Angle180 => (-rotated.Width, -rotated.Height),
        Orientation.Angle270 => (0, -rotated.Height),
        _ => (0, 0),
    };
}
