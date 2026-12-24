using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

internal enum BarHeight { Full, Short, Guard, Supplement }

internal readonly record struct BarcodeBar(int X, int Width, BarHeight Height);

/// <summary>Полосы в точках этикетки, без зависимостей от GDI или транспорта принтера.</summary>
internal sealed class BarcodePattern(int narrow, int wide)
{
    public int Narrow { get; } = narrow;
    public int Wide { get; } = wide;
    public List<BarcodeBar> Bars { get; } = [];
    public int Width { get; private set; }
    public (string Text, string Flags, string Check)? IsbtCaption { get; set; }
    public string Caption { get; set; } = "";
    public List<(string Text, int Center)> CaptionSegments { get; } = [];
    public string SupplementCaption { get; set; } = "";
    public int SupplementX { get; set; }
    public int BearerThickness { get; set; }
    public bool BearerFrame { get; set; }

    public void Bar(int width, BarHeight height = BarHeight.Full)
    {
        if (width <= 0) return;
        Bars.Add(new BarcodeBar(Width, width, height));
        Space(width);
    }

    public void Space(int width) => Width = checked(Width + width);

    // Чередующиеся полоса и пробел. Цифры в таблицах стандартов — число модулей.
    public void Runs(ReadOnlySpan<char> widths, bool variableRatio = false)
    {
        for (int i = 0; i < widths.Length; i++)
        {
            int w = variableRatio && widths[i] == '2' ? Wide : (widths[i] - '0') * Narrow;
            if (i % 2 == 0) Bar(w); else Space(w);
        }
    }

    public void Bits(ReadOnlySpan<char> bits, BarHeight height = BarHeight.Full, int module = 0)
    {
        int w = module == 0 ? Narrow : module;
        int start = 0;
        for (int i = 1; i <= bits.Length; i++)
        {
            if (i < bits.Length && bits[i] == bits[start]) continue;
            if (bits[start] == '1') Bar((i - start) * w, height); else Space((i - start) * w);
            start = i;
        }
    }
}

internal static partial class BarcodeEncoder
{
    public static BarcodePattern Encode(EzpxBarCode b, string data)
    {
        if (data.Length is 0 or > 4096 || EzpxBarcodeData.HasPrinterVariable(data))
            throw EzpxBarcodeData.Invalid(b.Symbology);
        var p = new BarcodePattern(Math.Clamp(b.NarrowInPixel, 1, 1200), Math.Clamp(b.WidthInPixel, 2, 2400));
        switch (b.Symbology)
        {
            case BarCodeType.Code39 or BarCodeType.Code39Start or BarCodeType.Code39Extended or BarCodeType.Code39CheckDigit
                or BarCodeType.Code39ExtendedCheckDigit or BarCodeType.Code39CheckDigitStart or BarCodeType.Logmars
                or BarCodeType.Code32 or BarCodeType.HIBC:
                Code39Raster.Encode(b, data, p);
                break;
            case >= BarCodeType.EAN8 and <= BarCodeType.UPCEAdd5 or BarCodeType.EAN13P7:
                Retail(b, data, p);
                break;
            case BarCodeType.I2of5 or BarCodeType.I2of5CheckDigit or BarCodeType.I2of5ShippingBearerBar
                or BarCodeType.DUN14 or BarCodeType.ChinaPost or BarCodeType.GermanPost or BarCodeType.Standard2of5
                or BarCodeType.Industrial2of5 or BarCodeType.Matrix2of5:
                TwoOfFive(b, data, p);
                break;
            case BarCodeType.Code128Auto or BarCodeType.Code128Subset or BarCodeType.Code128CheckDigit
                or BarCodeType.EAN128 or BarCodeType.UCC128 or BarCodeType.RPS128 or BarCodeType.UCC128KMart
                or BarCodeType.UCC128RANDAN or BarCodeType.ISBT:
                Code128(b, data, p);
                break;
            default:
                Other(b, data, p);
                break;
        }
        if (p.Width > 32768 || p.Bars.Count == 0) throw EzpxBarcodeData.Invalid(b.Symbology);
        return p;
    }

    internal static string AddCheckDigit(EzpxBarCode b, string data) => data + (b.CheckDigitType switch
    {
        CheckDigitType.UCC_MOD_10 when EzpxBarcodeData.Digits(data) => EzpxBarcodeData.Mod10(data),
        CheckDigitType.MSI_MOD_10 when EzpxBarcodeData.Digits(data) => EzpxBarcodeData.Luhn(data),
        CheckDigitType.UNISON_MOD_10 when EzpxBarcodeData.Digits(data) => EzpxBarcodeData.Luhn(data, doubleLeftmost: true),
        CheckDigitType.MOD_43 or CheckDigitType.None => EzpxBarcodeData.Mod43(data),
        _ => throw EzpxBarcodeData.Invalid(b.Symbology),
    });
}
