using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Нативные ограничения общей секции UC_Base. Положение — в точках принтера.</summary>
public static class EzpxObjectProperties
{
    public const string ItemLabelCaption = "Имя";
    public const string XCaption = "X-координата";
    public const string YCaption = "Y-координата";
    public const string LockCaption = "Блок";
    public const string NoPrintCaption = "Не печатать";

    public static float PositionMaximum(EzpxSetup setup, bool horizontal) => horizontal
        ? 20 * setup.LabelWidth * Units.DotPerMm(setup.Dpi)
        : 20 * setup.LabelLength * (setup.UnitType == Unit.Dot ? 1 : Units.DotPerMm(setup.Dpi));

    public static bool AllowsNegativePosition(EzpxShape shape) => shape is EzpxGraphic { TypeName: "Image" }
        && shape.Element?.Element("LoadToDevice")?.Value is not ("true" or "1");

    public static float PositionMinimum(EzpxShape shape, bool horizontal) => AllowsNegativePosition(shape)
        ? -(horizontal ? ((EzpxGraphic)shape).BoundRect.Width : ((EzpxGraphic)shape).BoundRect.Height)
        : 0;

    public static void CheckPosition(EzpxSetup setup, EzpxShape shape, float value, bool horizontal)
    {
        if (!float.IsFinite(value) || value < PositionMinimum(shape, horizontal) || value > PositionMaximum(setup, horizontal))
            throw new InvalidOperationException($"{(horizontal ? XCaption : YCaption)} вне допустимого диапазона объекта.");
    }

    public static bool CanHaveTextData(EzpxShape shape) => shape is EzpxGraphic
        and not EzpxRasterShape { IsGraphic: false } and not { TypeName: "Image" or "RFIDCode" };

    public static bool HasLinkedData(EzpxGraphic shape) =>
        shape is EzpxBarCode && shape.Element?.Element("ItemInfoList")?.Elements("Item").ToArray() is { Length: > 0 } items
            && (items.Length > 1 || (string?)items[0].Element("ItemSymbol") != "1")
        || shape.Element?.Element("ItemInfoList")?.Elements("Item").Elements("LinkItemLabel")
            .Any(e => !string.IsNullOrEmpty(e.Value)) == true
        || shape.Data.Split("^V", StringSplitOptions.None).Skip(1).Any(code =>
            int.TryParse(code.AsSpan(0, Math.Min(code.Length, 2)), System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out var index)
            && index >= EzpxLabel.MaxVariable - EzpxLabel.LinkedVariable && index < EzpxLabel.MaxVariable);
}
