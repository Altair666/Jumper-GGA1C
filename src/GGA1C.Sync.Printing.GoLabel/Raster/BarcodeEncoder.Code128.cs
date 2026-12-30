using System.Globalization;
using System.Text.RegularExpressions;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

internal static partial class BarcodeEncoder
{
    // Internal tokens outside the ASCII input alphabet.
    private const char Fnc1 = 'Ā', Fnc2 = 'ā', Fnc3 = 'Ă', Fnc4 = 'ă';
    private static readonly string[] Code128Patterns =
    [
        "212222", "222122", "222221", "121223", "121322", "131222", "122213", "122312", "132212", "221213",
        "221312", "231212", "112232", "122132", "122231", "113222", "123122", "123221", "223211", "221132",
        "221231", "213212", "223112", "312131", "311222", "321122", "321221", "312212", "322112", "322211",
        "212123", "212321", "232121", "111323", "131123", "131321", "112313", "132113", "132311", "211313",
        "231113", "231311", "112133", "112331", "132131", "113123", "113321", "133121", "313121", "211331",
        "231131", "213113", "213311", "213131", "311123", "311321", "331121", "312113", "312311", "332111",
        "314111", "221411", "431111", "111224", "111422", "121124", "121421", "141122", "141221", "112214",
        "112412", "122114", "122411", "142112", "142211", "241211", "221114", "413111", "241112", "134111",
        "111242", "121142", "121241", "114212", "124112", "124211", "411212", "421112", "421211", "212141",
        "214121", "412121", "111143", "111341", "131141", "114113", "114311", "411113", "411311", "113141",
        "114131", "311141", "411131", "211412", "211214", "211232", "2331112",
    ];

    private static void Code128(EzpxBarCode b, string data, BarcodePattern p)
    {
        var type = b.Symbology;
        bool gs1 = type is BarCodeType.EAN128 or BarCodeType.UCC128 or BarCodeType.UCC128KMart or BarCodeType.UCC128RANDAN or BarCodeType.RPS128;
        if (data.Any(c => c > '')) throw EzpxBarcodeData.Invalid(type);
        string? caption = null;
        switch (type)
        {
            case BarCodeType.Code128Auto:
            case BarCodeType.Code128Subset:
            case BarCodeType.Code128CheckDigit:
                data = DecodeSpecialControlEscapes(ReplaceClockPreview(data));
                data = data.Replace("&G", Fnc1.ToString(), StringComparison.Ordinal).Replace("&B", Fnc2.ToString(), StringComparison.Ordinal)
                    .Replace("&A", Fnc3.ToString(), StringComparison.Ordinal).Replace("&F", Fnc4.ToString(), StringComparison.Ordinal);
                if (type == BarCodeType.Code128CheckDigit) data = AddCheckDigit(b, data);
                break;
            case BarCodeType.UCC128:
                if (data.Length is not (19 or 20) || !EzpxBarcodeData.Digits(data) || !data.StartsWith("00", StringComparison.Ordinal))
                    throw EzpxBarcodeData.Invalid(type);
                data = data[..19];
                data += EzpxBarcodeData.Mod10(data);
                caption = "(00) " + GroupDigits(data[2..], [1, 8, 17]);
                break;
            case BarCodeType.RPS128:
                if (data.Length != 21 || !EzpxBarcodeData.Digits(data)) throw EzpxBarcodeData.Invalid(type);
                data += EzpxBarcodeData.Mod10(data[7..]);
                break;
            case BarCodeType.UCC128KMart:
                if (data.Length != 18 || !EzpxBarcodeData.Digits(data)) throw EzpxBarcodeData.Invalid(type);
                caption = GroupDigits(data[3..], [2, 8, 11]);
                int even = 0, odd = 0;
                for (int i = 0; i < data.Length; i += 2)
                {
                    even += data[i] - '0';
                    odd += data[i + 1] - '0';
                }
                data += "0" + ((10 - (102 + even * 3 % 106 + odd) % 10) % 10).ToString(CultureInfo.InvariantCulture);
                break;
            case BarCodeType.UCC128RANDAN:
                if (data.Length < 34 || !data.All(c => c is >= ' ' and <= '~')) throw EzpxBarcodeData.Invalid(type);
                caption = GroupDigits(data, [2, 16, 18, 24, 28, 34, 36, 44]);
                break;
            case BarCodeType.ISBT:
                data = data.ToUpperInvariant();
                const string isbt = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ*";
                if (data.Length != (b.IsbtAutoChecksum ? 14 : 16) || data[0] != '=' || data[1] == '0'
                    || !data[1..14].All(isbt.Contains) || !b.IsbtAutoChecksum && !EzpxBarcodeData.Digits(data[14..]))
                    throw EzpxBarcodeData.Invalid(type);
                int residue = 0;
                foreach (char c in data.AsSpan(1, 13)) residue = (residue + isbt.IndexOf(c)) * 2 % 37;
                int check = (38 - residue) % 37;
                if (b.IsbtAutoChecksum) data += (60 + check).ToString(CultureInfo.InvariantCulture);
                p.IsbtCaption = (GroupDigits(data[1..14], [5, 7]), data[14..], isbt[check].ToString());
                caption = GroupDigits(data[1..], [5, 7]);
                break;
            case BarCodeType.EAN128:
                (data, caption) = Gs1Data(ReplaceClockPreview(data));
                break;
        }
        if (gs1) data = data.Replace("&G", Fnc1.ToString(), StringComparison.Ordinal).Replace('\x1d', Fnc1);
        if (data.Length == 0) throw EzpxBarcodeData.Invalid(type);
        p.Caption = caption ?? new string(data.Where(c => c is >= ' ' and <= '~').ToArray());
        var set = type == BarCodeType.Code128Subset ? b.Code128Subset : Code128Subset.Auto;
        var words = Code128Words(data, gs1, set, type);
        int checksum = words[0];
        for (int i = 1; i < words.Count; i++) checksum = (checksum + words[i] * i) % 103;
        foreach (int word in words) p.Runs(Code128Patterns[word]);
        p.Runs(Code128Patterns[checksum]);
        p.Runs(Code128Patterns[106]);
    }

    private static string DecodeSpecialControlEscapes(string data) =>
        Regex.Replace(data, @"&S\(([0-9]{1,3})\)", match =>
            int.TryParse(match.Groups[1].Value, NumberStyles.Number, CultureInfo.InvariantCulture, out int code)
            && code is >= 1 and <= 31 ? ((char)code).ToString() : match.Value, RegexOptions.CultureInvariant);

    private static string ReplaceClockPreview(string data) => data.Replace("^SW", "000000", StringComparison.Ordinal)
        .Replace("^SP", "000000", StringComparison.Ordinal);

    // Fixed subsets never latch or shift. Auto chooses codewords of minimum length, including shifts
    // between A/B and digit pairs in C. Every transition consumes input, so the search is linear.
    private static List<int> Code128Words(string data, bool gs1, Code128Subset subset, BarCodeType type)
    {
        const int impossible = int.MaxValue / 2;
        var words = new List<int>(data.Length + 4);
        if (subset != Code128Subset.Auto)
        {
            if (!Enum.IsDefined(subset)) throw EzpxBarcodeData.Invalid(type);
            int mode = (int)subset - 1;
            words.Add(103 + mode);
            for (int i = 0; i < data.Length;)
            {
                var (word, consumed) = Symbol(i, mode);
                if (word < 0) throw EzpxBarcodeData.Invalid(type);
                words.Add(word);
                i += consumed;
            }
            return words;
        }
        var costs = new int[data.Length + 1, 3];
        var next = new (int Word, int Consumed, int Mode, int Prefix)[data.Length, 3];
        for (int i = data.Length - 1; i >= 0; i--)
        {
            for (int active = 0; active < 3; active++)
            {
                costs[i, active] = impossible;
                var (word, consumed) = Symbol(i, active);
                if (word >= 0) Offer(word, consumed, active, -1);
                for (int target = 2; target >= 0; target--)
                {
                    if (target == active) continue;
                    (word, consumed) = Symbol(i, target);
                    if (word < 0) continue;
                    if (target < 2 && active < 2 && Symbol(i, active).Word < 0) Offer(word, consumed, active, 98);
                    Offer(word, consumed, target, 101 - target);
                }

                void Offer(int w, int n, int mode, int prefix)
                {
                    int cost = 1 + (prefix >= 0 ? 1 : 0) + costs[i + n, mode];
                    if (cost >= costs[i, active]) return;
                    costs[i, active] = cost;
                    next[i, active] = (w, n, mode, prefix);
                }
            }
        }
        // Prefer B for printable ASCII ties, but prefer C if the first data can start there.
        int start = Symbol(0, 2).Word >= 0 ? 2 : 1;
        for (int mode = 1; mode >= 0; mode--)
            if (costs[0, mode] < costs[0, start]) start = mode;
        if (costs[0, start] == impossible) throw EzpxBarcodeData.Invalid(type);
        words.Add(103 + start);
        if (gs1) words.Add(102);
        int position = 0, current = start;
        while (position < data.Length)
        {
            var step = next[position, current];
            if (step.Prefix >= 0) words.Add(step.Prefix);
            words.Add(step.Word);
            position += step.Consumed;
            current = step.Mode;
        }
        return words;

        (int Word, int Consumed) Symbol(int i, int mode)
        {
            char c = data[i];
            if (c == Fnc1) return (102, 1);
            if (c == Fnc2) return (mode == 2 ? -1 : 97, 1);
            if (c == Fnc3) return (mode == 2 ? -1 : 96, 1);
            if (c == Fnc4) return (mode == 2 ? -1 : 101 - mode, 1);
            if (mode == 2)
                return i + 1 < data.Length && char.IsAsciiDigit(c) && char.IsAsciiDigit(data[i + 1])
                    ? (10 * (c - '0') + data[i + 1] - '0', 2) : (-1, 0);
            if (mode == 0) return c < ' ' ? (c + 64, 1) : c <= '_' ? (c - ' ', 1) : (-1, 0);
            return c >= ' ' ? (c - ' ', 1) : (-1, 0);
        }
    }
}
