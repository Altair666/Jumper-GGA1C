// Центр-поворот для холста и панелей редактора (1.0.38, дополнено в 1.0.39 для «Текста» принтера).
// Ядро EzpxEditor.Apply сохраняет нативную точку привязки EZPL X/Y без сдвига; сервер редактора
// после Apply вызывает этот помощник, чтобы видимый блок поворачивался вокруг своего центра.
// Визуальный центр фигур считается по растру, «Текста» принтера — по рамке SetRectangle (BoundRect),
// чтобы рамка выделения и содержимое двигались синхронно с серверным якорем.
using GGA1C.Sync.Printing.GoLabel.Fonts;
using GGA1C.Sync.Printing.GoLabel.Preview;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Снимок визуальной рамки объекта до правки угла поворота.</summary>
public readonly record struct RotationSnapshot(int Quarter, float Left, float Top, float Width, float Height)
{
    /// <summary>Снять визуальную рамку; для неподдерживаемых/непостроенных фигур — null.</summary>
    public static RotationSnapshot? Capture(EzpxShape shape, EzpxTemplate template, string?[]? record = null)
    {
        if (shape is EzpxText text)
        {
            if (!TextCanvasLayout.IsSupported(text)) return null;
            var br = text.BoundRect;
            // BoundRect в XML — рамка SetRectangle от якоря: её центр совпадает с визуальным центром GoLabel.
            if ((br.Width <= 0 || br.Height <= 0) && OperatingSystem.IsWindows())
            {
                TextCanvasLayout.SyncBoundRect(text, template.Setup.Dpi, writeXml: false);
                br = text.BoundRect;
            }
            if (br.Width <= 0 || br.Height <= 0) return null;
            return new RotationSnapshot(QuarterTurn(shape.Direction), br.X, br.Y, br.Width, br.Height);
        }
        if (!TryVisualFrame(shape, template, record, out float left, out float top, out float w, out float h))
        {
            return null;
        }
        return new RotationSnapshot(QuarterTurn(shape.Direction), left, top, w, h);
    }

    public static int QuarterTurn(Orientation direction) => (int)direction % 4;

    /// <summary>
    /// Если четверть поворота изменилась, переставить якорь X/Y (и BoundRect на ту же дельту) так,
    /// чтобы центр нового визуального блока совпал с центром прежнего. Возвращает true при правке.
    /// </summary>
    public bool ApplyIfRotated(EzpxShape shape, EzpxTemplate template, string?[]? record = null)
    {
        if (shape.Locked || QuarterTurn(shape.Direction) == Quarter)
        {
            return false;
        }
        if (shape is EzpxText text)
        {
            return ApplyTextRotation(text, template);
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
            if (g.Element is { } ge)
            {
                ShapePositionXml.SetBoundRectField(ge, "X", r.X);
                ShapePositionXml.SetBoundRectField(ge, "Y", r.Y);
            }
        }
        shape.X = newX;
        shape.Y = newY;
        if (shape.Element is { } e)
        {
            ShapePositionXml.SetAnchor(e, newX, newY);
        }
        return true;
    }

    private bool ApplyTextRotation(EzpxText text, EzpxTemplate template)
    {
        float cx = Left + Width / 2f, cy = Top + Height / 2f;
        // Размер текста (size.Width × size.Height) — свежий замер шрифта (после смены кегля мог измениться);
        // при недоступном шрифте — из снимка, приведённого к осям текста.
        var (w, h) = TextCanvasLayout.TextSize(text, template.Setup.Dpi,
            Quarter % 2 == 0 ? Width : Height, Quarter % 2 == 0 ? Height : Width);
        var probe = TextCanvasLayout.FrameRect(0, 0, w, h, text.TextAlign, text.Direction);
        // Якорь, при котором новая рамка SetRectangle сидит центром ровно на центре прежнего блока.
        float newX = (cx - probe.Width / 2f) - probe.X;
        float newY = (cy - probe.Height / 2f) - probe.Y;
        newX = Math.Clamp(newX, EzpxObjectProperties.PositionMinimum(text, true),
            EzpxObjectProperties.PositionMaximum(template.Setup, true));
        newY = Math.Clamp(newY, EzpxObjectProperties.PositionMinimum(text, false),
            EzpxObjectProperties.PositionMaximum(template.Setup, false));

        if (Math.Abs(newX - text.X) < 0.01f && Math.Abs(newY - text.Y) < 0.01f)
        {
            return false;
        }

        text.X = newX;
        text.Y = newY;
        var rect = TextCanvasLayout.FrameRect(newX, newY, w, h, text.TextAlign, text.Direction);
        text.BoundRect = rect;
        if (text.Element is { } e)
        {
            ShapePositionXml.SetAnchor(e, newX, newY);
            ShapePositionXml.SetBoundRectField(e, "X", rect.X);
            ShapePositionXml.SetBoundRectField(e, "Y", rect.Y);
            ShapePositionXml.SetBoundRectSize(e, rect.Width, rect.Height);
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

        // Растр сейчас не построен (например, пустые данные) — по BoundRect.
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
}
