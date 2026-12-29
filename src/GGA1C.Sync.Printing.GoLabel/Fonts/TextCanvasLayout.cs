using System.Drawing;
using System.Runtime.Versioning;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Fonts;

/// <summary>
/// Метрики экранного блока «Текста» принтера для канвы редактора (1.0.39).
/// Числа повторяют рендер GoLabel (QLabelSDK/Text.cs):
/// <c>g.TranslateTransform(anchorX, anchorY) → g.RotateTransform(angle) → g.ScaleTransform(sx, sy)
/// → g.DrawString(data, font, brush, 0, 0, sFormat)</c>, где для TrueType <c>sx = FontWidth/FontHeight</c>,
/// <c>sy = 1</c>, а для встроенного шрифта <c>sx = FontWidth</c>, <c>sy = FontHeight</c> (множители растра IBfonts).
/// Em, Baseline0, LineStep — в локальных (до ScaleTransform) единицах <c>font-size</c>:
/// базовая линия первой строки на <c>Baseline0</c>, последующие — через <c>LineStep</c> (Font.Height).
/// WorldWidth/WorldHeight — <c>size.Width/size.Height</c> в точках холста (уже с горизонтальным
/// масштабом TrueType / обоими множителями встроенного), как в GoLabel <c>SetRectangle</c>.
/// </summary>
public readonly record struct TextCanvasMetrics(
    float Em, float Baseline0, float LineStep, float ScaleX, float ScaleY, float WorldWidth, float WorldHeight);

public static class TextCanvasLayout
{
    /// <summary>Углы 0/90/180/270 (не вертикальные по символам), не блок и встроенный или TrueType шрифт.</summary>
    public static bool IsSupported(EzpxText text) =>
        (text.FontType == FontSource.TrueType_Font || text.FontType == FontSource.BuiltIn_Bitmap_Font)
        && !text.UseBlock
        && text.Direction is Orientation.Angle0 or Orientation.Angle90 or Orientation.Angle180 or Orientation.Angle270;

    /// <summary>Строки блока: нормализация CRLF и срезание хвостовых пустых строк, как в GoLabel DrawString.</summary>
    public static string[] LinesOf(string? data)
    {
        var lines = (data ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        int n = lines.Length;
        while (n > 1 && lines[n - 1].Length == 0) n--;
        var result = new string[n];
        Array.Copy(lines, result, n);
        return result;
    }

    /// <summary>Замер метрик экранного шрифта в Windows; если шрифт недоступен — null (канва рисует запасной вариант).</summary>
    [SupportedOSPlatform("windows")]
    public static TextCanvasMetrics? Measure(EzpxText text, float dpi, string? data = null)
    {
        if (!OperatingSystem.IsWindows() || !IsSupported(text)) return null;
        try
        {
            return MeasureCore(text, dpi, data);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or System.Runtime.InteropServices.ExternalException)
        {
            return null;
        }
    }

    [SupportedOSPlatform("windows")]
    private static TextCanvasMetrics MeasureCore(EzpxText text, float dpi, string? data)
    {
        Font font;
        float sx, sy, em;
        FontStyle style;
        if (text.FontType == FontSource.TrueType_Font)
        {
            style = (text.Bold ? FontStyle.Bold : 0) | (text.Italic ? FontStyle.Italic : 0)
                | (text.Underline ? FontStyle.Underline : 0) | (text.Strikeout ? FontStyle.Strikeout : 0);
            em = Math.Max(1f, (float)Math.Round(dpi / 72f * text.FontHeight, 0));
            string family = string.IsNullOrWhiteSpace(text.FontFamily) ? "Arial" : text.FontFamily;
            font = new Font(family, em, style, GraphicsUnit.Pixel);
            sx = text.FontHeight > 0 ? text.FontWidth / text.FontHeight : 1f;
            sy = 1f;
        }
        else
        {
            var (family, pixels) = BuiltInScreenFonts.ScreenFont(text.FontId, dpi);
            style = FontStyle.Regular;
            font = new Font(family, pixels, style, GraphicsUnit.Pixel);
            em = font.Size;
            sx = text.FontWidth > 0 ? text.FontWidth : 1f;
            sy = text.FontHeight > 0 ? text.FontHeight : 1f;
        }

        using (font)
        {
            var ff = font.FontFamily;
            float ascent = ff.GetCellAscent(style) * font.Size / ff.GetEmHeight(style);
            float lsp = font.Height;
            var lines = LinesOf(data ?? text.Data);
            string joined = string.Join("\r\n", lines);
            float wLocal;
            using (var bmp = new Bitmap(1, 1, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            using (var g = Graphics.FromImage(bmp))
            using (var fmt = new StringFormat(StringFormat.GenericTypographic) { FormatFlags = StringFormatFlags.MeasureTrailingSpaces })
            {
                wLocal = g.MeasureString(joined, font, 32767, fmt).Width;
            }
            if (!float.IsFinite(wLocal) || wLocal <= 0) wLocal = font.Size;
            // CalculateObjectSize: size.Width *= fontWidth/fontHeight; у встроенного шрифта высота тоже масштабируется.
            float worldW = wLocal * sx;
            float worldH = text.FontType == FontSource.TrueType_Font ? lsp * lines.Length : lsp * sy * lines.Length;
            return new TextCanvasMetrics(em, ascent, lsp, sx, sy, worldW, worldH);
        }
    }

    /// <summary>
    /// Рамка BoundRect по формулам GoLabel <c>Text.SetRectangle()</c> (не bUseBlock) от точки привязки
    /// и размера текста <paramref name="worldWidth"/>×<paramref name="worldHeight"/> (size.Width × size.Height).
    /// </summary>
    public static RectF FrameRect(float anchorX, float anchorY, float worldWidth, float worldHeight,
        TextAlignment align, Orientation direction)
    {
        float w = Math.Max(1f, worldWidth), h = Math.Max(1f, worldHeight);
        bool c = align == TextAlignment.Center, r = align == TextAlignment.Right;
        return direction switch
        {
            Orientation.Angle0 => new RectF(r ? anchorX - w : c ? anchorX - w / 2f : anchorX, anchorY, w, h),
            Orientation.Angle90 => new RectF(anchorX - h, r ? anchorY - w : c ? anchorY - w / 2f : anchorY, h, w),
            Orientation.Angle180 => new RectF(r ? anchorX : c ? anchorX - w / 2f : anchorX - w, anchorY - h, w, h),
            Orientation.Angle270 => new RectF(anchorX, r ? anchorY : c ? anchorY - w / 2f : anchorY - w, h, w),
            _ => new RectF(anchorX, anchorY, w, h),
        };
    }

    /// <summary>
    /// Размер текста (size.Width × size.Height) после правки, для пересчёта BoundRect и центра поворота:
    /// свежий замер при доступном шрифте, иначе прежний размер рамки, приведённый к осям текста.
    /// </summary>
    public static (float Width, float Height) TextSize(EzpxText text, float dpi, float fallbackBoundW, float fallbackBoundH)
    {
        if (OperatingSystem.IsWindows() && Measure(text, dpi) is { } m && m.WorldWidth > 0 && m.WorldHeight > 0)
        {
            return (m.WorldWidth, m.WorldHeight);
        }
        bool odd = text.Direction is Orientation.Angle90 or Orientation.Angle270;
        return odd ? (fallbackBoundH, fallbackBoundW) : (fallbackBoundW, fallbackBoundH);
    }

    /// <summary>Обновить <c>BoundRect</c> объекта в модели и XML по текущему якорю, углу и выравниванию.</summary>
    public static void SyncBoundRect(EzpxText text, float dpi, bool writeXml = true)
    {
        var cur = text.BoundRect;
        var (w, h) = TextSize(text, dpi, cur.Width, cur.Height);
        var rect = FrameRect(text.X, text.Y, w, h, text.TextAlign, text.Direction);
        text.BoundRect = rect;
        if (writeXml && text.Element is { } e)
        {
            ShapePositionXml.SetBoundRectField(e, "X", rect.X);
            ShapePositionXml.SetBoundRectField(e, "Y", rect.Y);
            ShapePositionXml.SetBoundRectSize(e, rect.Width, rect.Height);
        }
    }

    /// <summary>Массив из 5 чисел [em, base0, lineStep, scaleX, scaleY] для передачи на канву.</summary>
    public static float[] ToPreviewArray(TextCanvasMetrics m) =>
        [m.Em, m.Baseline0, m.LineStep, m.ScaleX, m.ScaleY];
}
