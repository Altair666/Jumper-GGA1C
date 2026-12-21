using System.Drawing;
using System.Globalization;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Нативные настройки Image. BitmapCmd, источник файла и привязки не редактируются.</summary>
public static class EzpxImageProperties
{
    public const string FixedRatio = "FixedRatio";
    public const string Flip = "RotationFlip";
    public const string Inverse = "Binverse";
    public const string Dither = "DitherType";
    public const string Angle = "Angle";
    public const int AngleMaximum = 359;
    public const int MaxRasterSideDots = 32767;
    public const int MaxRasterPixels = 16_000_000;
    public const string FixedRatioCaption = "Фиксированное соотношение сторон";
    public const string FlipCaption = "Отразить";
    public const string InverseCaption = "Инверсия цвета";
    public const string DitherCaption = "Полутона";
    public const string AngleCaption = "Повернуть";

    // Порядок из UC_Image; подписи отражения уточнены в редакторе. Угол — из CustomAngleSlider.
    public static IReadOnlyList<(string Value, string Caption)> Flips { get; } = Array.AsReadOnly(new[]
    {
        ("RotateNoneFlipNone", "Нет"), ("RotateNoneFlipX", "По горизонтали"),
        ("Rotate180FlipX", "По вертикали"), ("Rotate180FlipNone", "По горизонтали и вертикали"),
    });

    public static IReadOnlyList<(string Value, string Caption)> Dithers { get; } = Array.AsReadOnly(new[]
    {
        ("Default", "Дефолт"), ("Clustered", "Кластеризованный"),
        ("Dispersed", "Рассеянный"), ("Diffusion", "Распространение"),
    });

    public static bool IsDeviceImage(EzpxShape shape) => IsTrue((string?)shape.Element?.Element("LoadToDevice"));
    public static bool KeepsRatio(XElement? element) => (string?)element?.Attribute(FixedRatio) is not ("false" or "0");
    public static bool IsTrue(string? value) => value is "true" or "1";

    public static Dictionary<string, string> Read(EzpxShape shape)
    {
        if (shape.TypeName != "Image" || shape.Element is not { } e) return [];
        return new()
        {
            [FixedRatio] = KeepsRatio(e) ? "true" : "false",
            [Flip] = (string?)e.Element(Flip) switch
            {
                null or "0" or "Rotate180FlipXY" => "RotateNoneFlipNone",
                "4" or "Rotate180FlipY" => "RotateNoneFlipX",
                "6" or "RotateNoneFlipY" => "Rotate180FlipX",
                "2" or "RotateNoneFlipXY" => "Rotate180FlipNone",
                var value => value,
            },
            [Inverse] = IsTrue((string?)e.Element(Inverse)) ? "true" : "false",
            [Dither] = (string?)e.Element(Dither) ?? "Default",
            [Angle] = EzpxXml.Num(ReadAngle((string?)e.Element(Angle))),
        };
    }

    public static float ReadAngle(string? value) =>
        float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var angle) && float.IsFinite(angle) ? angle : 0;

    public static string? Check(string key, string value) => key switch
    {
        FixedRatio or Inverse when value is "true" or "false" => null,
        Flip when Flips.Any(o => o.Value == value) => null,
        Dither when Dithers.Any(o => o.Value == value) => null,
        Angle when int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var angle) && angle is >= 0 and <= AngleMaximum => null,
        Angle => $"Введите целый угол от 0 до {AngleMaximum}°.",
        _ => "Недопустимое свойство картинки или его значение.",
    };

    public static string? CheckRasterSize(float width, float height) =>
        !float.IsFinite(width) || !float.IsFinite(height) || width < 1 || height < 1
        || width > MaxRasterSideDots || height > MaxRasterSideDots || width * height > MaxRasterPixels
            ? "Недопустимый размер растра." : null;

    internal static void Apply(EzpxShape shape, IReadOnlyDictionary<string, string> patch)
    {
        if (shape.TypeName != "Image" || shape.Element is not { } e)
            throw new InvalidOperationException("У выбранного объекта нет свойств картинки.");
        if (IsDeviceImage(shape))
            throw new InvalidOperationException("Настройки картинки из памяти принтера недоступны.");
        var previous = Read(shape);
        var changes = patch.Where(p => previous.GetValueOrDefault(p.Key) != p.Value).ToArray();
        foreach (var (key, value) in changes)
            if (Check(key, value) is { } problem) throw new InvalidOperationException(problem);
        foreach (var (key, value) in changes)
        {
            if (key == FixedRatio) e.SetAttributeValue(key, value);
            else e.SetElementValue(key, value);
        }
    }

    // ImageAccess.RotateImage: отдельно точные четверти, иначе целочисленная геометрия
    // трёх точек GDI+ в каждой четверти. Размер нужен и для штатного подбора BoundRect.
    internal static (Size Size, int QuarterTurns, Point[]? Points) Rotation(int width, int height, float angle)
    {
        if (angle > 360) angle %= 360;
        if (angle <= 0.1) return (new(width, height), 0, null);
        if ((double)angle is > 89.95 and < 90.05) return (new(height, width), 1, null);
        if ((double)angle is > 179.95 and < 180.05) return (new(width, height), 2, null);
        if ((double)angle is > 269.95 and < 270.05) return (new(height, width), 3, null);

        var radians = angle * Math.PI / 180;
        var sin = Math.Abs(Math.Sin(radians));
        var cos = Math.Abs(Math.Cos(radians));
        var a = cos * width;
        var b = sin * width;
        var c = cos * height;
        var d = sin * height;
        int w = (int)Math.Ceiling(a + d), h = (int)Math.Ceiling(c + b);
        Point[] points = angle switch
        {
            < 90 => [new((int)d, 0), new(w, (int)b), new(0, (int)c)],
            < 180 => [new(w, (int)c), new((int)d, h), new((int)a, 0)],
            < 270 => [new((int)a, h), new(0, (int)c), new(w, (int)b)],
            _ => [new(0, (int)b), new((int)a, 0), new((int)d, h)],
        };
        return (new(w, h), -1, points);
    }

    public static (float Width, float Height) BoundsAfterRotation(
        int sourceWidth, int sourceHeight, float width, float height, float previousAngle, float angle)
    {
        var before = Rotation(sourceWidth, sourceHeight, previousAngle).Size;
        var after = Rotation(sourceWidth, sourceHeight, angle).Size;
        var scale = Math.Max(width / before.Width, height / before.Height);
        return (after.Width * scale, after.Height * scale);
    }
}
