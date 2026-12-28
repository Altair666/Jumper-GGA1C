using System.Globalization;
using System.Text;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Поля конструктора URI вкладки Digital Link (разбор результата DigitalLink_Load).</summary>
public sealed record DigitalLinkFields(
    string Resolver,
    string AiCode,
    string Primary,
    string Ai22,
    string Ai10,
    string Ai21,
    string Ai254,
    (string Key, string Value)[] Attrs,
    bool CanGenerate);

/// <summary>Логика UC_DigitalLink (QLabelNet.ToolsForm.Componet.UC_DigitalLink.cs) из GoLabel II:
/// 21 первичный ключ AI, правила длины/набора из QlabelDlg.Wizard, генерация и разбор URI Digital Link.</summary>
public static class DigitalLinkBuilder
{
    public const string DefaultResolver = "https://example.com";
    public const int MaxAttrRows = 4;

    public static readonly IReadOnlyList<(string Code, string Caption)> PrimaryKeys =
    [
        ("00", "(00) Serial Shipping Container Code (SSCC)"),
        ("01", "(01) Global Trade Item Number (GTIN)"),
        ("253", "(253) Global Document Type Identifier (GDTI)"),
        ("255", "(255) Global Coupon Number (GCN)"),
        ("401", "(401) Global Identification Number for Consignment (GINC)"),
        ("402", "(402) Global Shipment Identification Number (GSIN)"),
        ("410", "(410) Ship to / Deliver to Global Location Number (GLN)"),
        ("411", "(411) Bill to / Invoice to Global Location Number (GLN)"),
        ("412", "(412) Purchased from Global Location Number (GLN)"),
        ("413", "(413) Ship for / Deliver for - Forward to Global Location Number (GLN)"),
        ("414", "(414) Identification of a physical location - Global Location Number"),
        ("415", "(415) Global Location Number of the invoicing party"),
        ("416", "(416) Global Location Number (GLN) of the production or service location"),
        ("417", "(417) Party Global Location Number (GLN)"),
        ("8003", "(8003) Global Returnable Asset Identifier (GRAI)"),
        ("8004", "(8004) Global Individual Asset Identifier (GIAI)"),
        ("8006", "(8006) Identification of an individual trade item piece"),
        ("8010", "(8010) Component/Part Identifier (CPID)"),
        ("8013", "(8013) Global Model Number (GMN)"),
        ("8017", "(8017) Global Service Relation Number - Provider"),
        ("8018", "(8018) Global Service Relation Number - Recipient"),
    ];

    // DataType из Wizard: 0 = числовой, 1 = алфавитно-цифровой, прочие = без фильтра символов.
    // Коды, которых нет в таблице Wizard GoLabel (255, 416, 417, 8013, 8017, 254), дают (-1, false, -1) → MaxLength 100.
    private static readonly Dictionary<string, (int DataType, bool FixLen, int Len)> Rules =
        new(StringComparer.Ordinal)
        {
            ["00"] = (0, true, 18),
            ["01"] = (0, true, 14),
            ["253"] = (1, false, 30),
            ["401"] = (2, false, 30),
            ["402"] = (0, true, 17),
            ["410"] = (0, true, 13),
            ["411"] = (0, true, 13),
            ["412"] = (0, true, 13),
            ["413"] = (0, true, 13),
            ["414"] = (0, true, 13),
            ["415"] = (0, true, 13),
            ["8003"] = (2, false, 30),
            ["8004"] = (2, true, 30),
            ["8006"] = (0, true, 18),
            ["8010"] = (2, false, 30),
            ["8018"] = (0, true, 18),
            ["22"] = (2, false, 29),
            ["10"] = (2, false, 20),
            ["21"] = (2, false, 20),
        };

    private static (int DataType, bool FixLen, int Len) Rule(string? code) =>
        code != null && Rules.TryGetValue(code, out var r) ? r : (-1, false, -1);

    public static int MaxLengthOf(string? code)
    {
        var len = Rule(code).Len;
        return len is -1 or < 1 ? 100 : len;
    }

    /// <summary>Check_AI в GoLabel: фильтрация набора по типу AI (для полей без типа 0/1 — без фильтра).
    /// Если строка содержит токены ^F/^D/..., GoLabel пропускает фильтрацию (GetDispData меняет строку).</summary>
    public static string Sanitize(string? aiCode, string? text)
    {
        if (string.IsNullOrEmpty(text) || text.Contains('^')) return text ?? "";
        int type = Rule(aiCode).DataType;
        if (type is not (0 or 1)) return text;
        var sb = new StringBuilder(text.Length);
        foreach (char c in text)
        {
            bool keep = type == 0
                ? char.IsAsciiDigit(c) || c is '^' or 'D' or 'T' or 'C' or 'F' or 'V'
                : char.IsAsciiLetterOrDigit(c) || c == '^';
            if (keep) sb.Append(c);
        }
        return sb.ToString();
    }

    public static string SanitizeKey(string? text) => Sanitize("00", text);

    public static bool IsResolverValid(string? resolver) =>
        resolver != null && (resolver.StartsWith("https://", StringComparison.Ordinal)
            || resolver.StartsWith("http://", StringComparison.Ordinal));

    public static bool IsLengthValid(string? aiCode, string? value)
    {
        var rule = Rule(aiCode);
        if (!rule.FixLen || string.IsNullOrEmpty(value)) return true;
        return value.Length == MaxLengthOf(aiCode);
    }

    public static bool HasKeyQualifiers(string? aiCode) => aiCode is "01" or "414";

    /// <summary>Точный перенос DigitalLink_Generate(): путь resolver/AI/value, квалификаторы 22, 10, 21 (для 01)
    /// или 254 (для 414), затем пары ?Key=Value&amp;Key=Value.</summary>
    public static string Generate(string resolver, string aiCode, string primary,
        string ai22, string ai10, string ai21, string ai254, IReadOnlyList<(string Key, string Value)> attrs)
    {
        string r = resolver ?? "";
        if (r.EndsWith("/", StringComparison.Ordinal)) r = r[..^1];
        var sb = new StringBuilder();
        sb.Append(r).Append('/').Append(aiCode).Append('/').Append(primary ?? "");
        if (aiCode == "01")
        {
            if (!string.IsNullOrEmpty(ai22)) sb.Append("/22/").Append(ai22);
            if (!string.IsNullOrEmpty(ai10)) sb.Append("/10/").Append(ai10);
            if (!string.IsNullOrEmpty(ai21)) sb.Append("/21/").Append(ai21);
        }
        if (aiCode == "414" && !string.IsNullOrEmpty(ai254)) sb.Append("/254/").Append(ai254);

        for (int i = 0; i < MaxAttrRows; i++)
        {
            var (k, v) = i < attrs.Count ? attrs[i] : ("", "");
            if (string.IsNullOrEmpty(k) && string.IsNullOrEmpty(v)) break;
            sb.Append(i == 0 ? "?" : "&").Append(k).Append('=').Append(v);
        }
        return sb.ToString();
    }

    /// <summary>Точный перенос DigitalLink_Load(string Data): разбор URI обратно в поля формы.
    /// CanGenerate=false означает, что в GoLabel поле Data пустое и генерация не вызывается (return до Generate).</summary>
    public static DigitalLinkFields Parse(string? data)
    {
        var emptyAttrs = new (string Key, string Value)[MaxAttrRows];
        for (int i = 0; i < MaxAttrRows; i++) emptyAttrs[i] = ("", "");
        if (string.IsNullOrEmpty(data))
            return new DigitalLinkFields(DefaultResolver, "01", "", "", "", "", "", emptyAttrs, false);

        string[] array = data.Split('?');
        string[] array2 = array[0].Split('/');
        int num = 0;
        string resolver = "";
        string text = "";
        for (int i = 0; i < array2.Length; i++)
        {
            num = i;
            if (text.StartsWith("http", StringComparison.Ordinal)
                && int.TryParse(array2[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            {
                resolver = text;
                break;
            }
            text = text.Length == 0 ? array2[i] : text + "/" + array2[i];
        }
        if (resolver.Length == 0) resolver = DefaultResolver;

        string aiCode = "01";
        string primary = "";
        string segment = num < array2.Length ? array2[num] : "";
        foreach (var (code, _) in PrimaryKeys)
        {
            if (code != segment) continue;
            aiCode = code;
            if (num + 1 < array2.Length) primary = array2[num + 1];
            break;
        }

        string ai22 = "", ai10 = "", ai21 = "", ai254 = "";
        for (int k = num + 2; k + 1 < array2.Length; k += 2)
        {
            switch (array2[k])
            {
                case "22": ai22 = array2[k + 1]; break;
                case "10": ai10 = array2[k + 1]; break;
                case "21": ai21 = array2[k + 1]; break;
                case "254": ai254 = array2[k + 1]; break;
            }
        }

        if (array.Length > 1)
        {
            string[] pairs = array[1].Split('&');
            for (int l = 0; l < pairs.Length && l < MaxAttrRows; l++)
            {
                string[] kv = pairs[l].Split('=');
                string key = kv.Length > 0 ? kv[0] : "";
                string val = kv.Length > 1 ? kv[1] : "";
                emptyAttrs[l] = (key, val);
            }
        }

        return new DigitalLinkFields(resolver, aiCode, primary, ai22, ai10, ai21, ai254, emptyAttrs, true);
    }

    /// <summary>Refresh_UI_DataAttributes: строка 0 всегда доступна; строка j ≥ 1 доступна,
    /// пока предыдущие строки 0..j-1 заполнены и ключом, и значением.</summary>
    public static bool IsAttrRowEnabled(int index, IReadOnlyList<(string Key, string Value)> attrs)
    {
        if (index <= 0) return true;
        int num = attrs.Count;
        for (int i = 0; i < attrs.Count; i++)
        {
            if (string.IsNullOrEmpty(attrs[i].Key) || string.IsNullOrEmpty(attrs[i].Value))
            {
                num = i + 1;
                break;
            }
        }
        return index < num;
    }
}
