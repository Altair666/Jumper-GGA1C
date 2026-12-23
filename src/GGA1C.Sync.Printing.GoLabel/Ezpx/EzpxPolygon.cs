using System.Drawing;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public static class EzpxPolygon
{
    public static IReadOnlyDictionary<string, string> Types { get; } =
        new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(new Dictionary<string, string>
        {
            ["Diamond"] = "Ромб", ["TriangleUp"] = "Треугольник вверх", ["TriangleDown"] = "Треугольник вниз",
            ["TriangleLeft"] = "Треугольник влево", ["TriangleRight"] = "Треугольник вправо",
        });

    // BaseShapeForm.CboRotate writes ShapeType, not GraphicShape.Direction.
    public static IReadOnlyList<(int Degrees, string ShapeType)> TriangleRotations { get; } =
        [(0, "TriangleUp"), (90, "TriangleRight"), (180, "TriangleDown"), (270, "TriangleLeft")];

    public static bool IsTriangle(string shapeType) => TriangleRotations.Any(rotation => rotation.ShapeType == shapeType);

    public static Point[] Vertices(string type, int x, int y, int w, int h) => type switch
    {
        "Diamond" => [new(x, y + h / 2), new(x + w / 2, y), new(x + w, y + h / 2), new(x + w / 2, y + h)],
        "TriangleUp" => [new(x + w / 2, y), new(x, y + h), new(x + w, y + h)],
        "TriangleDown" => [new(x, y), new(x + w, y), new(x + w / 2, y + h)],
        "TriangleLeft" => [new(x + w, y), new(x, y + h / 2), new(x + w, y + h)],
        "TriangleRight" => [new(x, y), new(x + w, y + h / 2), new(x, y + h)],
        _ => throw new NotSupportedException($"Неизвестный вид VarShape: {type}"),
    };
}
