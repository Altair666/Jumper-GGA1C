using System.Text.RegularExpressions;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Границы групп AI, используемые окном вставки и кодером GS1-128.</summary>
public static partial class EzpxGs1Text
{
    [GeneratedRegex(@"\(([0-9]{2,4})\)")]
    internal static partial Regex ApplicationIdentifier();

    /// <summary>Представление частей GoLabel: без скобок, &amp;G после переменной группы перед следующим AI.</summary>
    public static string[] Split(string text)
    {
        text = text.Trim();
        var matches = ApplicationIdentifier().Matches(text);
        if (matches.Count == 0) return SplitRaw(text);
        if (matches[0].Index != 0) return [];
        var parts = new string[matches.Count];
        for (int i = 0; i < matches.Count; i++)
        {
            var match = matches[i];
            string ai = match.Groups[1].Value;
            string value = text[(match.Index + match.Length)..(i + 1 == matches.Count ? text.Length : matches[i + 1].Index)];
            if (value.EndsWith("&G", StringComparison.Ordinal)) value = value[..^2];
            int expected = PredefinedLength(ai);
            if (value.Length == 0 || value.Any(c => c is < ' ' or > '~' or '(' or ')') || value.Contains("&G", StringComparison.Ordinal)) return [];
            if (ai is "00" or "01" or "02" && EzpxBarcodeData.Digits(value) && (value.Length == expected - 1 || value.Length == expected))
                value = value[..(expected - 1)] + EzpxBarcodeData.Mod10(value[..(expected - 1)]);
            if (expected != 0 && (value.Length != expected || !EzpxBarcodeData.Digits(value))) return [];
            int nativeLength = NativeLength(ai);
            if (nativeLength > 0 && value.Length != nativeLength || nativeLength < 0 && value.Length > -nativeLength) return [];
            parts[i] = ai + value + (expected == 0 && i < matches.Count - 1 ? "&G" : "");
        }
        return parts;
    }

    private static string[] SplitRaw(string text)
    {
        var parts = new List<string>();
        int offset = 0;
        while (offset < text.Length)
        {
            int aiLength = 0, length = 0;
            for (int n = Math.Min(4, text.Length - offset); n >= 2; n--)
            {
                length = NativeLength(text.Substring(offset, n));
                if (length != 0) { aiLength = n; break; }
            }
            if (aiLength == 0) return [];
            int start = offset + aiLength;
            int delimiter = text.IndexOf("&G", start, StringComparison.Ordinal);
            int end = length > 0 ? start + length : delimiter >= 0 ? delimiter : text.Length;
            if (end > text.Length || end <= start || length < 0 && end - start > -length
                || delimiter >= 0 && delimiter < end || text[start..end].Any(c => c is < ' ' or > '~')) return [];
            if (delimiter == end) end += 2;
            parts.Add(text[offset..end]);
            offset = end;
        }
        return parts.ToArray();
    }

    private static int NativeLength(string ai) => NativeLengths.TryGetValue(ai, out int n) ? n
        : ai.Length == 4 && char.IsAsciiDigit(ai[3])
            ? NativeLengths.GetValueOrDefault(ai[..3] + "n", NativeLengths.GetValueOrDefault(ai[..3])) : 0;

    // Wizard.cs (GoLabel II), AiStrArray, AiDataLen, IsFixLen. Negative length means variable length up to the absolute value.
    private static readonly Dictionary<string, int> NativeLengths = new(StringComparer.Ordinal)
    {
        ["00"] = 18, ["01"] = 14, ["02"] = 14, ["10"] = -20, ["11"] = 6,
        ["12"] = 6, ["13"] = 6, ["15"] = 6, ["17"] = 6, ["20"] = 2,
        ["21"] = -20, ["22"] = -29, ["23"] = -19, ["240"] = -30, ["241"] = -30,
        ["242"] = -6, ["243"] = -20, ["250"] = -30, ["251"] = -30, ["253"] = -30,
        ["30"] = -8, ["310n"] = 6, ["311n"] = 6, ["312n"] = 6, ["313n"] = 6,
        ["314n"] = 6, ["315n"] = 6, ["316n"] = 6, ["320n"] = 6, ["321n"] = 6,
        ["322n"] = 6, ["323n"] = 6, ["324n"] = 6, ["325n"] = 6, ["326n"] = 6,
        ["327n"] = 6, ["328n"] = 6, ["329n"] = 6, ["330n"] = 6, ["331n"] = 6,
        ["332n"] = 6, ["333n"] = 6, ["334n"] = 6, ["335n"] = 6, ["336n"] = 6,
        ["337n"] = 6, ["340n"] = 6, ["341n"] = 6, ["342n"] = 6, ["343n"] = 6,
        ["344n"] = 6, ["345n"] = 6, ["346n"] = 6, ["347n"] = 6, ["348n"] = 6,
        ["349n"] = 6, ["350n"] = 6, ["351n"] = 6, ["352n"] = 6, ["353n"] = 6,
        ["354n"] = 6, ["355n"] = 6, ["356n"] = 6, ["357n"] = 6, ["360n"] = 6,
        ["361n"] = 6, ["362n"] = 6, ["363n"] = 6, ["364n"] = 6, ["365n"] = 6,
        ["366n"] = 6, ["367n"] = 6, ["368n"] = 6, ["369n"] = 6, ["37"] = -9,
        ["390"] = -15, ["391"] = -21, ["392"] = -15, ["393"] = -18, ["400"] = -30,
        ["401"] = -30, ["402"] = 17, ["403"] = -30, ["410"] = 13, ["411"] = 13,
        ["412"] = 13, ["413"] = 13, ["414"] = 13, ["415"] = 13, ["420"] = -9,
        ["421"] = -12, ["422"] = 3, ["423"] = -15, ["424"] = 3, ["425"] = 3,
        ["426"] = 3, ["7001"] = 13, ["7002"] = 30, ["7003"] = 10, ["7004"] = -4,
        ["7005"] = -12, ["7006"] = 6, ["7007"] = -12, ["7008"] = -3, ["7009"] = -10,
        ["7010"] = -2, ["7030"] = -33, ["7031"] = -33, ["7032"] = -33, ["7033"] = -33,
        ["7034"] = -33, ["7035"] = -33, ["7036"] = -33, ["7037"] = -33, ["7038"] = -33,
        ["7039"] = -33, ["8001"] = 14, ["8002"] = -20, ["8003"] = -30, ["8004"] = 30,
        ["8005"] = 6, ["8006"] = 18, ["8007"] = -30, ["8008"] = 12, ["8010"] = -30,
        ["8011"] = -12, ["8018"] = 18, ["8020"] = -25, ["8100"] = 6, ["8101"] = 10,
        ["8102"] = 2, ["90"] = -90, ["91"] = -90, ["92"] = -90, ["93"] = -90,
        ["94"] = -90, ["95"] = -90, ["96"] = -90, ["97"] = -90, ["98"] = -90,
        ["99"] = -90,
    };

    // Only the GS1 predefined-length groups may omit a separator when followed by another AI.
    internal static int PredefinedLength(string ai) => ai switch
    {
        "00" => 18,
        "01" or "02" => 14,
        "11" or "12" or "13" or "15" or "16" or "17" => 6,
        "20" => 2,
        _ when ai.Length == 4 && string.CompareOrdinal(ai[..3], "310") >= 0 && string.CompareOrdinal(ai[..3], "369") <= 0 => 6,
        _ when ai.Length == 3 && string.CompareOrdinal(ai, "410") >= 0 && string.CompareOrdinal(ai, "417") <= 0 => 13,
        _ => 0,
    };
}
