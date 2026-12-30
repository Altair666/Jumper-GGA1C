// Превью макета для веб-редактора (П12.1): все объекты шаблона на одном битовом поле
// размером в наклейку. Растровые объекты (текст Windows, текстовые поля, штрихкоды-картинки,
// картинки, эллипсы) рисуются тем же кодом, что и печать — RasterShapeBitmaps, поэтому они
// на превью выглядят ровно так, как уйдут на принтер. Объекты-команды (текст шрифтом
// принтера, штрихкод командой, рамки, линии) принтер рисует сам — на превью их рисует GDI
// по тем же координатам, как предпросмотр самого GoLabel: положение точное, начертание близкое.
//
// Порядок отрисовки — как в задании (EzplJob.PrintNormalCommandEZPL): с конца списка, то есть
// первый объект списка ложится последним и перекрывает остальные. Переменные и счётчики не
// подставляются (решение пользователя 2026-10-29): редактор показывает макет с их кодами.
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using System.Text.RegularExpressions;
using System.Xml;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Raster;

namespace GGA1C.Sync.Printing.GoLabel.Preview;

[SupportedOSPlatform("windows")]
public static class LabelPreview
{
    private static readonly Color Paper = Color.White;
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(HatchStyle, bool), string> HatchTiles = new();

    public static string HatchTile(string style, bool blackBackground)
    {
        var hatch = Enum.Parse<HatchStyle>(style);
        return HatchTiles.GetOrAdd((hatch, blackBackground), static key =>
            Convert.ToBase64String(BuildHatchTile(key.Item1, key.Item2)));
    }

    private static byte[] BuildHatchTile(HatchStyle style, bool blackBackground)
    {
        using var tile = new Bitmap(8, 8, PixelFormat.Format24bppRgb);
        using (var graphics = Graphics.FromImage(tile))
        using (var brush = new HatchBrush(style, Color.Black, blackBackground ? Color.Black : Color.White))
            graphics.FillRectangle(brush, 0, 0, 8, 8);
        using var stream = new MemoryStream();
        tile.Save(stream, ImageFormat.Png);
        return stream.ToArray();
    }

    /// <summary>Векторный контур канвы и нативная плитка заливки (8×8 точек GDI+).
    /// Путь печати по-прежнему рисует полный растр через EllipseBitmap.</summary>
    public static (float StrokeDots, bool DrawStroke, float[] Dashes, byte[]? HatchPng) ReadEllipsePaint(EzpxRasterShape shape)
    {
        var e = shape.Element!;
        float stroke = XmlConvert.ToSingle(e.Element("Stroke")?.Value ?? EzpxFigureProperties.DefaultStroke);
        bool outline = (string?)e.Attribute("bStroke") is not { } s || XmlConvert.ToBoolean(s);
        var dash = Enum.Parse<DashStyle>(e.Element("DashStyle")?.Value ?? "Solid");
        float[] dashes = EzpxFigureProperties.DashPattern(dash);
        if ((string?)e.Attribute("bFill") is { } f && !XmlConvert.ToBoolean(f))
            return (stroke, outline, dashes, null);

        var style = Enum.Parse<HatchStyle>((string?)e.Attribute("Style") ?? "Cross");
        uint background = e.Element("iBackground_color") is { } bg ? XmlConvert.ToUInt32(bg.Value) : uint.MaxValue;
        return (stroke, outline, dashes, BuildHatchTile(style, background == 0));
    }

    public static Bitmap Render(EzpxTemplate template)
    {
        var setup = template.Setup;
        int width = Math.Max(1, setup.WidthInPixel);
        int height = Math.Max(1, setup.HeightInPixel);

        var canvas = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(canvas))
        {
            g.Clear(Paper);
            g.SmoothingMode = SmoothingMode.None;

            var shapes = template.Label.Shapes;
            for (int k = shapes.Count - 1; k >= 0; k--)
            {
                DrawShape(g, shapes[k], setup.Dpi);
            }
        }
        return canvas;
    }

    /// <summary>
    /// Растр одного объекта тем же кодом, что печать — для веб-редактора: растровые объекты
    /// (текст Windows, текстовые поля, логотипы, штрихкоды-картинки, эллипсы) вставляются в
    /// векторную канву картинками. Векторные (текст принтера, рамки, линии) — null: их рисует
    /// браузер (текст принтера возвращается только при includePrinterText: true — превью окна текста).
    /// Растровые размеры — в точках принтера.
    /// </summary>
    public static (byte[] Png, int WidthDots, int HeightDots, double OffsetXDots, double OffsetYDots, Size SourceSize)? RenderShapePng(EzpxShape shape, float dpi, EzpxTemplate? template = null, IReadOnlyList<object?>? record = null, string? resolvedData = null, bool usePrintingPipeline = false, bool includePrinterText = false, float barcodeRenderScale = 1f, bool transparentWhite = true)
    {
        string data = resolvedData ?? PreviewData(shape);
        if (resolvedData == null && usePrintingPipeline && template != null && shape is EzpxGraphic pipelineText)
        {
            try
            {
                var job = new EzplJob(template, new PrintValues());
                data = job.PreviewComposedBarcode(pipelineText, record) ?? data;
            }
            catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException or ArgumentException or FormatException or OverflowException)
            {
                // Для диалога текста ошибку конвейера возвращает сервис до отрисовки.
            }
        }
        bool compose = shape is EzpxBarCode { ItemInfoCount: > 0 }
            || shape is EzpxRasterShape r2d && TwoDBarcode.IsTwoD(r2d.TypeName)
                && (r2d.ItemInfoCount > 0 || r2d.Data.Contains('^'));
        if (template != null && compose && shape is EzpxGraphic composed)
        {
            try
            {
                var resolved = new EzplJob(template, new PrintValues()).PreviewComposedBarcode(composed, record);
                if (resolved == null) return null;
                data = resolved;
            }
            catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException or ArgumentException or FormatException or OverflowException)
            {
                return null;
            }
        }

        Bitmap? bitmap;
        double offsetX = 0, offsetY = 0;
        Size sourceSize = default;
        switch (shape)
        {
            case EzpxText printerText when includePrinterText:
                bitmap = PrinterTextBitmap(printerText, data, dpi);
                break;
            case EzpxRasterShape { TypeName: "WindowText" } text:
                var rendered = RasterShapeBitmaps.WindowTextBitmap(text, data, dpi);
                bitmap = rendered.Bitmap;
                offsetX = rendered.X - (double)shape.X;
                offsetY = rendered.Y - (double)shape.Y;
                break;
            case EzpxRasterShape { TypeName: "WindowTextBox" } wrapped:
                bitmap = RasterShapeBitmaps.WindowTextBoxBitmap(wrapped, data, dpi);
                var origin = TextRasterGeometry.WrappedTextOrigin(wrapped, bitmap);
                offsetX = origin.X - (double)shape.X;
                offsetY = origin.Y - (double)shape.Y;
                break;
            case EzpxRasterShape { TypeName: "Image" } image:
                try
                {
                    bitmap = RasterShapeBitmaps.ImageBitmap(image, out sourceSize);
                }
                catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException or FormatException or ArgumentException)
                {
                    // Включая LoadToDevice и картинки без вложенных пикселей: рамка редактора
                    // остаётся доступной, не читаем FileName с машины, не меняем источник в EZPX.
                    return null;
                }
                break;
            case EzpxRasterShape twoDRaster when TwoDBarcode.IsTwoD(twoDRaster.TypeName):
                bitmap = rasterTwoD(twoDRaster, data, dpi);
                if (bitmap != null) (offsetX, offsetY) = BarcodeRaster.RasterOffset(twoDRaster.Direction, bitmap);
                break;
            case EzpxRasterShape raster:
                bitmap = shape.TypeName switch
                {
                    "GdiWindowTextBox" => RasterShapeBitmaps.GdiTextBoxBitmap(raster, data, dpi),
                    "Ellipse" => RasterShapeBitmaps.EllipseBitmap(raster),
                    _ => null,
                };
                break;
            case EzpxBarCode barcode:
                // П17 (замечено пользователем: «не работают штрихкоды»): EzpxBarCode — не
                // EzpxRasterShape, и раньше RenderShapePng возвращал null до проверки Code39 —
                // штрихкод на канве никогда не рисовался.
                bitmap = rasterBarcode(barcode, data, dpi, barcodeRenderScale);
                if (bitmap != null) (offsetX, offsetY) = BarcodeRaster.RasterOffset(barcode.Direction, bitmap);
                break;
            default:
                return null;
        }

        if (bitmap == null)
        {
            return null;
        }

        using (bitmap)
        {
            // Белый → прозрачный, как Image.Draw → MakeTransparent(White) у GoLabel: иначе
            // растровые тексты-картинки рисуют на канве белую плашку поверх соседних объектов
            // (замечено пользователем 30.11 на блоках 7 и 9; в печати белого не видно).
            bool inverseText = shape is EzpxText { IsInverse: true }
                || EzpxTextProperties.IsWindowsText(shape.TypeName) && EzpxTextProperties.IsInverse(shape);
            // В диалоге 1D фон остаётся непрозрачно белым: плавное уменьшение картинки браузером
            // смешивает сглаженные штрихи с белым без серой каймы альфа-канала. На канве — прозрачный.
            if (!inverseText && transparentWhite)
                bitmap.MakeTransparent(Color.White);
            using var stream = new MemoryStream();
            bitmap.Save(stream, ImageFormat.Png);
            return (stream.ToArray(), bitmap.Width, bitmap.Height, offsetX, offsetY, sourceSize);
        }

        static Bitmap? rasterTwoD(EzpxRasterShape twoD, string data, float dpi)
        {
            try
            {
                return TwoDBarcode.RenderBitmap(twoD.TypeName, data, twoD.Element, twoD.Direction, dpi);
            }
            catch (Exception ex) when (ex is NotSupportedException or ArgumentException or InvalidOperationException)
            {
                return null;
            }
        }

        static Bitmap? rasterBarcode(EzpxBarCode barcode, string data, float dpi, float renderScale)
        {
            if (EzpxBarcodeData.HasPrinterVariable(data)) return null;
            try
            {
                return RasterShapeBitmaps.BarCodeBitmap(barcode, data, dpi, renderScale);
            }
            catch (Exception ex) when (ex is NotSupportedException or ArgumentException)
            {
                // Некорректное значение показываем рамкой, а не произвольными полосами.
                return null;
            }
        }
    }

    /// <summary>Превью в PNG — картинку отдают в браузер.</summary>
    public static byte[] RenderPng(EzpxTemplate template)
    {
        using var bitmap = Render(template);
        using var stream = new MemoryStream();
        bitmap.Save(stream, ImageFormat.Png);
        return stream.ToArray();
    }

    private static string PreviewData(EzpxShape shape) => shape is not EzpxGraphic graphic ? ""
        : graphic.FormatType != "None" && EzpxTextProperties.IsWindowsText(shape.TypeName)
            ? EzpxWindowsTextFormat.Render(graphic, graphic.Data) : graphic.Data;

    private static void DrawShape(Graphics g, EzpxShape shape, float dpi)
    {
        int x = shape.XInPixel;
        int y = shape.YInPixel;
        var data = PreviewData(shape);
        bool hidden = !shape.IsPrint;

        try
        {
            switch (shape)
            {
                case EzpxText text:
                    DrawPrinterText(g, text, x, y, hidden);
                    break;
                case EzpxBarCode barcode:
                    DrawBarCode(g, barcode, x, y, data, dpi, hidden);
                    break;
                case EzpxRectangle rect when !hidden:
                    g.FillRectangle(Brushes.Black, x, y, rect.Width, rect.HStroke);
                    g.FillRectangle(Brushes.Black, x, y + rect.Height - rect.HStroke, rect.Width, rect.HStroke);
                    g.FillRectangle(Brushes.Black, x, y, rect.VStroke, rect.Height);
                    g.FillRectangle(Brushes.Black, x + rect.Width - rect.VStroke, y, rect.VStroke, rect.Height);
                    break;
                case EzpxRectangle rect:
                    DrawFrame(g, x, y, (int)rect.Width, (int)rect.Height, 1, hidden, dashed: true);
                    break;
                case EzpxLine line when !hidden:
                    // Полупрозрачный жёлтый — режим e на экране GoLabel; принтер получает XOR.
                    using (var brush = new SolidBrush(line.Operation == 'e' ? Color.FromArgb(127, 255, 255, 0) : Color.Black))
                        g.FillRectangle(brush, x, y, line.Width, line.Height);
                    break;
                case EzpxLine line:
                    DrawFrame(g, x, y, (int)line.Width, (int)line.Height, 1, hidden, dashed: true);
                    break;
                case EzpxRasterShape { TypeName: "VarShape" } polygon when !hidden:
                    RasterShapeBitmaps.DrawPolygon(g, polygon, x, y);
                    break;
                case EzpxRasterShape { TypeName: "VarShape" or "TableForm" } hiddenFigure when hidden:
                    DrawFrame(g, x, y, (int)hiddenFigure.Width, (int)hiddenFigure.Height, 1, hidden, dashed: true);
                    break;
                case EzpxRasterShape { TypeName: "TableForm" } table when !hidden:
                    var (horizontal, vertical) = EzpxTable.Stroke(table);
                    foreach (var band in EzpxTable.Borders(table.Width, table.Height, horizontal, vertical).Concat(EzpxTable.Dividers(table)))
                        g.FillRectangle(Brushes.Black, x + band.X, y + band.Y, band.Width, band.Height);
                    break;
                case EzpxRasterShape raster:
                    DrawRaster(g, raster, x, y, data, dpi, hidden);
                    break;
                default:
                    DrawFrame(g, x, y, 60, 24, 1, hidden, dashed: true, caption: shape.TypeName);
                    break;
            }
        }
        catch (NotSupportedException)
        {
            // То, что порт не перенёс, показываем рамкой-заглушкой: редактор должен открывать
            // любой шаблон, а не только полностью переносимый.
            DrawFrame(g, x, y, 80, 28, 1, hidden, dashed: true, caption: shape.TypeName);
        }
        catch (InvalidOperationException)
        {
            DrawFrame(g, x, y, 80, 28, 1, hidden, dashed: true, caption: shape.TypeName);
        }
    }

    private static void DrawRaster(Graphics g, EzpxRasterShape shape, int x, int y, string data,
        float dpi, bool hidden)
    {
        using Bitmap? bitmap = shape.TypeName switch
        {
            "Image" => RasterShapeBitmaps.ImageBitmap(shape),
            "WindowText" => RasterShapeBitmaps.WindowTextBitmap(shape, data, dpi).Bitmap,
            "WindowTextBox" => RasterShapeBitmaps.WindowTextBoxBitmap(shape, data, dpi),
            "GdiWindowTextBox" => RasterShapeBitmaps.GdiTextBoxBitmap(shape, data, dpi),
            "Ellipse" => RasterShapeBitmaps.EllipseBitmap(shape),
            "RoundRect" => RasterShapeBitmaps.RoundRectBitmap(shape),
            _ when TwoDBarcode.IsTwoD(shape.TypeName) => TwoDBarcode.RenderBitmap(shape.TypeName, data, shape.Element, shape.Direction, dpi),
            _ => null,
        };

        if (bitmap != null && shape.TypeName == "WindowTextBox")
        {
            var origin = TextRasterGeometry.WrappedTextOrigin(shape, bitmap);
            (x, y) = (origin.X, origin.Y);
        }
        if (bitmap != null && TwoDBarcode.IsTwoD(shape.TypeName))
        {
            var (dx2, dy2) = BarcodeRaster.RasterOffset(shape.Direction, bitmap);
            (x, y) = (shape.XInPixel + dx2, shape.YInPixel + dy2);
        }
        if (bitmap == null || hidden)
        {
            // Скрытый объект рисуем серой рамкой: он виден в редакторе, но не печатается.
            DrawFrame(g, x, y, bitmap?.Width ?? 60, bitmap?.Height ?? 24, 1, hidden,
                dashed: true, caption: hidden ? shape.TypeName : null);
            return;
        }

        g.DrawImage(bitmap, new Rectangle(x, y, bitmap.Width, bitmap.Height));
    }

    private static Bitmap? PrinterTextBitmap(EzpxText t, string data, float dpi)
    {
        if (data.Length == 0) data = " ";
        float em;
        string family;
        if (t.FontType == FontSource.BuiltIn_Bitmap_Font)
        {
            var (fam, px) = GGA1C.Sync.Printing.GoLabel.Fonts.BuiltInScreenFonts.ScreenFont(t.FontId, dpi);
            family = fam;
            em = Math.Clamp(px * Math.Max(1f, t.FontHeight), 6f, 400f);
        }
        else
        {
            family = string.IsNullOrWhiteSpace(t.FontFamily) ? "Microsoft Sans Serif" : t.FontFamily;
            em = Math.Clamp(t.FontHeight * dpi / 72f, 6f, 400f);
        }
        float scaleX = t.FontHeight > 0 ? Math.Clamp(t.FontWidth / t.FontHeight, 0.05f, 20f) : 1f;
        var style = (t.Bold ? FontStyle.Bold : 0) | (t.Italic ? FontStyle.Italic : 0)
            | (t.Underline ? FontStyle.Underline : 0) | (t.Strikeout ? FontStyle.Strikeout : 0);
        Font font;
        try { font = new Font(family, em, style, GraphicsUnit.Pixel); }
        catch (ArgumentException) { font = new Font("Microsoft Sans Serif", em, style, GraphicsUnit.Pixel); }

        using (font)
        using (var probe = new Bitmap(4, 4))
        using (var mg = Graphics.FromImage(probe))
        using (var fmt = new StringFormat(StringFormat.GenericTypographic))
        {
            mg.TextRenderingHint = Raster.TextBoxRaster.Hint;
            string[] lines = data.Replace("\r\n", "\n").Split('\n');
            float maxW = 1f;
            foreach (var line in lines)
                maxW = Math.Max(maxW, mg.MeasureString(line.Length == 0 ? " " : line, font, 32767, fmt).Width);
            float stepY = Math.Max(em, mg.MeasureString("H", font, 32767, fmt).Height);
            int w = Math.Max(4, (int)Math.Ceiling(maxW * scaleX) + 4);
            int h = Math.Max(4, (int)Math.Ceiling(stepY * lines.Length) + 4);
            var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(t.IsInverse ? Color.Black : Color.White);
                g.TextRenderingHint = Raster.TextBoxRaster.Hint;
                g.ScaleTransform(scaleX, 1f);
                using var brush = new SolidBrush(t.IsInverse ? Color.White : Color.Black);
                for (int i = 0; i < lines.Length; i++)
                    g.DrawString(lines[i], font, brush, 2f, 2f + i * stepY, fmt);
            }
            if (t.Direction is Orientation.Angle90 or Orientation.Angle180 or Orientation.Angle270)
                bmp.RotateFlip(t.Direction == Orientation.Angle90 ? RotateFlipType.Rotate90FlipNone
                    : t.Direction == Orientation.Angle180 ? RotateFlipType.Rotate180FlipNone
                    : RotateFlipType.Rotate270FlipNone);
            return bmp;
        }
    }

    private static void DrawPrinterText(Graphics g, EzpxText text, int x, int y, bool hidden)
    {
        // Приближение, как в предпросмотре GoLabel: принтер нарисует своим шрифтом. Размер —
        // высота знака в точках (FontHeight в мм · точек в мм), семья из FontCmd, иначе базовая.
        float heightPx = Math.Clamp(text.FontHeight * 8f, 8f, 300f);
        string family = string.IsNullOrWhiteSpace(text.FontFamily) ? "Microsoft Sans Serif" : text.FontFamily;
        var style = (text.Bold ? FontStyle.Bold : FontStyle.Regular)
            | (text.Italic ? FontStyle.Italic : FontStyle.Regular);

        if (hidden)
        {
            var size = g.MeasureString(text.Data, new Font(family, heightPx, style, GraphicsUnit.Pixel));
            DrawFrame(g, x, y, (int)Math.Ceiling(size.Width), (int)Math.Ceiling(size.Height), 1,
                hidden: true, dashed: true, caption: "скрыт");
            return;
        }

        try
        {
            using var font = new Font(family, heightPx, style, GraphicsUnit.Pixel);
            g.DrawString(text.Data, font, Brushes.Black, x, y);
        }
        catch (ArgumentException)
        {
            // Семьи нет на машине (шрифт GoLabel) — рисуем тем, что есть.
            using var font = new Font("Microsoft Sans Serif", heightPx, style, GraphicsUnit.Pixel);
            g.DrawString(text.Data, font, Brushes.Black, x, y);
        }
    }

    private static void DrawBarCode(Graphics g, EzpxBarCode barcode, int x, int y, string data,
        float dpi, bool hidden)
    {
        if (data is "" or " ") return;
        if (!EzpxBarcodeData.HasPrinterVariable(data))
        {
            try
            {
                using var bitmap = RasterShapeBitmaps.BarCodeBitmap(barcode, data, dpi);
                if (bitmap != null)
                {
                    DrawBitmap(bitmap);
                    return;
                }
            }
            catch (Exception ex) when (ex is NotSupportedException or ArgumentException)
            {
                // ниже — рамка для невалидного значения
            }
        }

        int width = Math.Max(40, data.Length * barcode.NarrowInPixel * 3);
        if (hidden)
        {
            DrawFrame(g, x, y, width, barcode.HeightInPixel, 1, hidden: true, dashed: true, caption: "скрыт");
            return;
        }
        g.DrawRectangle(Pens.Black, x, y, width, barcode.HeightInPixel);
        using var small = new Font("Microsoft Sans Serif", 8f, FontStyle.Regular, GraphicsUnit.Pixel);
        g.DrawString(data, small, Brushes.Black, x + 2, y + 2);

        void DrawBitmap(Bitmap bitmap)
        {
            var (dx, dy) = BarcodeRaster.RasterOffset(barcode.Direction, bitmap);
            if (hidden)
                DrawFrame(g, x + dx, y + dy, bitmap.Width, bitmap.Height, 1, hidden: true, dashed: true, caption: "скрыт");
            else
                g.DrawImage(bitmap, new Rectangle(x + dx, y + dy, bitmap.Width, bitmap.Height));
        }
    }

    private static void DrawFrame(Graphics g, int x, int y, int width, int height, int stroke,
        bool hidden, bool dashed, string? caption = null)
    {
        stroke = Math.Clamp(stroke, 1, 16);
        width = Math.Max(width, stroke);
        height = Math.Max(height, stroke);
        var color = hidden ? Color.Silver : dashed ? Color.Red : Color.Black;

        using var pen = new Pen(color, stroke);
        if (dashed)
        {
            pen.DashStyle = DashStyle.Dash;
        }
        g.DrawRectangle(pen, x, y, width - stroke, height - stroke);

        if (caption != null)
        {
            using var font = new Font("Microsoft Sans Serif", 8f, FontStyle.Regular, GraphicsUnit.Pixel);
            g.DrawString(caption, font, new SolidBrush(color), x + 2, y + 2);
        }
    }
}
