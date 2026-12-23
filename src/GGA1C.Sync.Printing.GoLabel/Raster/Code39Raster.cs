using System.Globalization;
using System.Text;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

internal static class Code39Raster
{
    // Code39: на знак 5 полос и 4 промежутка, w — широкий элемент, n — узкий.
    private static readonly Dictionary<char, string> Patterns = new()
    {
        ['0'] = "nnnwwnwnn", ['1'] = "wnnwnnnnw", ['2'] = "nnwwnnnnw", ['3'] = "wnwwnnnnn",
        ['4'] = "nnnwwnnnw", ['5'] = "wnnwwnnnn", ['6'] = "nnwwwnnnn", ['7'] = "nnnwnnwnw",
        ['8'] = "wnnwnnwnn", ['9'] = "nnwwnnwnn", ['A'] = "wnnnnwnnw", ['B'] = "nnwnnwnnw",
        ['C'] = "wnwnnwnnn", ['D'] = "nnnnwwnnw", ['E'] = "wnnnwwnnn", ['F'] = "nnwnwwnnn",
        ['G'] = "nnnnnwwnw", ['H'] = "wnnnnwwnn", ['I'] = "nnwnnwwnn", ['J'] = "nnnnwwwnn",
        ['K'] = "wnnnnnnww", ['L'] = "nnwnnnnww", ['M'] = "wnwnnnnwn", ['N'] = "nnnnwnnww",
        ['O'] = "wnnnwnnwn", ['P'] = "nnwnwnnwn", ['Q'] = "nnnnnnwww", ['R'] = "wnnnnnwwn",
        ['S'] = "nnwnnnwwn", ['T'] = "nnnnwnwwn", ['U'] = "wwnnnnnnw", ['V'] = "nwwnnnnnw",
        ['W'] = "wwwnnnnnn", ['X'] = "nwnnwnnnw", ['Y'] = "wwnnwnnnn", ['Z'] = "nwwnwnnnn",
        ['-'] = "nwnnnnwnw", ['.'] = "wwnnnnwnn", [' '] = "nwwnnnwnn", ['*'] = "nwnnwnwnn",
        ['$'] = "nwnwnwnnn", ['/'] = "nwnwnnnwn", ['+'] = "nwnnnwnwn", ['%'] = "nnnwnwnwn",
    };

    public static void Encode(EzpxBarCode b, string data, BarcodePattern pattern)
    {
        var type = b.Symbology;
        bool extended = type is BarCodeType.Code39Extended or BarCodeType.Code39ExtendedCheckDigit;
        string payload = extended ? data : data.ToUpperInvariant();
        if (type == BarCodeType.Code32)
        {
            if (payload.StartsWith('A')) payload = payload[1..];
            if (payload.Length is not (8 or 9) || !EzpxBarcodeData.Digits(payload)) throw EzpxBarcodeData.Invalid(type);
            string digits = payload[..8];
            // Italian Pharmacode uses the Luhn sum itself (not its complement).
            char check = (char)('0' + (10 - (EzpxBarcodeData.Luhn(digits) - '0')) % 10);
            if (payload.Length == 9 && payload[8] != check) throw EzpxBarcodeData.Invalid(type);
            pattern.Caption = "A" + digits + check;
            const string alphabet = "0123456789BCDFGHJKLMNPQRSTUVWXYZ";
            int value = int.Parse(digits + check, CultureInfo.InvariantCulture);
            Span<char> packed = stackalloc char[6];
            for (int i = packed.Length - 1; i >= 0; i--)
            {
                packed[i] = alphabet[value % 32];
                value /= 32;
            }
            payload = new string(packed);
        }
        else
        {
            if (type == BarCodeType.Logmars && !EzpxBarcodeData.Digits(payload)) throw EzpxBarcodeData.Invalid(type);
            if (type is BarCodeType.Logmars or BarCodeType.HIBC) payload += EzpxBarcodeData.Mod43(payload);
            else if (type == BarCodeType.Code39ExtendedCheckDigit && b.CheckDigitType is CheckDigitType.MOD_43 or CheckDigitType.None)
            {
                int sum = payload.Sum(c => c is < ' ' or '' ? c : FullAscii(c.ToString()).Sum(e => EzpxBarcodeData.Mod43Alphabet.IndexOf(e)));
                payload += EzpxBarcodeData.Mod43Alphabet[sum % 43];
            }
            else if (EzpxBarcodeData.HasCode39CheckDigit(type)) payload = BarcodeEncoder.AddCheckDigit(b, payload);
            pattern.Caption = b.DisplayStartStop || type is BarCodeType.Code39Start or BarCodeType.Code39CheckDigitStart or BarCodeType.HIBC
                ? "*" + payload + "*" : payload;
        }

        if (extended) payload = FullAscii(payload);
        if (payload.Contains('*')) throw EzpxBarcodeData.Invalid(type);
        string code = "*" + payload + "*";
        for (int i = 0; i < code.Length; i++)
        {
            if (i > 0) pattern.Space(pattern.Narrow);
            if (!Patterns.TryGetValue(code[i], out var widths)) throw EzpxBarcodeData.Invalid(type);
            for (int k = 0; k < widths.Length; k++)
            {
                int w = widths[k] == 'w' ? pattern.Wide : pattern.Narrow;
                if (k % 2 == 0) pattern.Bar(w); else pattern.Space(w);
            }
        }
    }

    // Code 39 Full ASCII: управляющие, строчные и знаки сдвига кодируются парами.
    // В подписи остаётся Data, а не промежуточные символы или ограничители *.
    internal static string FullAscii(string data)
    {
        var encoded = new StringBuilder(data.Length);
        foreach (char c in data)
        {
            switch (c)
            {
                case '\0': encoded.Append("%U"); break;
                case <= '\x1A': encoded.Append('$').Append((char)('A' + c - 1)); break;
                case <= '\x1F': encoded.Append('%').Append((char)('A' + c - 27)); break;
                case ' ' or '-' or '.' or (>= '0' and <= '9') or (>= 'A' and <= 'Z'): encoded.Append(c); break;
                case <= '/': encoded.Append('/').Append((char)('A' + c - '!')); break;
                case ':': encoded.Append("/Z"); break;
                case <= '?': encoded.Append('%').Append((char)('F' + c - ';')); break;
                case '@': encoded.Append("%V"); break;
                case <= '_': encoded.Append('%').Append((char)('K' + c - '[')); break;
                case '`': encoded.Append("%W"); break;
                case >= 'a' and <= 'z': encoded.Append('+').Append((char)('A' + c - 'a')); break;
                case <= '\x7F': encoded.Append('%').Append((char)('P' + c - '{')); break;
                default: throw new NotSupportedException($"Знак «{c}» не кодируется Code 39 Extended (только ASCII).");
            }
        }
        return encoded.ToString();
    }

}
