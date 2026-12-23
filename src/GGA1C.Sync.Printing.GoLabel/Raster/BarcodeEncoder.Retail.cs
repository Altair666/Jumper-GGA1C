using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

internal static partial class BarcodeEncoder
{
    private static readonly string[] RetailL =
        ["0001101", "0011001", "0010011", "0111101", "0100011", "0110001", "0101111", "0111011", "0110111", "0001011"];
    private static readonly string[] Ean13Parity =
        ["LLLLLL", "LLGLGG", "LLGGLG", "LLGGGL", "LGLLGG", "LGGLLG", "LGGGLL", "LGLGLG", "LGLGGL", "LGGLGL"];
    private static readonly string[] UpceParity =
        ["GGGLLL", "GGLGLL", "GGLLGL", "GGLLLG", "GLGGLL", "GLLGGL", "GLLLGG", "GLGLGL", "GLGLLG", "GLLGLG"];
    private static readonly string[] Add2Parity = ["LL", "LG", "GL", "GG"];
    private static readonly string[] Add5Parity =
        ["GGLLL", "GLGLL", "GLLGL", "GLLLG", "LGGLL", "LLGGL", "LLLGG", "LGLGL", "LGLLG", "LLGLG"];

    private static void Retail(EzpxBarCode b, string data, BarcodePattern p)
    {
        var type = b.Symbology;
        int supplementSize = type switch
        {
            BarCodeType.EAN8Add2 or BarCodeType.EAN13Add2 or BarCodeType.UPCAAdd2 or BarCodeType.UPCEAdd2 => 2,
            BarCodeType.EAN8Add5 or BarCodeType.EAN13Add5 or BarCodeType.UPCAAdd5 or BarCodeType.UPCEAdd5 => 5,
            _ => 0,
        };
        bool ean8 = type is BarCodeType.EAN8 or BarCodeType.EAN8Add2 or BarCodeType.EAN8Add5;
        bool upca = type is BarCodeType.UPCA or BarCodeType.UPCAAdd2 or BarCodeType.UPCAAdd5;
        bool upce = type is BarCodeType.UPCE or BarCodeType.UPCEAdd2 or BarCodeType.UPCEAdd5;
        int body = upce ? 6 : upca ? 11 : ean8 ? 7 : 12;
        if (!EzpxBarcodeData.Digits(data) || (data.Length != body + supplementSize
            && (upce || data.Length != body + supplementSize + 1 || (supplementSize != 0 && !upca))))
            throw EzpxBarcodeData.Invalid(type);
        string number = data[..(data.Length - supplementSize)];
        string addOn = data[(data.Length - supplementSize)..];
        if (type == BarCodeType.EAN13P7) number = EzpxBarcodeData.Ean13P7(number);
        int leftQuiet = (upce || upca ? 9 : ean8 ? 7 : 11) * p.Narrow;
        int rightQuiet = (upce ? 6 : upca ? 9 : 7) * p.Narrow;
        p.Space(leftQuiet);
        p.Bits("101", BarHeight.Guard);
        if (upce)
        {
            char d = number[5];
            string expanded = d switch
            {
                '0' or '1' or '2' => "0" + number[..2] + d + "0000" + number.Substring(2, 3),
                '3' => "0" + number[..3] + "00000" + number.Substring(3, 2),
                '4' => "0" + number[..4] + "00000" + number[4],
                _ => "0" + number[..5] + "0000" + d,
            };
            char check = EzpxBarcodeData.Mod10(expanded);
            ForDigits(number, UpceParity[check - '0']);
            p.Bits("010101", BarHeight.Guard);
            p.Caption = "0" + number + check;
            Segment("0", leftQuiet - 3 * p.Narrow);
            Segment(number, leftQuiet + 24 * p.Narrow);
            Segment(check.ToString(), p.Width + 3 * p.Narrow);
        }
        else
        {
            char check = EzpxBarcodeData.Mod10(number[..body]);
            if (number.Length == body) number += check;
            else if (number[^1] != check) throw EzpxBarcodeData.Invalid(type);
            p.Caption = number;
            string encoded = upca ? "0" + number : number;
            int half = ean8 ? 4 : 6;
            int start = ean8 ? 0 : 1;
            for (int i = 0; i < half; i++)
                Digit(encoded[start + i], ean8 ? 'L' : Ean13Parity[encoded[0] - '0'][i], upca && i == 0 ? BarHeight.Guard : BarHeight.Full);
            p.Bits("01010", BarHeight.Guard);
            for (int i = 0; i < half; i++)
                Digit(encoded[start + half + i], 'R', upca && i == half - 1 ? BarHeight.Guard : BarHeight.Full);
            p.Bits("101", BarHeight.Guard);
            int left = leftQuiet + 3 * p.Narrow;
            int right = left + (half * 7 + 5) * p.Narrow;
            if (ean8)
            {
                Segment(number[..4], left + 14 * p.Narrow);
                Segment(number[4..], right + 14 * p.Narrow);
            }
            else if (upca)
            {
                Segment(number[..1], leftQuiet - 3 * p.Narrow);
                Segment(number.Substring(1, 5), left + 25 * p.Narrow);
                Segment(number.Substring(6, 5), right + 17 * p.Narrow);
                Segment(number[^1..], p.Width + 3 * p.Narrow);
            }
            else
            {
                Segment(number[..1], leftQuiet - 4 * p.Narrow);
                Segment(number.Substring(1, 6), left + 21 * p.Narrow);
                Segment(number[7..], right + 21 * p.Narrow);
            }
        }
        if (supplementSize != 0)
        {
            p.Space(Math.Max(16, 8 * p.Narrow));
            int start = p.Width;
            p.Bits("1011", BarHeight.Supplement);
            string parity = supplementSize == 2 ? Add2Parity[((addOn[0] - '0') * 10 + addOn[1] - '0') % 4]
                : Add5Parity[addOn.Select((c, i) => (c - '0') * (i % 2 == 0 ? 3 : 9)).Sum() % 10];
            for (int i = 0; i < addOn.Length; i++)
            {
                if (i > 0) p.Bits("01", BarHeight.Supplement);
                Digit(addOn[i], parity[i], BarHeight.Supplement);
            }
            p.SupplementCaption = addOn;
            p.SupplementX = (start + p.Width) / 2;
        }
        p.Space(rightQuiet);

        void Segment(string text, int center) => p.CaptionSegments.Add((text, center));

        void ForDigits(string digits, string parity)
        {
            for (int i = 0; i < digits.Length; i++) Digit(digits[i], parity[i]);
        }

        void Digit(char c, char parity, BarHeight height = BarHeight.Full)
        {
            string l = RetailL[c - '0'];
            if (parity == 'L') { p.Bits(l, height); return; }
            Span<char> bits = stackalloc char[7];
            for (int i = 0; i < bits.Length; i++)
                bits[i] = l[parity == 'G' ? bits.Length - i - 1 : i] == '1' ? '0' : '1';
            p.Bits(bits, height);
        }
    }
}
