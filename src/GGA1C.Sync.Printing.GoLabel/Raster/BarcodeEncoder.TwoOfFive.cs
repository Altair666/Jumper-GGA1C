using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

internal static partial class BarcodeEncoder
{
    private static readonly string[] TwoOfFiveDigits =
        ["11221", "21112", "12112", "22111", "11212", "21211", "12211", "11122", "21121", "12121"];

    private static void TwoOfFive(EzpxBarCode b, string data, BarcodePattern p)
    {
        var type = b.Symbology;
        if (!EzpxBarcodeData.Digits(data)) throw EzpxBarcodeData.Invalid(type);
        switch (type)
        {
            case BarCodeType.Standard2of5:
            case BarCodeType.Industrial2of5:
                p.Runs(type == BarCodeType.Standard2of5 ? "1111" : "212111", variableRatio: true);
                foreach (char c in data)
                {
                    foreach (char run in TwoOfFiveDigits[c - '0'])
                    {
                        p.Bar(run == '1' ? p.Narrow : p.Wide);
                        p.Space(p.Narrow);
                    }
                }
                p.Runs(type == BarCodeType.Standard2of5 ? "211" : "21112", variableRatio: true);
                break;
            case BarCodeType.Matrix2of5:
            case BarCodeType.ChinaPost:
                p.Runs(type == BarCodeType.Matrix2of5 ? "211111" : "1111", variableRatio: true);
                foreach (char c in data)
                {
                    p.Runs(TwoOfFiveDigits[c - '0'], variableRatio: true);
                    p.Space(p.Narrow);
                }
                p.Runs(type == BarCodeType.Matrix2of5 ? "21111" : "211", variableRatio: true);
                break;
            default:
                int quiet = 0;
                switch (type)
                {
                    case BarCodeType.GermanPost:
                        if (data.Length is not (11 or 12)) throw EzpxBarcodeData.Invalid(type);
                        data = data[..11];
                        data += EzpxBarcodeData.Mod10(data, 4, 9);
                        p.Caption = $"{data[..2]}.{data[2..5]}     {data[5..8]}.{data[8..11]} {data[11..]}";
                        break;
                    case BarCodeType.DUN14:
                        if (data.Length is not (13 or 14) || b.BearerBarStyle is < 0 or > 3) throw EzpxBarcodeData.Invalid(type);
                        data = data[..13];
                        data += EzpxBarcodeData.Mod10(data);
                        p.Caption = GroupDigits(data, [1, 3, 8, 13]);
                        p.BearerFrame = b.BearerBarStyle is 2 or 3;
                        if (b.BearerBarStyle != 0)
                            p.BearerThickness = p.Narrow * (b.BearerBarStyle == 3 ? 5 : Math.Clamp(b.BearerBarWidth, 0, 99));
                        int modules = b.BearerBarStyle == 3 ? 9 : Math.Clamp(b.QuietZoneWidth, 0, 99);
                        quiet = p.Narrow * (b.BearerBarStyle == 1 ? Math.Max(9, modules) : modules);
                        break;
                    case BarCodeType.I2of5ShippingBearerBar:
                    case BarCodeType.I2of5CheckDigit:
                        if (data.Length % 2 == 0) data = "0" + data;
                        data += EzpxBarcodeData.Mod10(data);
                        if (type == BarCodeType.I2of5ShippingBearerBar)
                        {
                            quiet = p.Wide;
                            if (b.CaptionAlignment != CaptionType.None) p.BearerThickness = 2 * p.Narrow;
                            p.Caption = GroupDigits(data, [1, 3, 8, 13]);
                        }
                        break;
                    default:
                        if (data.Length % 2 == 1) data = "0" + data;
                        break;
                }
                int margin = quiet + (p.BearerFrame ? p.BearerThickness : 0);
                p.Space(margin);
                p.Runs("1111");
                for (int i = 0; i < data.Length; i += 2)
                {
                    string bars = TwoOfFiveDigits[data[i] - '0'];
                    string spaces = TwoOfFiveDigits[data[i + 1] - '0'];
                    for (int j = 0; j < bars.Length; j++)
                    {
                        p.Bar(bars[j] == '1' ? p.Narrow : p.Wide);
                        p.Space(spaces[j] == '1' ? p.Narrow : p.Wide);
                    }
                }
                p.Runs("211", variableRatio: true);
                p.Space(margin);
                break;
        }
        if (p.Caption.Length == 0) p.Caption = data;
    }

    private static string GroupDigits(string data, ReadOnlySpan<int> breakpoints)
    {
        for (int i = breakpoints.Length - 1; i >= 0; i--)
            if (breakpoints[i] < data.Length) data = data.Insert(breakpoints[i], " ");
        return data;
    }
}
