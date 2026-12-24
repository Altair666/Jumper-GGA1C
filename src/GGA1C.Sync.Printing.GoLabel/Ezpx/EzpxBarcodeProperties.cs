using System.Drawing;
using System.Xml;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public sealed record EzpxBarcodeSettings(int Rotation, string Alignment, bool BuiltinFont, float OffsetDots,
    string FontFamily, float FontPoints, int FontStyle, string? Symbology = null,
    string? Subset = null, string? CheckDigit = null, int? BearerStyle = null, int? BearerWidth = null,
    int? QuietZone = null, bool? CustomGuardBar = null, float? GuardHeight = null,
    bool? BuiltinFontSize = null, bool? IsbtAutoChecksum = null, int? BoxThickness = null,
    bool? CenterOnPrint = null, bool? RemoveSerialPadding = null);

/// <summary>Нативная символика UC_Barcode_1D и настройки перенесённых кодеров.</summary>
public static class EzpxBarcodeProperties
{
    public const float MinimumOffset = 1f;
    public const float MaximumOffset = 100f;
    public const float MaximumFontPoints = 500f; // Global.MaxFontSize в диалоге GoLabelFontDialog.

    public static bool Supports(BarCodeType type) => Enum.IsDefined(type);

    public static EzpxBarcodeSettings Read(EzpxBarCode barcode) => new(
        (int)barcode.Direction * 90, barcode.CaptionAlignment.ToString(), barcode.BuiltinFont, barcode.Offset,
        barcode.CaptionFont.Family, barcode.CaptionFont.Size, (int)barcode.CaptionFont.Style, barcode.Symbology.ToString(),
        barcode.Code128Subset.ToString(), barcode.CheckDigitType.ToString(), barcode.BearerBarStyle, barcode.BearerBarWidth,
        barcode.QuietZoneWidth, barcode.CustomizeGuardBar, barcode.GuardBarHeight, barcode.SetBuiltinFontSize,
        barcode.IsbtAutoChecksum, barcode.BoxThickness, barcode.PageAlignment == PageAlignment.Center, barcode.RemovePreZeroAndEmpty);

    internal static void Apply(EzpxShape shape, XElement e, EzpxBarcodeSettings next)
    {
        if (shape is not EzpxBarCode barcode)
            throw new InvalidOperationException("Настройки штрихкода относятся только к объекту BarCode.");
        var before = Read(barcode);
        next = next with
        {
            Symbology = next.Symbology ?? before.Symbology,
            Subset = next.Subset ?? before.Subset, CheckDigit = next.CheckDigit ?? before.CheckDigit,
            BearerStyle = next.BearerStyle ?? before.BearerStyle, BearerWidth = next.BearerWidth ?? before.BearerWidth,
            QuietZone = next.QuietZone ?? before.QuietZone, CustomGuardBar = next.CustomGuardBar ?? before.CustomGuardBar,
            GuardHeight = next.GuardHeight ?? before.GuardHeight, BuiltinFontSize = next.BuiltinFontSize ?? before.BuiltinFontSize,
            IsbtAutoChecksum = next.IsbtAutoChecksum ?? before.IsbtAutoChecksum,
            BoxThickness = next.BoxThickness ?? before.BoxThickness, CenterOnPrint = next.CenterOnPrint ?? before.CenterOnPrint,
            RemoveSerialPadding = next.RemoveSerialPadding ?? before.RemoveSerialPadding,
        };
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

        ValidateSpecial(symbology, before, next);
        WriteSymbology();
        if (next.Subset != before.Subset)
            e.SetAttributeValue("Code128Subset", (barcode.Code128Subset = Enum.Parse<Code128Subset>(next.Subset!)).ToString());
        if (next.CheckDigit != before.CheckDigit)
            e.SetElementValue("CheckDigitType", (barcode.CheckDigitType = Enum.Parse<CheckDigitType>(next.CheckDigit!)).ToString());
        if (next.BearerStyle != before.BearerStyle) e.SetAttributeValue("BearerBarStyle", barcode.BearerBarStyle = next.BearerStyle!.Value);
        if (next.BearerWidth != before.BearerWidth) e.SetAttributeValue("BearerBarWidth", barcode.BearerBarWidth = next.BearerWidth!.Value);
        if (next.QuietZone != before.QuietZone) e.SetAttributeValue("QuietZoneWidth", barcode.QuietZoneWidth = next.QuietZone!.Value);
        if (next.CustomGuardBar != before.CustomGuardBar) e.SetElementValue("CustomizeGuardBar", barcode.CustomizeGuardBar = next.CustomGuardBar!.Value);
        if (next.GuardHeight != before.GuardHeight) e.SetElementValue("GuardBarHeight", EzpxXml.Num(barcode.GuardBarHeight = next.GuardHeight!.Value));
        if (next.BuiltinFontSize != before.BuiltinFontSize) e.SetAttributeValue("bSetBuiltinFontSize", barcode.SetBuiltinFontSize = next.BuiltinFontSize!.Value);
        if (next.IsbtAutoChecksum != before.IsbtAutoChecksum) e.SetElementValue("ISBT_AutoCheckSum", barcode.IsbtAutoChecksum = next.IsbtAutoChecksum!.Value);
        if (next.CenterOnPrint != before.CenterOnPrint)
            e.SetAttributeValue("PageAlignment", (barcode.PageAlignment = next.CenterOnPrint == true ? PageAlignment.Center : PageAlignment.None).ToString());
        if (next.RemoveSerialPadding != before.RemoveSerialPadding)
            e.SetElementValue("bRemovePreZeroAndEmpty", barcode.RemovePreZeroAndEmpty = next.RemoveSerialPadding!.Value);
        if (next.BoxThickness != before.BoxThickness) e.SetElementValue("BoxThickness", barcode.BoxThickness = next.BoxThickness!.Value);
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

    private static void ValidateSpecial(BarCodeType type, EzpxBarcodeSettings before, EzpxBarcodeSettings after)
    {
        if (after.Subset != before.Subset && (type != BarCodeType.Code128Subset || after.Subset is not ("A" or "B" or "C")))
            throw new InvalidOperationException("Выберите набор A, B или C для Code 128 Subset.");
        if (after.CheckDigit != before.CheckDigit && (!HasCheckDigit(type)
            || after.CheckDigit is not ("MOD_43" or "UCC_MOD_10" or "MSI_MOD_10" or "UNISON_MOD_10")))
            throw new InvalidOperationException("Недопустимый алгоритм контрольной цифры.");
        if ((after.BearerStyle != before.BearerStyle || after.BearerWidth != before.BearerWidth || after.QuietZone != before.QuietZone)
            && (type != BarCodeType.DUN14 || after.BearerStyle is < 0 or > 3 || after.BearerWidth is < 0 or > 99 || after.QuietZone is < 0 or > 99))
            throw new InvalidOperationException("Недопустимые параметры рамки и свободной зоны.");
        if ((after.CustomGuardBar != before.CustomGuardBar || after.GuardHeight != before.GuardHeight)
            && (!EzpxBarcodeData.IsRetail(type) || after.GuardHeight is not { } guard || !float.IsFinite(guard) || guard is < 0 or > 800 || guard != MathF.Truncate(guard)))
            throw new InvalidOperationException("Недопустимая высота ограничительных линий.");
        if (after.BuiltinFontSize != before.BuiltinFontSize && type is not (BarCodeType.EAN128 or BarCodeType.ISBT))
            throw new InvalidOperationException("Размер встроенного шрифта изменяется только для EAN-128 и ISBT.");
        if (after.BoxThickness != before.BoxThickness && (type != BarCodeType.ISBT || after.BoxThickness is < 1 or > 72))
            throw new InvalidOperationException("Толщина рамки ISBT должна быть от 1 до 72 точек.");
        if (after.IsbtAutoChecksum != before.IsbtAutoChecksum && type != BarCodeType.ISBT)
            throw new InvalidOperationException("Автоматическая контрольная сумма относится только к ISBT.");
    }

    public static bool HasCheckDigit(BarCodeType type) => EzpxBarcodeData.HasCode39CheckDigit(type) || type == BarCodeType.Code128CheckDigit;
    public static bool IsRetail(BarCodeType type) => EzpxBarcodeData.IsRetail(type);
    public static bool HasBuiltinSize(BarCodeType type) => type is BarCodeType.EAN128 or BarCodeType.ISBT;

    public static bool AllowsCaption(CaptionType caption, BarCodeType type) => type switch
    {
        BarCodeType.FIM => caption == CaptionType.None,
        BarCodeType.Planet or BarCodeType.PostNet => caption is CaptionType.None or CaptionType.BottomAndLeft
            or CaptionType.BottomAndCenter or CaptionType.BottomAndRight or CaptionType.BottomAndJustify,
        BarCodeType.ISBT => caption is CaptionType.None or CaptionType.BottomAndLeft or CaptionType.TopAndLeft
            or CaptionType.BottomAndCenter or CaptionType.TopAndCenter,
        BarCodeType.I2of5ShippingBearerBar => caption is not (CaptionType.BottomAndJustify or CaptionType.TopAndJustify),
        _ when IsRetail(type) => caption is CaptionType.None or CaptionType.BottomAndJustify or CaptionType.TopAndJustify,
        _ => true,
    };

    public static bool HasFontMode(BarCodeType type) => type is not (BarCodeType.ChinaPost or BarCodeType.Code11
        or BarCodeType.Code32 or BarCodeType.FIM or BarCodeType.Logmars or BarCodeType.Matrix2of5 or BarCodeType.MSI1Mod10
        or BarCodeType.MSI1Mod1110 or BarCodeType.MSI1NoCheck or BarCodeType.MSI2Mod10 or BarCodeType.Pharmacode
        or BarCodeType.Planet or BarCodeType.PostNet or BarCodeType.RPS128 or BarCodeType.Standard2of5 or BarCodeType.Telepen
        or BarCodeType.UCC128KMart or BarCodeType.UCC128RANDAN);

    public static CaptionType DefaultCaption(BarCodeType type) => type switch
    {
        BarCodeType.FIM => CaptionType.None,
        BarCodeType.Planet or BarCodeType.PostNet => CaptionType.BottomAndJustify,
        BarCodeType.ISBT => CaptionType.BottomAndCenter,
        _ when IsRetail(type) => CaptionType.BottomAndJustify,
        _ => CaptionType.BottomAndLeft,
    };

    public static IEnumerable<CaptionType> Captions(BarCodeType type) => type == BarCodeType.ISBT
        ? [CaptionType.None, CaptionType.TopAndCenter, CaptionType.BottomAndCenter, CaptionType.TopAndLeft, CaptionType.BottomAndLeft]
        : Enum.GetValues<CaptionType>().Where(caption => AllowsCaption(caption, type));

    public static bool HasWide(BarCodeType type) => !IsRetail(type) && HasFontMode(type)
        && type is not (BarCodeType.ISBT or BarCodeType.EAN128 or BarCodeType.UCC128);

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
