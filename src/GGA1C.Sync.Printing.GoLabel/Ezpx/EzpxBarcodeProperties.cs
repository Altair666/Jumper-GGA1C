using System.Drawing;
using System.Xml;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public sealed record EzpxBarcodeSettings(int Rotation, string Alignment, bool BuiltinFont, float OffsetDots,
    string FontFamily, float FontPoints, int FontStyle, string? Symbology = null);

/// <summary>Нативная символика UC_Barcode_1D и настройки перенесённых кодеров.</summary>
public static class EzpxBarcodeProperties
{
    public const float MinimumOffset = 1f;
    public const float MaximumOffset = 100f;
    public const float MaximumFontPoints = 500f; // Global.MaxFontSize в диалоге GoLabelFontDialog.

    public static bool Supports(BarCodeType type) => type is BarCodeType.Code39 or BarCodeType.Code39Extended;

    public static EzpxBarcodeSettings Read(EzpxBarCode barcode) => new(
        (int)barcode.Direction * 90, barcode.CaptionAlignment.ToString(), barcode.BuiltinFont, barcode.Offset,
        barcode.CaptionFont.Family, barcode.CaptionFont.Size, (int)barcode.CaptionFont.Style, barcode.Symbology.ToString());

    internal static void Apply(EzpxShape shape, XElement e, EzpxBarcodeSettings next)
    {
        if (shape is not EzpxBarCode barcode)
            throw new InvalidOperationException("Настройки штрихкода относятся только к объекту BarCode.");
        var before = Read(barcode);
        next = next with { Symbology = next.Symbology ?? before.Symbology };
        if (next == before) return;

        var symbology = barcode.Symbology;
        if (next.Symbology != before.Symbology && !EzpxBarcodeSymbologies.TryParse(next.Symbology, out symbology))
            throw new InvalidOperationException("Неизвестная символика одномерного штрихкода.");

        // Смена типа не переписывает свойства, даже если специальные настройки этого типа не редактируются.
        if ((next with { Symbology = before.Symbology }) == before)
        {
            WriteSymbology();
            return;
        }
        if (!EzpxBarcodeDimensions.CanEdit(barcode))
            throw new InvalidOperationException("Оформление этого штрихкода не поддерживается редактором.");

        if (next.Rotation is not (0 or 90 or 180 or 270))
            throw new InvalidOperationException("Недопустимый поворот штрихкода.");
        if (!Enum.TryParse<CaptionType>(next.Alignment, out var alignment) || alignment.ToString() != next.Alignment
            || !Enum.IsDefined(alignment))
            throw new InvalidOperationException("Недопустимое выравнивание подписи штрихкода.");
        if (next.OffsetDots != before.OffsetDots && (!float.IsFinite(next.OffsetDots)
            || next.OffsetDots is < MinimumOffset or > MaximumOffset))
            throw new InvalidOperationException("Компенсация системной подписи должна быть от 1 до 100 точек.");
        bool fontChanged = next.FontFamily != before.FontFamily || next.FontPoints != before.FontPoints || next.FontStyle != before.FontStyle;
        if (fontChanged && (string.IsNullOrWhiteSpace(next.FontFamily)
            || next.FontFamily.IndexOfAny([',', '\r', '\n']) >= 0 || !float.IsFinite(next.FontPoints)
            || next.FontPoints is <= 0 or > MaximumFontPoints || next.FontStyle is < 0 or > 15))
            throw new InvalidOperationException("Недопустимый системный шрифт штрихкода.");
        if (fontChanged && OperatingSystem.IsWindows())
        {
            using var font = new FontFamily(next.FontFamily);
            if (!font.IsStyleAvailable((FontStyle)(next.FontStyle & 3)))
                throw new InvalidOperationException("У системного шрифта нет выбранного начертания.");
        }

        WriteSymbology();
        if (next.Rotation != before.Rotation)
        {
            barcode.Direction = (Orientation)(next.Rotation / 90);
            e.SetAttributeValue("Direction", barcode.Direction.ToString());
        }
        if (alignment != barcode.CaptionAlignment)
            e.SetAttributeValue("CaptionAlignment", (barcode.CaptionAlignment = alignment).ToString());
        if (next.BuiltinFont != before.BuiltinFont)
            e.SetAttributeValue("bBuiltinFont", XmlConvert.ToString(barcode.BuiltinFont = next.BuiltinFont));
        if (next.OffsetDots != before.OffsetDots)
            e.SetAttributeValue("Offset", EzpxXml.Num(barcode.Offset = next.OffsetDots));
        if (fontChanged)
        {
            var style = (FontStyle)next.FontStyle;
            barcode.CaptionFont = (next.FontFamily, next.FontPoints, style);
            var flags = (style.HasFlag(FontStyle.Bold) ? "B" : "") + (style.HasFlag(FontStyle.Italic) ? "I" : "")
                + (style.HasFlag(FontStyle.Strikeout) ? "S" : "") + (style.HasFlag(FontStyle.Underline) ? "U" : "");
            // GoLabel хранит FontCmd в одной строке с размером в пунктах, затем CRLF.
            e.SetAttributeValue("FontCmd", $"{next.FontFamily},{EzpxXml.Num(next.FontPoints)}{(flags == "" ? "" : "," + flags)}\r\n");
        }

        void WriteSymbology()
        {
            if (symbology != barcode.Symbology)
                e.SetAttributeValue("Symbology", (barcode.Symbology = symbology).ToString());
        }
    }

    public static string AlignmentCaption(CaptionType value) => value switch
    {
        CaptionType.None => "Никто",
        CaptionType.BottomAndLeft => "Слева, снизу",
        CaptionType.TopAndLeft => "Слева, сверху",
        CaptionType.BottomAndCenter => "В центре, внизу",
        CaptionType.TopAndCenter => "В центре, вверху",
        CaptionType.BottomAndRight => "Справа, снизу",
        CaptionType.TopAndRight => "Вправо, вверху",
        CaptionType.BottomAndJustify => "По ширине, снизу",
        CaptionType.TopAndJustify => "Выровнять, Сверху",
        _ => throw new ArgumentOutOfRangeException(nameof(value)),
    };
}
