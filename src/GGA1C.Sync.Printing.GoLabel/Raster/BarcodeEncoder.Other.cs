using System.Globalization;
using System.Numerics;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

internal static partial class BarcodeEncoder
{
    private static void Other(EzpxBarCode b, string data, BarcodePattern p)
    {
        switch (b.Symbology)
        {
            case BarCodeType.Codabar: Codabar(data, p); break;
            case BarCodeType.Code93: Code93(data, p); break;
            case BarCodeType.Code11: Code11(data, p); break;
            case BarCodeType.Plessy: Plessey(data, p); break;
            case BarCodeType.PostNet:
            case BarCodeType.Planet: Postal(b, data, p); break;
            case BarCodeType.FIM: FacingIdentificationMark(data, p); break;
            case BarCodeType.MSI1NoCheck:
            case BarCodeType.MSI1Mod10:
            case BarCodeType.MSI2Mod10:
            case BarCodeType.MSI1Mod1110: Msi(b.Symbology, data, p); break;
            case BarCodeType.Pharmacode: Pharmacode(data, p); break;
            case BarCodeType.Telepen: Telepen(data, p); break;
            default: throw EzpxBarcodeData.Invalid(b.Symbology);
        }
        if (p.Caption.Length == 0) p.Caption = data;
    }

    private static void Codabar(string data, BarcodePattern p)
    {
        const string alphabet = "0123456789-$:/.+ABCD";
        int[] patterns = [3, 6, 9, 96, 18, 66, 33, 36, 48, 72, 12, 24, 69, 81, 84, 21, 26, 41, 11, 14];
        if (data.Length < 3 || data[0] is < 'A' or > 'D' || data[^1] is < 'A' or > 'D')
            throw EzpxBarcodeData.Invalid(BarCodeType.Codabar);
        for (int i = 0; i < data.Length; i++)
        {
            int c = alphabet.IndexOf(data[i]);
            if (c < 0 || c >= 16 && i != 0 && i < data.Length - 1) throw EzpxBarcodeData.Invalid(BarCodeType.Codabar);
            if (i > 0) p.Space(p.Narrow);
            for (int k = 0; k < 7; k++)
            {
                int dots = (patterns[c] & (1 << (6 - k))) == 0 ? p.Narrow : p.Wide;
                if (k % 2 == 0) p.Bar(dots); else p.Space(dots);
            }
        }
    }

    private static readonly int[] Code93Masks =
    [
        0x114, 0x148, 0x144, 0x142, 0x128, 0x124, 0x122, 0x150, 0x112, 0x10A, 0x1A8, 0x1A4, 0x1A2, 0x194,
        0x192, 0x18A, 0x168, 0x164, 0x162, 0x134, 0x11A, 0x158, 0x14C, 0x146, 0x12C, 0x116, 0x1B4, 0x1B2,
        0x1AC, 0x1A6, 0x196, 0x19A, 0x16C, 0x166, 0x136, 0x13A, 0x12E, 0x1D4, 0x1D2, 0x1CA, 0x16E, 0x176,
        0x1AE, 0x126, 0x1DA, 0x1D6, 0x132, 0x15E,
    ];

    private static void Code93(string data, BarcodePattern p)
    {
        var codes = new List<int>(data.Length);
        foreach (char c in data)
        {
            int value = EzpxBarcodeData.Mod43Alphabet.IndexOf(c);
            if (value >= 0) { codes.Add(value); continue; }
            var extended = Code39Raster.FullAscii(c.ToString());
            codes.Add(43 + "$%/+".IndexOf(extended[0]));
            codes.Add(EzpxBarcodeData.Mod43Alphabet.IndexOf(extended[1]));
        }
        codes.Add(Check(20));
        codes.Add(Check(15));
        Glyph(47);
        foreach (int code in codes) Glyph(code);
        Glyph(47);
        p.Bar(p.Narrow); // Termination bar after the stop character.

        int Check(int maxWeight)
        {
            int total = 0;
            for (int i = codes.Count - 1, n = 0; i >= 0; i--, n++) total += codes[i] * (1 + n % maxWeight);
            return total % 47;
        }

        void Glyph(int index)
        {
            int pattern = Code93Masks[index];
            Span<char> bits = stackalloc char[9];
            for (int i = 0; i < bits.Length; i++) bits[i] = (pattern & (1 << (8 - i))) != 0 ? '1' : '0';
            p.Bits(bits);
        }
    }

    private static void Code11(string data, BarcodePattern p)
    {
        const string alphabet = "0123456789-";
        string[] widths = ["11112", "21112", "12112", "22111", "11212", "21211", "12211", "11122", "21121", "21111", "11211"];
        if (!data.All(alphabet.Contains)) throw EzpxBarcodeData.Invalid(BarCodeType.Code11);
        int sum = 0;
        for (int i = data.Length - 1, n = 0; i >= 0; i--, n++) sum += alphabet.IndexOf(data[i]) * (1 + n % 10);
        data += alphabet[sum % 11];
        p.Caption = data;
        p.Runs("112211", variableRatio: true);
        foreach (char c in data)
        {
            p.Runs(widths[alphabet.IndexOf(c)], variableRatio: true);
            p.Space(p.Narrow);
        }
        p.Runs("11221", variableRatio: true);
    }

    private static void Msi(BarCodeType type, string data, BarcodePattern p)
    {
        if (!EzpxBarcodeData.Digits(data)) throw EzpxBarcodeData.Invalid(type);
        if (type == BarCodeType.MSI1Mod1110)
        {
            int sum = 0;
            for (int i = data.Length - 1, n = 0; i >= 0; i--, n++) sum += (data[i] - '0') * (2 + n % 6);
            int check = (11 - sum % 11) % 11;
            // GoLabel II raster encodes the Mod 11 result as one digit. A result of 10 becomes
            // ':' and its MSI encoder rejects that input. Do not silently substitute two digits.
            if (check == 10) throw EzpxBarcodeData.Invalid(type);
            data += (char)('0' + check);
        }
        else if (type == BarCodeType.MSI2Mod10) data += EzpxBarcodeData.Luhn(data);
        if (type != BarCodeType.MSI1NoCheck) data += EzpxBarcodeData.Luhn(data);
        p.Caption = data;
        p.Runs("21", variableRatio: true);
        foreach (char c in data)
            for (int mask = 8; mask > 0; mask >>= 1)
                p.Runs(((c - '0') & mask) == 0 ? "12" : "21", variableRatio: true);
        p.Runs("121", variableRatio: true);
    }

    private static void Plessey(string data, BarcodePattern p)
    {
        data = data.ToUpperInvariant();
        const string digits = "0123456789ABCDEF";
        if (!data.All(digits.Contains)) throw EzpxBarcodeData.Invalid(BarCodeType.Plessy);
        var message = new int[4 * data.Length + 8];
        for (int i = 0; i < data.Length; i++)
        {
            int value = digits.IndexOf(data[i]);
            for (int bit = 0; bit < 4; bit++) message[4 * i + bit] = (value >> bit) & 1;
        }
        // Polynomial 1+x+x²+x³+x⁵+x⁸, transmitted least-significant bit first.
        const int polynomial = 0x12f;
        for (int i = 0; i < data.Length * 4; i++)
            if (message[i] != 0)
                for (int bit = 0; bit < 9; bit++) message[i + bit] ^= (polynomial >> bit) & 1;
        Nibble(11);
        foreach (char c in data) Nibble(digits.IndexOf(c));
        foreach (int bit in message.AsSpan(data.Length * 4)) p.Runs(bit == 0 ? "21" : "12", variableRatio: true);
        p.Bar(p.Wide + p.Narrow);
        p.Space(p.Wide);
        p.Runs("1212212", variableRatio: true);
        p.Caption = data;

        void Nibble(int n)
        {
            for (int bit = 0; bit < 4; bit++) p.Runs((n & (1 << bit)) != 0 ? "21" : "12", variableRatio: true);
        }
    }

    private static void Postal(EzpxBarCode b, string data, BarcodePattern p)
    {
        if (!EzpxBarcodeData.Digits(data)) throw EzpxBarcodeData.Invalid(b.Symbology);
        string[] tall = ["11000", "00011", "00101", "00110", "01001", "01010", "01100", "10001", "10010", "10100"];
        data += EzpxBarcodeData.Mod10(data, 1, 1);
        p.Caption = b.CaptionAlignment is CaptionType.BottomAndJustify or CaptionType.TopAndJustify
            ? data : string.Join("   ", data.ToCharArray());
        bool planet = b.Symbology == BarCodeType.Planet;
        p.Bar(p.Narrow);
        foreach (char c in data)
        {
            foreach (char flag in tall[c - '0'])
            {
                p.Space(2 * p.Narrow);
                p.Bar(p.Narrow, (flag == '1') != planet ? BarHeight.Full : BarHeight.Short);
            }
        }
        p.Space(2 * p.Narrow);
        p.Bar(p.Narrow);
    }

    private static void FacingIdentificationMark(string data, BarcodePattern p)
    {
        string bits = data switch
        {
            "A" => "110010011", "B" => "101101101", "C" => "110101011", "D" => "111010111",
            _ => throw EzpxBarcodeData.Invalid(BarCodeType.FIM),
        };
        for (int i = 0; i < bits.Length; i++)
        {
            if (i != 0) p.Space(6 * p.Narrow);
            if (bits[i] == '1') p.Bar(6 * p.Narrow); else p.Space(6 * p.Narrow);
        }
    }

    private static void Pharmacode(string data, BarcodePattern p)
    {
        if (!int.TryParse(data, NumberStyles.None, CultureInfo.InvariantCulture, out int value) || value is < 3 or > 131070)
            throw EzpxBarcodeData.Invalid(BarCodeType.Pharmacode);
        Span<int> widths = stackalloc int[17];
        int count = 0;
        while (value > 0)
        {
            bool thin = (value & 1) != 0;
            widths[count++] = thin ? p.Narrow : 3 * p.Narrow;
            value = (value - (thin ? 1 : 2)) / 2;
        }
        for (int i = count - 1; i >= 0; i--)
        {
            p.Bar(widths[i]);
            if (i > 0) p.Space(2 * p.Narrow);
        }
    }

    private static void Telepen(string data, BarcodePattern p)
    {
        if (data.Any(c => c > '\x7f')) throw EzpxBarcodeData.Invalid(BarCodeType.Telepen);
        int sum = 0;
        Glyph('_');
        foreach (char c in data) { Glyph(c); sum += c; }
        Glyph((127 - sum % 127) % 127);
        Glyph('z');

        // Telepen's 7 ASCII bits, least-significant first, followed by even parity.
        // Every glyph occupies 16 modules: a 1 is 1+1; paired zeroes delimit the other runs.
        void Glyph(int ascii)
        {
            uint bits = (uint)ascii;
            bits |= (uint)(BitOperations.PopCount(bits) & 1) << 7;
            for (int pos = 0; pos < 8;)
            {
                if ((bits & (1U << pos)) != 0) { p.Runs("11"); pos++; continue; }
                int end = pos + 1;
                while ((bits & (1U << end)) != 0) end++;
                int ones = end - pos - 1;
                if (ones == 0) p.Runs("31");
                else if (ones == 1) p.Runs("33");
                else
                {
                    p.Runs("13");
                    for (int i = 2; i < ones; i++) p.Runs("11");
                    p.Runs("13");
                }
                pos = end + 1;
            }
        }
    }
}
