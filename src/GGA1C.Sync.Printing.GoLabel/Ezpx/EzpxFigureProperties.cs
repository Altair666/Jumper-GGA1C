using System.Drawing.Drawing2D;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public enum FigureFieldKind { Length, Radius, Toggle, Dash, Hatch, Background, Operation, Count, TriangleRotation }

public sealed record FigureField(string Key, string Caption, FigureFieldKind Kind, string Default,
    bool Attribute = false, string? DependsOn = null);

/// <summary>Поля нативных панелей фигур. Составные поля сохраняются в штатные свойства EZPX.</summary>
public static class EzpxFigureProperties
{
    public const string Width = "Ширина", Height = "Высота", Length = "Длина", Thickness = "Толщина";
    public const string DefaultStroke = "2";
    public const string Basic = "Базовый параметр", White = "белый", Black = "Черный";
    public const string Overwrite = "Перезаписать перекрывающиеся объекты";
    public const string Invert = "Антибелые перекрывающиеся объекты";

    private static readonly FigureField[] Box =
    [
        new("HStroke", "Верхние && Нижние края", FigureFieldKind.Length, "1"),
        new("VStroke", "Левый && Правый край", FigureFieldKind.Length, "1"),
    ];
    private static readonly FigureField[] Line = [new("Operation", "Стиль печати", FigureFieldKind.Operation, "111")];
    private static readonly FigureField[] Painted =
    [
        new("Stroke", "Толщина границы", FigureFieldKind.Length, DefaultStroke, DependsOn: "bStroke"),
        new("bStroke", "Стиль границы", FigureFieldKind.Toggle, "true", Attribute: true),
        new("DashStyle", "Стиль границы", FigureFieldKind.Dash, "Solid", DependsOn: "bStroke"),
        new("bFill", "Стиль заливки", FigureFieldKind.Toggle, "true", Attribute: true),
        new("Style", "Стиль заливки", FigureFieldKind.Hatch, "LargeGrid", Attribute: true, DependsOn: "bFill"),
        new("iBackground_color", "Цвет заливки", FigureFieldKind.Background, "4294967295", DependsOn: "bFill"),
    ];
    private static readonly FigureField[] Rounded = [.. Painted,
        new("ArcRadius", "Радиус", FigureFieldKind.Radius, "9", DependsOn: "bStroke")];

    public static IReadOnlyList<FigureField> Fields(string type) => type switch
    {
        "QRectangle" => Box,
        "Line" => Line,
        "Ellipse" => Painted,
        "VarShape" => Polygon,
        "TableForm" => Table,
        "RoundRect" => Rounded,
        _ => [],
    };

    private static readonly FigureField[] Polygon =
        [new("ShapeType", "Поворот", FigureFieldKind.TriangleRotation, "Diamond"), .. Painted];
    public const string TableBorder = "BorderStroke";
    private static readonly FigureField[] Table = [
        new(TableBorder, "Толщина внешней рамки", FigureFieldKind.Length, "1"),
        new("Row", "Строки", FigureFieldKind.Count, "2", Attribute: true),
        new("Column", "Столбцы", FigureFieldKind.Count, "2", Attribute: true),
        new("LineThick", "Толщина разделителей", FigureFieldKind.Radius, "4", Attribute: true)];

    public static bool IsPainted(string type) => type is "Ellipse" or "RoundRect" or "VarShape";
    public static IReadOnlyList<DashStyle> Dashes { get; } = [DashStyle.Solid, DashStyle.Dash, DashStyle.Dot,
        DashStyle.DashDot, DashStyle.DashDotDot];
    public static IReadOnlyList<string> Hatches { get; } = Enumerable.Range(0, 53)
        .Select(i => i switch
        {
            0 => nameof(HatchStyle.Horizontal),
            (int)HatchStyle.LargeGrid => nameof(HatchStyle.LargeGrid),
            52 => nameof(HatchStyle.SolidDiamond),
            _ => ((HatchStyle)i).ToString(),
        }).ToArray();
    public static float[] DashPattern(DashStyle dash) => dash switch
    {
        DashStyle.Dash => [3, 1], DashStyle.Dot => [1, 1], DashStyle.DashDot => [3, 1, 1, 1],
        DashStyle.DashDotDot => [3, 1, 1, 1, 1, 1], _ => [],
    };

    public static (float Min, float Max) Range(FigureField field, float width, float height) => field.Key switch
    {
        "HStroke" => (1, MathF.Floor(height / 2)),
        "VStroke" => (1, MathF.Floor(width / 2)),
        TableBorder => (1, MathF.Floor(Math.Min(width, height) / 2)),
        "Stroke" => (1, Math.Clamp(MathF.Floor(Math.Min(width, height) / 2), 0, 99)),
        "ArcRadius" => (1, 99),
        "LineThick" => (1, Math.Clamp(MathF.Floor(Math.Min(width, height) / 2), 0, 99)),
        _ => throw new ArgumentOutOfRangeException(nameof(field)),
    };

    public static float SizeMaximum(EzpxSetup setup, bool horizontal) =>
        MathF.Floor(EzpxObjectProperties.PositionMaximum(setup, horizontal) / 20);

    public const float MinimumSizeDots = 1;

    public static string? CheckSize(float dots, float maximum) => float.IsFinite(dots) && dots >= MinimumSizeDots && dots <= maximum
        ? null : $"Допустимо от {MinimumSizeDots} до {maximum} точек.";

    public static string SizeCaption(string? orientation, bool horizontal) => orientation switch
    {
        "HLine" => horizontal ? Length : Thickness,
        "VLine" => horizontal ? Thickness : Length,
        _ => horizontal ? Width : Height,
    };

    public static string? Check(FigureField field, string value, float width, float height)
    {
        if (field.Kind is FigureFieldKind.Length or FigureFieldKind.Radius)
        {
            var (min, max) = Range(field, width, height);
            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var dots)
                && float.IsFinite(dots) && dots >= min && dots <= max
                && (field.Kind != FigureFieldKind.Radius || dots == MathF.Truncate(dots))) return null;
            return max < min ? "Для этой толщины увеличьте размер фигуры."
                : $"Допустимо от {min} до {max} точек.";
        }
        var valid = field.Kind switch
        {
            FigureFieldKind.Toggle => value is "true" or "false",
            FigureFieldKind.Dash => Dashes.Any(d => d.ToString() == value),
            FigureFieldKind.Hatch => Hatches.Contains(value),
            FigureFieldKind.Background => value is "0" or "4294967295",
            FigureFieldKind.Count => int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var n)
                && n >= 1 && n <= EzpxTable.MaxRowsOrColumns,
            FigureFieldKind.TriangleRotation => EzpxPolygon.IsTriangle(value),
            FigureFieldKind.Operation => value is "111" or "101",
            _ => false,
        };
        return valid ? null : "Недопустимый вариант.";
    }

    public static Dictionary<string, string> Read(EzpxShape shape)
    {
        var values = Fields(shape.TypeName).ToDictionary(f => f.Key, f => Read(shape, f));
        // В импортированном EZPX края могут различаться: оставляем исходный контур до правки рамки.
        if (shape.TypeName == "TableForm")
            foreach (var side in Box)
                values[side.Key] = Read(shape, side);
        return values;
    }

    private static string Read(EzpxShape shape, FigureField field)
    {
        var key = field.Key == TableBorder ? "VStroke" : field.Key;
        var raw = field.Attribute ? (string?)shape.Element?.Attribute(key) : (string?)shape.Element?.Element(key);
        if (raw is null) return field.Default;
        return field.Kind switch
        {
            FigureFieldKind.Length or FigureFieldKind.Radius => EzpxXml.Num(XmlConvert.ToSingle(raw)),
            FigureFieldKind.Toggle => XmlConvert.ToString(XmlConvert.ToBoolean(raw)),
            FigureFieldKind.Hatch when raw == "Cross" => "LargeGrid",
            FigureFieldKind.Background => raw == "0" ? "0" : "4294967295",
            FigureFieldKind.Operation when shape is EzpxLine line => ((int)line.Operation).ToString(CultureInfo.InvariantCulture),
            _ => raw,
        };
    }

    internal static void Apply(EzpxShape shape, IReadOnlyDictionary<string, string> patch, float width, float height)
    {
        var fields = Fields(shape.TypeName);
        var delta = new List<(FigureField Field, string Value)>();
        foreach (var (key, value) in patch)
        {
            var field = fields.FirstOrDefault(f => f.Key == key)
                ?? throw new InvalidOperationException($"Свойство «{key}» не относится к этому объекту.");
            var previous = Read(shape, field);
            if (value == previous) continue;
            if (field.Kind == FigureFieldKind.TriangleRotation && !EzpxPolygon.IsTriangle(previous))
                throw new InvalidOperationException("Поворот доступен только для треугольника.");
            if (Check(field, value, width, height) is { } problem)
                throw new InvalidOperationException($"{field.Caption}: {problem}");
            var canonical = field.Kind switch
            {
                FigureFieldKind.Radius => XmlConvert.ToString((int)float.Parse(value, CultureInfo.InvariantCulture)),
                FigureFieldKind.Length => EzpxXml.Num(float.Parse(value, CultureInfo.InvariantCulture)),
                _ => value,
            };
            if (canonical != previous) delta.Add((field, canonical));
        }
        var element = shape.Element!;
        foreach (var (field, value) in delta)
        {
            if (field.Key == TableBorder)
            {
                element.SetElementValue("HStroke", value);
                element.SetElementValue("VStroke", value);
                continue;
            }
            if (field.Attribute) element.SetAttributeValue(field.Key, value);
            else element.SetElementValue(field.Key, value);
            if (shape is EzpxRectangle rect)
            {
                if (field.Key == "HStroke") rect.HStroke = XmlConvert.ToSingle(value);
                else if (field.Key == "VStroke") rect.VStroke = XmlConvert.ToSingle(value);
            }
            if (shape is EzpxLine line) line.Operation = (char)XmlConvert.ToInt32(value);
        }
    }
}
