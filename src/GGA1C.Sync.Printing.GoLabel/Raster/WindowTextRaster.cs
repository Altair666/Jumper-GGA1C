// Текст шрифтом Windows одной надписью — WindowText (GoLabel рисует GDI+ и шлёт растром Q).
// Источник: WindowText.PrintMyToString(x, y)/GetRender2Bmp/Draw2BmpTTFont/MeasureAdjustPosition
// (QLabelSDK/WindowText.cs:1252, :492, :266, :1070), ImageAccess.GraphicsRotation (:437).
// Ветка без GDI (UseGDI = false: TrueType, интервал между знаками 0, Windows 10+).
// Сглаживание задаём явно, как в TextBoxRaster (p5-plan.md, «Главный вывод»).
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using System.Xml;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

[SupportedOSPlatform("windows")]
internal static class WindowTextRaster
{
    /// <summary>
    /// Растр надписи и точка привязки (левый верхний угол растра в точках) — как
    /// PrintMyToString: num/num2 после MeasureAdjustPosition и поворота.
    /// </summary>
    public static (Bitmap Bitmap, int X, int Y) Render(EzpxRasterShape shape, string dispData, float dpi)
    {
        var e = shape.Element!;
        string fontCmd = ((string?)e.Attribute("FontCmd") ?? "Microsoft Sans Serif,24").TrimEnd('\r', '\n');
        string[] parts = fontCmd.Split(',');
        string family = parts[0];
        float points = XmlConvert.ToSingle(parts[1].Trim());
        string styleText = parts.Length > 2 ? parts[2] : "";
        var style = (FontStyle)((styleText.Contains('B') ? 1 : 0) | (styleText.Contains('I') ? 2 : 0)
            | (styleText.Contains('U') ? 4 : 0) | (styleText.Contains('S') ? 8 : 0));
        float fontHeight = Float(e.Attribute("FontHeight"), 1000f);
        float fontWidth = Float(e.Attribute("FontWidth"), 1000f);
        bool crop = EzpxTextProperties.ReadBool(shape, "bSpaceCropping");
        bool inverse = EzpxTextProperties.IsInverse(shape);
        var angleDegrees = Float(e.Element("Angle"), 0f);
        float charSpacingRate = Float(e.Element("CharacterSpacingRate"), 0f);
        int vertKerningPct = Int(e.Element("VerticalKerningOffset"));
        string fontScript = (string?)e.Attribute("FontScript") ?? "Default";
        if (Int(e.Attribute("TextSpace")) != 0
            || e.Element("BTrueType") is { } tt && !XmlConvert.ToBoolean(tt.Value)
            || fontScript is not ("Default" or "Hebrew"))
        {
            throw new NotSupportedException("WindowText с нестандартным TextSpace, не-TrueType шрифтом или неизвестным письмом не перенесён.");
        }
        bool hebrew = fontScript == "Hebrew";
        bool vertical = shape.Direction >= Orientation.Angle0_Vertical;
        var direction = (Orientation)((int)shape.Direction % 4);
        if (dispData == "")
        {
            dispData = " ";
        }

        // GetRender2Bmp: замер на картинке 100×100 (96 dpi), шрифт — размер · dpi принтера / 96.
        using var probe = new Bitmap(100, 100, PixelFormat.Format24bppRgb);
        using var measure = Graphics.FromImage(probe);
        measure.TextRenderingHint = TextBoxRaster.Hint;
        using var font = new Font(family, points * (dpi / measure.DpiX), style);
        // GoLabel берёт StringFormat.GenericDefault и ПЕРЕПИСЫВАЕТ ему флаги на флаги
        // GenericTypographic (общий объект GDI+ на весь процесс). Здесь — своя копия с теми же
        // флагами, без порчи общего.
        using var typographic = new StringFormat(StringFormat.GenericTypographic);
        using var defaultWithTypoFlags = new StringFormat(StringFormat.GenericDefault)
        {
            FormatFlags = typographic.FormatFlags,
            Alignment = typographic.Alignment,
        };
        SizeF size = measure.MeasureString(dispData, font, 32767, defaultWithTypoFlags);
        string[] columns = vertical ? dispData.Replace("\r\n", "\n").Split('\n') : [];
        float columnWidth = 1f, rowHeight = 1f;
        if (charSpacingRate != 0f && !vertical)
        {
            float extra = (float)Math.Round(points * (dpi / measure.DpiX) * charSpacingRate, 0);
            float maxLine = 1f;
            foreach (var rawLine in dispData.Replace("\r\n", "\n").Split('\n'))
            {
                float sum = 0f;
                foreach (char ch in rawLine)
                {
                    sum += measure.MeasureString(ch.ToString(), font, 32767, typographic).Width + extra;
                }
                maxLine = Math.Max(maxLine, sum);
            }
            size = new SizeF(maxLine, size.Height);
        }
        if (vertKerningPct != 0 && !vertical)
        {
            float baseH = measure.MeasureString("H", font, 32767, typographic).Height;
            size = new SizeF(size.Width, baseH * (1f + vertKerningPct / 100f) * (dispData.Count(c => c == '\n') + 1));
        }
        if (vertical)
        {
            rowHeight = measure.MeasureString("H", font, 32767, typographic).Height;
            if (vertKerningPct != 0) rowHeight *= 1f + vertKerningPct / 100f;
            foreach (var column in columns)
            foreach (char c in column)
                columnWidth = Math.Max(columnWidth, measure.MeasureString(c.ToString(), font, 32767, typographic).Width);
            size = new SizeF(columnWidth * columns.Length, rowHeight * columns.Max(column => column.Length));
            if (font.Italic) size.Width += size.Width / 3f;
        }
        else if (font.Italic)
        {
            // sizeV.Width/3 — ширина самого широкого знака × число строк.
            float widest = 1f;
            foreach (char c in dispData.Where(c => c != '\n'))
            {
                widest = Math.Max(widest, measure.MeasureString(c.ToString(), font, 32767, typographic).Width);
            }
            int lines = dispData.Count(c => c == '\n') + 1;
            size.Width += widest * lines / 3f;
        }
        size.Width = size.Width * fontWidth / fontHeight;
        int width = (int)size.Width > 0 ? (int)(size.Width + 0.99) : 10;
        int height = (int)size.Height > 0 ? (int)(size.Height + (vertical ? 0.99 : 1.5)) : 10;

        var render = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        RectangleF? trim = null;
        using (var g = Graphics.FromImage(render))
        {
            g.Clear(inverse ? Color.Black : Color.White);
            g.TextRenderingHint = TextBoxRaster.Hint;
            using var format = new StringFormat(StringFormat.GenericTypographic);
            var alignment = shape.Alignment;
            int num3 = (int)(size.Width + 0.99);
            int anchor = 0;
            switch (alignment)
            {
                case TextAlignment.Center:
                    format.Alignment = StringAlignment.Center;
                    anchor = num3 / 2;
                    break;
                case TextAlignment.Right:
                    format.Alignment = StringAlignment.Far;
                    anchor = num3;
                    break;
                default:
                    format.Alignment = StringAlignment.Near;
                    break;
            }
            if (hebrew)
            {
                format.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
                format.Alignment = StringAlignment.Far;
                anchor = num3;
            }
            g.ScaleTransform(fontWidth / fontHeight, 1f);
            using var drawFont = new Font(family, points * (dpi / g.DpiX), style);
            var brush = inverse ? Brushes.White : Brushes.Black;
            if (vertical)
            {
                for (int col = 0; col < columns.Length; col++)
                for (int row = 0; row < columns[col].Length; row++)
                    g.DrawString(columns[col][row].ToString(), drawFont, brush, col * (int)columnWidth, row * rowHeight, format);
            }
            else if (crop && !string.IsNullOrWhiteSpace(dispData))
            {
                // GoLabel Draw2BmpTTFont: контур глифов, затем обрезка по TrimRec с запасом 2 точки.
                using var glyphs = new GraphicsPath();
                glyphs.AddString(dispData.Trim(), drawFont.FontFamily, (int)style, g.DpiY * drawFont.Size / 72f,
                    new PointF(anchor, 0), format);
                g.FillPath(brush, glyphs);
                var bounds = glyphs.GetBounds();
                float scale = fontWidth / fontHeight;
                trim = new RectangleF(bounds.X * scale, bounds.Y, bounds.Width * scale, bounds.Height);
            }
            else if (charSpacingRate != 0f && !vertical)
            {
                float extra = (float)Math.Round(points * (dpi / g.DpiX) * charSpacingRate, 0);
                string[] drawLines = dispData.Replace("\r\n", "\n").Split('\n');
                float stepY = (size.Height) / Math.Max(1, drawLines.Length);
                for (int row = 0; row < drawLines.Length; row++)
                {
                    string ln = drawLines[row];
                    float lineW = 0f;
                    foreach (char ch in ln)
                        lineW += g.MeasureString(ch.ToString(), drawFont, 32767, format).Width + extra;
                    float cx = format.Alignment == StringAlignment.Center ? anchor - lineW / 2f
                        : format.Alignment == StringAlignment.Far || hebrew ? anchor - lineW : 0f;
                    foreach (char ch in ln)
                    {
                        string cs = ch.ToString();
                        g.DrawString(cs, drawFont, brush, cx, row * stepY, format);
                        cx += g.MeasureString(cs, drawFont, 32767, format).Width + extra;
                    }
                }
            }
            else
            {
                g.DrawString(dispData, drawFont, brush, anchor, 0f, format);
            }
        }
        if (trim is { Width: > 0, Height: > 0 } boundsToCrop)
        {
            var limits = RectangleF.Intersect(boundsToCrop, new RectangleF(0, 0, width, height));
            if (!limits.IsEmpty)
            {
                var source = new Rectangle((int)limits.X, (int)limits.Y, (int)limits.Width + 2, (int)limits.Height + 2);
                var cropped = TextRasterGeometry.Crop(render, source, inverse);
                render.Dispose();
                render = cropped;
            }
        }
        else if (crop && vertical)
        {
            render = TextRasterGeometry.TrimSpace(render, inverse, trimWidth: true);
        }
        if (angleDegrees != 0f)
        {
            var angled = TextRasterGeometry.RotateAngle(render, angleDegrees);
            render.Dispose();
            render = angled;
        }
        width = render.Width;

        // MeasureAdjustPosition(width): точка по BoundRect и выравниванию.
        var r = shape.BoundRect;
        float x, y;
        switch (direction)
        {
            case Orientation.Angle0:
                x = shape.Alignment switch
                {
                    TextAlignment.Center => r.Left + (r.Width - width) / 2f,
                    TextAlignment.Right => r.Left + (r.Width - width),
                    _ => r.Left,
                };
                y = r.Top;
                x = Math.Max(x, 0f);
                break;
            case Orientation.Angle90:
                x = r.Right;
                y = shape.Alignment switch
                {
                    TextAlignment.Center => r.Top + (r.Height - width) / 2f,
                    TextAlignment.Right => r.Top + (r.Height - width),
                    _ => r.Top,
                };
                break;
            case Orientation.Angle180:
                x = shape.Alignment switch
                {
                    TextAlignment.Center => r.Right - (r.Width - width) / 2f,
                    TextAlignment.Right => r.Right - (r.Width - width),
                    _ => r.Right,
                };
                y = r.Bottom;
                x = Math.Max(x, 0f);
                break;
            default:
                x = r.Left;
                y = shape.Alignment switch
                {
                    TextAlignment.Center => r.Bottom - (r.Height - width) / 2f,
                    TextAlignment.Right => r.Bottom - (r.Height - width),
                    _ => r.Bottom,
                };
                break;
        }
        int px = (int)Math.Round(x, 0);
        int py = (int)Math.Round(y, 0);
        if (direction == Orientation.Angle0)
        {
            return (render, px, py);
        }

        // Поворот: картинка 24 бит на белом, ImageAccess.GraphicsRotation, затем растр.
        int angle = direction switch { Orientation.Angle90 => 90, Orientation.Angle180 => 180, _ => 270 };
        var rotated = TextRasterGeometry.RotateQuarter(render, direction);
        render.Dispose();
        return angle switch
        {
            90 => (rotated, px - rotated.Width, py),
            180 => (rotated, px - rotated.Width, py - rotated.Height),
            _ => (rotated, px, py - rotated.Height),
        };
    }

    private static int Int(XAttribute? a) => a == null ? 0 : XmlConvert.ToInt32(a.Value);

    private static int Int(XElement? e) => e == null ? 0 : XmlConvert.ToInt32(e.Value);

    private static float Float(XAttribute? a, float fallback) => a == null ? fallback : XmlConvert.ToSingle(a.Value);

    private static float Float(XElement? e, float fallback) => e == null ? fallback : XmlConvert.ToSingle(e.Value);
}
