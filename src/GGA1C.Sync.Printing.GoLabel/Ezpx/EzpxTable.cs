using System.Drawing;
using System.Globalization;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>TableForm: массивы линий в координатах этикетки, а не отдельные объекты.</summary>
public static class EzpxTable
{
    public const int MaxRowsOrColumns = 100;

    public static IEnumerable<RectangleF> Borders(float w, float h, float horizontal, float vertical)
    {
        horizontal = Math.Clamp(horizontal, 0, Math.Max(0, h / 2));
        vertical = Math.Clamp(vertical, 0, Math.Max(0, w / 2));
        yield return new(0, 0, w, horizontal);
        yield return new(0, h - horizontal, w, horizontal);
        yield return new(0, 0, vertical, h);
        yield return new(w - vertical, 0, vertical, h);
    }

    private static float Number(XObject? node, float fallback = 0) =>
        float.TryParse(node is XElement element ? element.Value : (node as XAttribute)?.Value,
            NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && float.IsFinite(value) ? value : fallback;

    public static float[] ManualOffsets(XElement shape, bool horizontalArray)
    {
        if ((string?)shape.Attribute(horizontalArray ? "MoveLineH" : "MoveLineV") is not ("true" or "1")) return [];
        bool vertical = horizontalArray == QuarterTurn((string?)shape.Attribute("Direction"));
        var axis = vertical ? "X" : "Y";
        return shape.Element(horizontalArray ? "Horizontal_line" : "Vertical_line")?.Elements("Line")
            .Select(line => Number(line.Attribute(axis)) - Number(shape.Attribute(axis))).ToArray() ?? [];
    }

    private static bool QuarterTurn(string? direction) => direction is "Angle90" or "Angle270";

    public static IEnumerable<RectangleF> Layout(float w, float h, int rows, int columns, float thickness,
        string? direction, float[] manualRows, float[] manualColumns)
    {
        bool turns = QuarterTurn(direction);
        foreach (var r in Lines(rows, vertical: turns, direction is "Angle90" or "Angle180", manualRows)) yield return r;
        foreach (var r in Lines(columns, vertical: !turns, direction is "Angle180" or "Angle270", manualColumns)) yield return r;

        IEnumerable<RectangleF> Lines(int count, bool vertical, bool reverse, float[] manual)
        {
            var extent = vertical ? w : h;
            if (!(extent > 0) || count < 2 || count > MaxRowsOrColumns) yield break;
            var t = Math.Clamp(thickness, 1, Math.Max(1, extent));
            for (int i = 0; i < count - 1; i++)
            {
                var offset = manual.Length == count - 1 ? manual[i]
                    : extent * (reverse ? count - 1 - i : i + 1) / count - t / 2;
                offset = Math.Clamp(offset, 0, Math.Max(0, extent - t));
                yield return vertical ? new RectangleF(offset, 0, t, h) : new RectangleF(0, offset, w, t);
            }
        }
    }

    public static (float Horizontal, float Vertical) Stroke(EzpxRasterShape shape) =>
        (Number(shape.Element?.Element("HStroke"), 1), Number(shape.Element?.Element("VStroke"), 1));

    public static IEnumerable<RectangleF> Dividers(EzpxRasterShape shape) => Layout(shape.Width, shape.Height,
        TableCount(shape.Element!, "Row"), TableCount(shape.Element!, "Column"), Number(shape.Element!.Attribute("LineThick"), 4),
        shape.Direction.ToString(), ManualOffsets(shape.Element!, true), ManualOffsets(shape.Element!, false));

    private static int TableCount(XElement shape, string key) => (int)Math.Clamp(Number(shape.Attribute(key), 2), 1, MaxRowsOrColumns);

    /// <summary>После изменения рамки или числа ячеек обновить нативные дочерние Line.</summary>
    internal static void Sync(XElement shape, float dx, float dy)
    {
        int rows = TableCount(shape, "Row"), columns = TableCount(shape, "Column");
        var x = Number(shape.Attribute("X")); var y = Number(shape.Attribute("Y"));
        var direction = (string?)shape.Attribute("Direction");
        var manualRows = ManualOffsets(shape, true);
        var manualColumns = ManualOffsets(shape, false);
        Shift(manualRows, QuarterTurn(direction) ? dx : dy);
        Shift(manualColumns, QuarterTurn(direction) ? dy : dx);
        var lines = Layout(Number(shape.Element("Width")), Number(shape.Element("Height")), rows, columns,
            Number(shape.Attribute("LineThick"), 4), direction, manualRows, manualColumns).ToArray();
        Update("Horizontal_line", "MoveLineH", lines.Take(rows - 1), manualRows.Length == rows - 1 && rows > 1);
        Update("Vertical_line", "MoveLineV", lines.Skip(rows - 1), manualColumns.Length == columns - 1 && columns > 1);

        static void Shift(float[] offsets, float delta)
        {
            for (int i = 0; i < offsets.Length; i++) offsets[i] += delta;
        }

        void Update(string name, string flag, IEnumerable<RectangleF> rects, bool manual)
        {
            if (shape.Element(name) is not { } array) { array = new XElement(name); shape.Add(array); }
            var existing = array.Elements("Line").ToArray();
            var next = rects.Select((r, i) =>
            {
                var line = i < existing.Length ? new XElement(existing[i]) : new XElement("Line",
                    new XElement("Name", "L"), new XElement("lineShape", "FillRect"), new XElement("Operation", 111));
                line.SetAttributeValue("X", EzpxXml.Num(x + r.X));
                line.SetAttributeValue("Y", EzpxXml.Num(y + r.Y));
                line.SetElementValue("Width", EzpxXml.Num(r.Width));
                line.SetElementValue("Height", EzpxXml.Num(r.Height));
                return line;
            }).ToArray();
            array.ReplaceNodes(next);
            shape.SetAttributeValue(flag, manual);
        }
    }
}
