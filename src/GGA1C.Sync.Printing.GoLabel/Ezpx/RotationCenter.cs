// Центр-поворот для холста и панелей редактора (1.0.38). Ядро EzpxEditor.Apply сохраняет
// нативную точку привязки EZPL X/Y без сдвига; для растровых фигур сервер редактора после Apply
// вызывает этот помощник, чтобы видимый растр поворачивался вокруг своего центра. Векторный
// «Текст» принтера на канве вращается в SVG вокруг центра рамки без смены X/Y.
using System.Globalization;
using GGA1C.Sync.Printing.GoLabel.Preview;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Снимок визуальной рамки растрового объекта до правки угла поворота.</summary>
public readonly record struct RotationSnapshot(int Quarter, float Left, float Top, float Width, float Height)
{
    /// <summary>Снять визуальную рамку; для векторного текста принтера и непостроенных фигур — null.</summary>
    public static RotationSnapshot? Capture(EzpxShape shape, EzpxTemplate template, string?[]? record = null)
    {
        if (shape is EzpxText)
        {
            return null;
        }
        if (!TryVisualFrame(shape, template, record, out float left, out float top, out float w, out float h))
        {
            return null;
        }
        return new RotationSnapshot(QuarterTurn(shape.Direction), left, top, w, h);
    }

    public static int QuarterTurn(Orientation direction) => (int)direction % 4;

    /// <summary>
    /// Если четверть поворота изменилась, переставить якорь X/Y (и BoundRect.X/Y на ту же дельту)
    /// так, чтобы центр нового визуального растра совпал с центром прежнего. Возвращает true при правке.
    /// </summary>
    public bool ApplyIfRotated(EzpxShape shape, EzpxTemplate template, string?[]? record = null)
    {
        if (shape.Locked || QuarterTurn(shape.Direction) == Quarter)
        {
            return false;
        }
        if (!TryVisualFrame(shape, template, record, out float newLeft, out float newTop, out float nw, out float nh))
        {
            return false;
        }

        float cx = Left + Width / 2f;
        float cy = Top + Height / 2f;
        float newX = shape.X + (cx - nw / 2f - newLeft);
        float newY = shape.Y + (cy - nh / 2f - newTop);
        newX = Math.Clamp(newX, EzpxObjectProperties.PositionMinimum(shape, true),
            EzpxObjectProperties.PositionMaximum(template.Setup, true));
        newY = Math.Clamp(newY, EzpxObjectProperties.PositionMinimum(shape, false),
            EzpxObjectProperties.PositionMaximum(template.Setup, false));

        float dx = newX - shape.X, dy = newY - shape.Y;
        if (Math.Abs(dx) < 0.01f && Math.Abs(dy) < 0.01f)
        {
            return false;
        }

        if (shape is EzpxGraphic g)
        {
            var r = g.BoundRect;
            r.X += dx;
            r.Y += dy;
            g.BoundRect = r;
            if (g.Element is { } ge && ge.Element("BoundRect") is { } b)
            {
                SetChild(b, "X", r.X);
                SetChild(b, "Y", r.Y);
            }
        }
        shape.X = newX;
        shape.Y = newY;
        if (shape.Element is { } e)
        {
            var ci = CultureInfo.InvariantCulture;
            e.SetAttributeValue("X", newX.ToString("R", ci));
            e.SetAttributeValue("Y", newY.ToString("R", ci));
        }
        return true;
    }

    private static bool TryVisualFrame(EzpxShape shape, EzpxTemplate template, string?[]? record,
        out float left, out float top, out float width, out float height)
    {
        left = top = width = height = 0;
        float dpi = template.Setup.Dpi;
        if (LabelPreview.RenderShapePng(shape, dpi, template, record) is { } r)
        {
            width = Math.Max(1, r.WidthDots);
            height = Math.Max(1, r.HeightDots);
            left = shape.X + (float)r.OffsetXDots;
            top = shape.Y + (float)r.OffsetYDots;
            return true;
        }

        // Растр сейчас не построен (например, CodaBlockF или пустые данные) — по BoundRect.
        if (shape is not EzpxGraphic g) return false;
        width = g.BoundRect.Width;
        height = g.BoundRect.Height;
        if (width <= 0 || height <= 0)
        {
            return false;
        }
        int q = QuarterTurn(shape.Direction);
        left = shape.X + (q is 1 or 2 ? -width : 0);
        top = shape.Y + (q is 2 or 3 ? -height : 0);
        return true;
    }

    private static void SetChild(System.Xml.Linq.XElement parent, string name, float value)
    {
        parent.SetElementValue(name, value.ToString("R", CultureInfo.InvariantCulture));
    }
}
