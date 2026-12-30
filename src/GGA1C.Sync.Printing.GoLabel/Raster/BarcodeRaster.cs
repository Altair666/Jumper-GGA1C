using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.Versioning;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

/// <summary>Одинаковая геометрия полос для PNG холста и настоящего Q-блока принтера.</summary>
[SupportedOSPlatform("windows")]
internal static class BarcodeRaster
{
    public static Bitmap Render(EzpxBarCode b, string data, float dpi, float renderScale = 1f)
    {
        if (!Enum.IsDefined(b.Direction) || !Enum.IsDefined(b.CaptionAlignment) || !float.IsFinite(b.Height) || b.Height <= 0)
            throw EzpxBarcodeData.Invalid(b.Symbology);
        var pattern = BarcodeEncoder.Encode(b, data);
        bool retail = EzpxBarcodeData.IsRetail(b.Symbology);
        var alignment = b.CaptionAlignment;
        bool postal = b.Symbology is BarCodeType.PostNet or BarCodeType.Planet;
        if (postal && IsTop(alignment)) alignment -= 1;
        bool top = IsTop(alignment);
        bool caption = alignment != CaptionType.None && b.Symbology != BarCodeType.FIM;
        float dotPerMm = Math.Max(1f, (int)(dpi / 25f));
        float height = b.Symbology == BarCodeType.FIM ? 15 * dotPerMm * pattern.Narrow : b.Height;
        if (!float.IsFinite(height) || height > 32767) throw EzpxBarcodeData.Invalid(b.Symbology);
        int guard = retail && b.CustomizeGuardBar ? Math.Max(0, (int)Math.Ceiling(b.GuardBarHeight)) : 0;
        float guardCut = retail && caption && !top && !b.CustomizeGuardBar
            ? pattern.Narrow < 3 ? dotPerMm : pattern.Narrow < 4 ? 1.5f * dotPerMm : 12f : 0;
        float normalHeight = Math.Max(1, height - guardCut);
        int barsHeight = (int)Math.Ceiling(height);
        int blockHeight = checked(barsHeight + guard + 2 * pattern.BearerThickness);
        if (!caption)
            return Draw(pattern.Width, blockHeight, (g, _) => DrawBars(g, 0, 0));

        var (family, points, style) = CaptionFont(b, dpi, retail, postal);
        float offset = b.BuiltinFont ? 1f : b.Offset;
        if (!float.IsFinite(offset) || !float.IsFinite(points) || points <= 0 || points > 720)
            throw EzpxBarcodeData.Invalid(b.Symbology);
        using var fontFamily = new FontFamily(family);
        float emPixels = points * 96f / 72f;
        float lineHeight = emPixels * fontFamily.GetLineSpacing(style) / fontFamily.GetEmHeight(style);
        using var font = new Font(fontFamily, emPixels, style, GraphicsUnit.Pixel);
        using var format = new StringFormat(StringFormat.GenericTypographic);
        using var probe = new Bitmap(1, 1, PixelFormat.Format24bppRgb);
        probe.SetResolution(96f, 96f);
        using var measure = Graphics.FromImage(probe);
        measure.TextRenderingHint = TextRenderingHint.AntiAlias;
        float textWidth = measure.MeasureString(pattern.Caption, font, 32767, format).Width;
        var isbtCaption = !b.BuiltinFont || alignment is CaptionType.BottomAndLeft or CaptionType.TopAndLeft ? pattern.IsbtCaption : null;
        float isbtBody = 0, isbtFlags = 0, isbtCheck = 0;
        if (isbtCaption is { } isbt)
        {
            isbtBody = measure.MeasureString(isbt.Text, font, 32767, format).Width;
            isbtFlags = Math.Max(lineHeight / 2f, measure.MeasureString(isbt.Flags, font, 32767, format).Width);
            isbtCheck = Math.Max(lineHeight, measure.MeasureString(isbt.Check, font, 32767, format).Width + 4);
            textWidth = isbtBody + isbtFlags + isbtCheck;
        }
        int width = retail ? pattern.Width : Math.Max(pattern.Width, (int)Math.Ceiling(textWidth));
        float textBelow = normalHeight + pattern.BearerThickness * 2 + offset;
        float calculatedHeight = top
            ? height + guard + 2 * pattern.BearerThickness + offset + lineHeight
            : Math.Max(height + guard + 2 * pattern.BearerThickness, textBelow + lineHeight);
        if (calculatedHeight > 32767 || calculatedHeight < 1) throw EzpxBarcodeData.Invalid(b.Symbology);
        int bitmapHeight = Math.Max(blockHeight, (int)Math.Round(calculatedHeight));
        return Draw(width, bitmapHeight, (g, h) =>
        {
            int barsY = top ? h - blockHeight : 0;
            int supplementTop = pattern.SupplementCaption.Length == 0 ? 0
                : Math.Clamp((int)Math.Ceiling(lineHeight), 0, Math.Max(0, (int)normalHeight - 1));
            DrawBars(g, barsY, supplementTop);
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            float textY = top ? 0f : Math.Max(0, textBelow);
            if (retail)
            {
                foreach (var (text, center) in pattern.CaptionSegments) DrawCentered(text, center, textY);
                if (pattern.SupplementCaption.Length > 0) DrawCentered(pattern.SupplementCaption, pattern.SupplementX, barsY);
            }
            else if (isbtCaption is { } isbtText)
            {
                float left = alignment is CaptionType.TopAndCenter or CaptionType.BottomAndCenter ? (width - textWidth) / 2f : 0f;
                g.DrawString(isbtText.Text, font, Brushes.Black, left, textY, format);
                var saved = g.Save();
                g.TranslateTransform(left + isbtBody + isbtFlags / 2f, textY + lineHeight / 2f);
                g.RotateTransform(90);
                float flagWidth = g.MeasureString(isbtText.Flags, font, 32767, format).Width;
                g.DrawString(isbtText.Flags, font, Brushes.Black, -flagWidth / 2f, -lineHeight / 2f, format);
                g.Restore(saved);
                float checkLeft = left + isbtBody + isbtFlags;
                float stroke = b.BuiltinFont ? 1f : Math.Clamp(b.BoxThickness, 1, Math.Max(1f, Math.Min(isbtCheck, lineHeight) / 3f));
                using var pen = new Pen(Color.Black, stroke) { Alignment = PenAlignment.Inset };
                g.DrawRectangle(pen, checkLeft, textY, isbtCheck - 1, lineHeight - 1);
                float checkWidth = g.MeasureString(isbtText.Check, font, 32767, format).Width;
                g.DrawString(isbtText.Check, font, Brushes.Black, checkLeft + (isbtCheck - checkWidth) / 2f, textY, format);
            }
            else if (alignment is CaptionType.TopAndJustify or CaptionType.BottomAndJustify && pattern.Caption.Length > 1)
            {
                format.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
                var glyphs = pattern.Caption.Select(c => c.ToString()).ToArray();
                var advances = glyphs.Select(c => g.MeasureString(c, font, 32767, format).Width).ToArray();
                float extra = Math.Max(0, width - advances.Sum()) / (glyphs.Length - 1);
                float advance = 0;
                for (int i = 0; i < glyphs.Length; i++)
                {
                    g.DrawString(glyphs[i], font, Brushes.Black, advance, textY, format);
                    advance += advances[i] + extra;
                }
            }
            else
            {
                float textX = alignment switch
                {
                    CaptionType.TopAndCenter or CaptionType.BottomAndCenter => (width - textWidth) / 2f,
                    CaptionType.TopAndRight or CaptionType.BottomAndRight => width - textWidth,
                    _ => 0f,
                };
                g.DrawString(pattern.Caption, font, Brushes.Black, textX, textY, format);
            }

            void DrawCentered(string text, int center, float y)
            {
                float w = g.MeasureString(text, font, 32767, format).Width;
                g.DrawString(text, font, Brushes.Black, Math.Clamp(center - w / 2f, 0, Math.Max(0, width - w)), y, format);
            }
        });

        Bitmap Draw(int w, int h, Action<Graphics, int> paint)
        {
            if (w is <= 0 or > 32767 || h is <= 0 or > 32767 || (long)w * h > 32_000_000)
                throw EzpxBarcodeData.Invalid(b.Symbology);
            // Целочисленный масштаб только для оконного предпросмотра (renderScale = -1 — авто):
            // полосы рисуются кратными целыми прямоугольниками, а текст — сглаженными глифами высокого
            // разрешения; браузер затем плавно уменьшает картинку. Печать/канва зовут со scale=1.
            float scale = renderScale == 1f ? 1f : EffectiveScale(w, h, renderScale);
            int bw = (int)Math.Round(w * scale), bh = (int)Math.Round(h * scale);
            var bitmap = new Bitmap(bw, bh, PixelFormat.Format24bppRgb);
            try
            {
                bitmap.SetResolution(96f, 96f);
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);
                    if (scale != 1f)
                    {
                        g.SmoothingMode = SmoothingMode.None;
                        g.ScaleTransform(scale, scale);
                    }
                    paint(g, h);
                }
                switch (Angle(b.Direction))
                {
                    case Orientation.Angle90: bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone); break;
                    case Orientation.Angle180: bitmap.RotateFlip(RotateFlipType.Rotate180FlipNone); break;
                    case Orientation.Angle270: bitmap.RotateFlip(RotateFlipType.Rotate270FlipNone); break;
                }
                return bitmap;
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
        }

        void DrawBars(Graphics g, int y, int supplementTop)
        {
            int board = pattern.BearerThickness;
            foreach (var bar in pattern.Bars)
            {
                int start = y + board;
                int bottom = start + (int)Math.Ceiling(normalHeight);
                switch (bar.Height)
                {
                    case BarHeight.Short: start += barsHeight - Math.Max(1, barsHeight / 3); break;
                    case BarHeight.Guard: bottom = start + barsHeight + guard; break;
                    case BarHeight.Supplement: start += supplementTop; bottom = y + board + barsHeight; break;
                }
                g.FillRectangle(Brushes.Black, bar.X, start, bar.Width, bottom - start);
            }
            if (board == 0) return;
            g.FillRectangle(Brushes.Black, 0, y, pattern.Width, board);
            g.FillRectangle(Brushes.Black, 0, y + board + barsHeight, pattern.Width, board);
            if (pattern.BearerFrame)
            {
                g.FillRectangle(Brushes.Black, 0, y + board, board, barsHeight);
                g.FillRectangle(Brushes.Black, pattern.Width - board, y + board, board, barsHeight);
            }
        }
    }

    private static float EffectiveScale(int w, int h, float requested)
    {
        float target = requested < 0f
            ? w > 1200 ? 2f : Math.Clamp((int)Math.Floor(1200.0 / Math.Max(w, h)), 3f, 16f)
            : Math.Clamp(requested, 1f, 16f);
        // Ограничение объёма памяти/размера: при переполнении уменьшаем множитель до целого валидного.
        while (target > 1f && (w * target > 12000 || h * target > 12000 || (double)(w * target) * (h * target) > 24_000_000))
            target = target > 2f ? (float)Math.Floor(target) - 1f : 1f;
        return target;
    }

    private static (string Family, float Points, FontStyle Style) CaptionFont(EzpxBarCode b, float dpi, bool retail, bool postal)
    {
        if (b.GraphicMode)
        {
            bool ean = b.Symbology is >= BarCodeType.EAN8 and <= BarCodeType.EAN13Add5 or BarCodeType.EAN13P7 or BarCodeType.EAN128;
            return ("Microsoft Sans Serif", (ean ? 18f : 22f) * dpi / 203f, FontStyle.Regular);
        }
        if (!b.BuiltinFont) return b.CaptionFont;
        if (b.Symbology == BarCodeType.EAN128)
            return ("Microsoft Sans Serif", b.SetBuiltinFontSize ? b.CaptionFont.Size : dpi < 250f ? 22f : dpi < 350f ? 31f : 62f, FontStyle.Regular);
        if (b.Symbology == BarCodeType.ISBT)
            return ("Microsoft Sans Serif", b.SetBuiltinFontSize && b.CaptionAlignment is CaptionType.BottomAndLeft or CaptionType.TopAndLeft
                ? b.CaptionFont.Size : 9f * Math.Max(1f, b.Narrow), FontStyle.Regular);
        float points = retail ? b.Narrow < 3f ? 9f : b.Narrow < 4f ? 18f : 24f : postal ? 21.5f : dpi < 350f ? 23f : 46f;
        return ("Microsoft Sans Serif", points, FontStyle.Regular);
    }

    private static bool IsTop(CaptionType type) => type is CaptionType.TopAndLeft or CaptionType.TopAndCenter
        or CaptionType.TopAndRight or CaptionType.TopAndJustify;

    private static Orientation Angle(Orientation direction) => (Orientation)((int)direction % 4);

    // GoLabel BarCode.Draw / PrintBmpBarcode: поворот вокруг X/Y, не центра растра.
    public static (int X, int Y) RasterOffset(Orientation direction, Bitmap rotated) => Angle(direction) switch
    {
        Orientation.Angle90 => (-rotated.Width, 0),
        Orientation.Angle180 => (-rotated.Width, -rotated.Height),
        Orientation.Angle270 => (0, -rotated.Height),
        _ => (0, 0),
    };
}
