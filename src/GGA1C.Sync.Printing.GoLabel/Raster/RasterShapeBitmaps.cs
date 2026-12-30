// Источник растров объектов: ровно то, что GdiRasterRenderer шлёт принтером командой Q.
// Вынесено из GdiRasterRenderer (2026-10-28, П12.1), чтобы превью редактора (LabelPreview)
// рисовалось тем же кодом, что печать — иначе превью и принтер разойдутся.
// Источники GoLabel: Image.PrintMyToString/ReDraw/Draw/LoadImage_From_Base64 (QLabelSDK/Image.cs:787,
// :571, :405, :597), ImageAccess.RotateImage (ImageAccess.cs:235), Ellipse.PrintMyToString(x, y)
// (Ellipse.cs:473), WindowText.PrintMyToString (WindowText.cs:1252), BarCode.PrintBmpBarcode.
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using System.Xml;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

[SupportedOSPlatform("windows")]
internal static class RasterShapeBitmaps
{
    /// <summary>
    /// Image (LoadToDevice = false). Картинка — из BitmapCmd (base64): файла из FileName на
    /// печатающей машине нет, GoLabel берёт ту же копию из шаблона. Перед печатью GoLabel рисует
    /// объект на экран (Image.Draw — из LinkedVar.UpdateLinkVariableData), и там
    /// CurrentImage.MakeTransparent(White): белые точки становятся прозрачными, а это меняет
    /// бикубическое масштабирование на краях — повторяем.
    /// </summary>
    public static Bitmap ImageBitmap(EzpxRasterShape shape) => ImageBitmap(shape, out _);

    public static Bitmap ImageBitmap(EzpxRasterShape shape, out Size sourceSize)
    {
        var e = shape.Element!;
        if (EzpxImageProperties.IsDeviceImage(shape))
            throw new NotSupportedException("Картинка из памяти принтера (LoadToDevice) не перенесена.");
        if (!Enum.TryParse<RotateFlipType>((string?)e.Element(EzpxImageProperties.Flip) ?? "RotateNoneFlipNone", out var flip)
            || !Enum.IsDefined(flip))
            throw new NotSupportedException("Неизвестный RotationFlip картинки.");
        var base64 = (string?)e.Element("BitmapCmd");
        if (string.IsNullOrWhiteSpace(base64))
            throw new InvalidOperationException("У картинки нет BitmapCmd.");
        var rect = shape.BoundRect;
        if (EzpxImageProperties.CheckRasterSize(rect.Width, rect.Height) is { } problem)
            throw new InvalidOperationException(problem);

        using var stream = new MemoryStream(Convert.FromBase64String(base64));
        using var image = new Bitmap(stream);
        sourceSize = image.Size;
        float angle = EzpxImageProperties.ReadAngle((string?)e.Element(EzpxImageProperties.Angle));
        using var rotated = RotateImage(image, angle);
        if (flip != RotateFlipType.RotateNoneFlipNone) rotated.RotateFlip(flip);
        using var inverted = EzpxImageProperties.IsTrue((string?)e.Element(EzpxImageProperties.Inverse))
            ? InvertImage(rotated) : null;
        var current = inverted ?? rotated;
        var mode = (string?)e.Element(EzpxImageProperties.Dither) ?? "Default";
        if (mode == "Default") current.MakeTransparent(Color.White);

        var canvas = new Bitmap((int)rect.Width, (int)rect.Height, PixelFormat.Format24bppRgb);
        try
        {
            using (var g = Graphics.FromImage(canvas))
            {
                g.Clear(Color.White);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(current, new RectangleF(0f, 0f, rect.Width, rect.Height));
            }
            ImageHalftones.Apply(canvas, mode);
            return canvas;
        }
        catch
        {
            canvas.Dispose();
            throw;
        }
    }

    private static Bitmap RotateImage(Bitmap image, float angle)
    {
        var (size, turns, points) = EzpxImageProperties.Rotation(image.Width, image.Height, angle);
        if (EzpxImageProperties.CheckRasterSize(size.Width, size.Height) is { } problem)
            throw new InvalidOperationException(problem);
        if (points == null)
        {
            var copy = new Bitmap(image);
            copy.RotateFlip((RotateFlipType)turns);
            return copy;
        }
        var rotated = new Bitmap(size.Width, size.Height);
        using var g = Graphics.FromImage(rotated);
        g.DrawImage(image, points);
        return rotated;
    }

    private static Bitmap InvertImage(Bitmap image)
    {
        var inverted = new Bitmap(image.Width, image.Height);
        using var colors = new ImageAttributes();
        colors.SetColorMatrix(new ColorMatrix
        {
            Matrix00 = -1, Matrix11 = -1, Matrix22 = -1,
            Matrix33 = 1, Matrix40 = 1, Matrix41 = 1, Matrix42 = 1, Matrix44 = 1,
        });
        using var g = Graphics.FromImage(inverted);
        g.DrawImage(image, new Rectangle(Point.Empty, image.Size), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, colors);
        return inverted;
    }

    /// <summary>Ellipse.PrintMyToString(x, y): заливка штриховкой и контур пером, без сглаживания.</summary>
    public static Bitmap EllipseBitmap(EzpxRasterShape shape) => PaintedFigureBitmap(shape, rounded: false);

    public static Bitmap RoundRectBitmap(EzpxRasterShape shape) => PaintedFigureBitmap(shape, rounded: true);

    public static Bitmap PolygonBitmap(EzpxRasterShape shape)
    {
        if (EzpxImageProperties.CheckRasterSize(shape.Width, shape.Height) is { } problem)
            throw new InvalidOperationException(problem);
        var canvas = new Bitmap((int)shape.Width, (int)shape.Height, PixelFormat.Format24bppRgb);
        try
        {
            using var g = Graphics.FromImage(canvas);
            g.Clear(Color.White);
            DrawPolygon(g, shape, 0, 0);
            return canvas;
        }
        catch { canvas.Dispose(); throw; }
    }

    public static void DrawPolygon(Graphics g, EzpxRasterShape shape, int x, int y)
    {
        var e = shape.Element!;
        float stroke = Math.Clamp(XmlConvert.ToSingle(e.Element("Stroke")?.Value ?? EzpxFigureProperties.DefaultStroke),
            0, Math.Max(0, Math.Min(shape.Width, shape.Height) / 2));
        int inset = (int)(stroke / 2);
        var points = EzpxPolygon.Vertices((string?)e.Element("ShapeType") ?? "Diamond", x + inset, y + inset,
            Math.Max(0, (int)(shape.Width - stroke - 1)), Math.Max(0, (int)(shape.Height - stroke - 1)));
        if ((string?)e.Attribute("bFill") is not { } fill || XmlConvert.ToBoolean(fill))
        {
            var style = Enum.Parse<HatchStyle>((string?)e.Attribute("Style") ?? "Cross");
            bool blackBackground = (string?)e.Element("iBackground_color") == "0";
            using var brush = new HatchBrush(style, Color.Black, blackBackground ? Color.Black : Color.White);
            g.FillPolygon(brush, points);
        }
        if ((string?)e.Attribute("bStroke") is not { } outline || XmlConvert.ToBoolean(outline))
        {
            var dash = Enum.Parse<DashStyle>(e.Element("DashStyle")?.Value ?? "Solid");
            using var pen = new Pen(Color.Black, stroke) { DashStyle = dash };
            g.DrawPolygon(pen, points);
        }
    }

    private static Bitmap PaintedFigureBitmap(EzpxRasterShape shape, bool rounded)
    {
        var e = shape.Element!;
        float stroke = XmlConvert.ToSingle(e.Element("Stroke")?.Value ?? EzpxFigureProperties.DefaultStroke);
        var style = Enum.Parse<HatchStyle>((string?)e.Attribute("Style") ?? "Cross");
        bool fill = (string?)e.Attribute("bFill") is not { } f || XmlConvert.ToBoolean(f);
        bool drawStroke = (string?)e.Attribute("bStroke") is not { } s || XmlConvert.ToBoolean(s);
        // iBackground_color: 0 — чёрный фон штриховки, иначе белый (конструктор — белый).
        uint background = e.Element("iBackground_color") is { } bg ? XmlConvert.ToUInt32(bg.Value) : uint.MaxValue;
        var dash = Enum.Parse<DashStyle>(e.Element("DashStyle")?.Value ?? "Solid");

        var canvas = new Bitmap((int)shape.Width, (int)shape.Height, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(canvas))
        {
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            // Нативный RoundRect ограничивает только перо растра, не сохранённый Stroke.
            if (rounded) stroke = Math.Clamp(stroke, 0, Math.Min(shape.Width, shape.Height) / 2);
            var rect = new RectangleF(stroke / 2, stroke / 2, shape.Width - stroke, shape.Height - stroke);
            using var brush = new HatchBrush(style, Color.Black, background != 0 ? Color.White : Color.Black);
            using var pen = new Pen(Color.Black, stroke) { DashStyle = dash };
            if (rounded)
            {
                var radius = e.Element("ArcRadius") is { } arc ? XmlConvert.ToInt32(arc.Value) : 9;
                using var path = RoundedPath(rect, radius);
                if (fill) g.FillPath(brush, path);
                if (drawStroke) g.DrawPath(pen, path);
            }
            else
            {
                if (fill) g.FillEllipse(brush, rect);
                if (drawStroke) g.DrawEllipse(pen, rect);
            }
        }
        return canvas;
    }

    private static GraphicsPath RoundedPath(RectangleF bounds, int radius)
    {
        // Нативный помощник RoundedRectangle сначала усекает прямоугольник до целых.
        var r = Rectangle.Truncate(bounds);
        radius = Math.Clamp(radius, 0, Math.Min(r.Width, r.Height) / 2);
        var d = radius == 0 ? 0.2f : 2f * radius;
        var path = new GraphicsPath();
        path.AddArc(r.Left, r.Top, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <summary>WindowText: растр надписи и точка привязки (см. WindowTextRaster.Render).</summary>
    public static (Bitmap Bitmap, int X, int Y) WindowTextBitmap(EzpxRasterShape shape, string dispData, float dpi)
    {
        return WindowTextRaster.Render(shape, dispData, dpi);
    }

    /// <summary>GdiWindowTextBox.PrintMyToString(x, y).</summary>
    public static Bitmap GdiTextBoxBitmap(EzpxRasterShape shape, string data, float dpi)
    {
        return new TextBoxRaster(shape, dpi).Render(data);
    }

    /// <summary>WindowTextBox.PrintMyToString(x, y). Ширина рамки —
    /// (int)(W · 0.1) / 0.1: эталон gkv-avto-product — 428 → 420.</summary>
    public static Bitmap WindowTextBoxBitmap(EzpxRasterShape shape, string data, float dpi)
    {
        const float zoom = 0.1f;
        float width = shape.Direction is Orientation.Angle90 or Orientation.Angle270
            ? shape.BoundRect.Height : shape.BoundRect.Width;
        float drawnWidth = (float)(int)((float)(int)width * zoom) / zoom;
        return new TextBoxRaster(shape, dpi, window: true).Render(data, (int)drawnWidth);
    }

    /// <summary>BarCode.PrintBmpBarcode: пустые данные — ничего не печатается (null).</summary>
    public static Bitmap? BarCodeBitmap(EzpxBarCode b, string data, float dpi, float renderScale = 1f)
    {
        if (data is "" or " ")
        {
            return null;
        }
        return BarcodeRaster.Render(b, data, dpi, renderScale);
    }

}
