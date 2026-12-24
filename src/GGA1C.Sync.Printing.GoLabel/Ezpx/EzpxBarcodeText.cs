namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Текст, видимый в GoLabel, и безопасные последовательности EZPL вместо управляющих байтов.</summary>
public static class EzpxBarcodeText
{
    private static readonly (string Display, string Stored)[] Mapping =
        [("<CR>", "&S(13)"), ("<LF>", "&S(10)"), ("<FNC1>", "&G"), ("<FNC2>", "&B"), ("<FNC3>", "&A"), ("<FNC4>", "&F")];

    public static IReadOnlyList<string> ControlTokens { get; } = Array.AsReadOnly(Mapping.Select(p => p.Display).ToArray());

    public static bool UsesControlTokens(BarCodeType type) => type is BarCodeType.Code128Auto or BarCodeType.Code128Subset
        or BarCodeType.Code128CheckDigit or BarCodeType.EAN128;

    public static IEnumerable<string> TokensFor(BarCodeType type) => type == BarCodeType.EAN128 ? ["<FNC1>"] : ControlTokens;

    public static string ToDisplay(BarCodeType type, string data) => Translate(type, data, display: true);
    public static string FromDisplay(BarCodeType type, string data) => Translate(type, data, display: false);

    private static string Translate(BarCodeType type, string data, bool display)
    {
        if (!UsesControlTokens(type)) return data;
        if (!display && type != BarCodeType.EAN128)
            data = data.Replace("\r", "<CR>", StringComparison.Ordinal).Replace("\n", "<LF>", StringComparison.Ordinal);
        foreach (var (ui, stored) in Mapping.Where(p => type != BarCodeType.EAN128 || p.Display == "<FNC1>"))
            data = display ? data.Replace(stored, ui, StringComparison.Ordinal) : data.Replace(ui, stored, StringComparison.Ordinal);
        return data;
    }
}
