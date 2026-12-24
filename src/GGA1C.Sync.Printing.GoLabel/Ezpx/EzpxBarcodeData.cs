using System.Text.RegularExpressions;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

internal static partial class EzpxBarcodeData
{
    public const string Mod43Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%";

    public static bool IsRetail(BarCodeType type) => type is >= BarCodeType.EAN8 and <= BarCodeType.UPCEAdd5 or BarCodeType.EAN13P7;

    public static bool HasCode39CheckDigit(BarCodeType type) => type is BarCodeType.Code39CheckDigit
        or BarCodeType.Code39CheckDigitStart or BarCodeType.Code39ExtendedCheckDigit;

    [GeneratedRegex(@"\^[FVC][0-9]{1,2}|\^[DT](?:[YMDHms]|[+-])")]
    private static partial Regex PrinterVariable();

    public static bool HasPrinterVariable(string data) => PrinterVariable().IsMatch(data);

    [GeneratedRegex(@"\^\^|\^F[0-9]{1,2}")]
    private static partial Regex FieldToken();

    public static bool HasDatabaseField(string data) => FieldToken().Matches(data).Any(m => m.Value != "^^");

    public static bool Digits(string text) => text.Length > 0 && text.All(char.IsAsciiDigit);

    public static NotSupportedException Invalid(BarCodeType type) => new($"Данные не соответствуют формату штрихкода {type}.");

    public static char Mod10(string digits, int oddWeight = 3, int evenWeight = 1)
    {
        int sum = 0;
        for (int i = digits.Length - 1, n = 0; i >= 0; i--, n++)
            sum += (digits[i] - '0') * (n % 2 == 0 ? oddWeight : evenWeight);
        return (char)('0' + (10 - sum % 10) % 10);
    }

    public static char Luhn(string digits, bool doubleLeftmost = false)
    {
        int sum = 0;
        for (int i = 0; i < digits.Length; i++)
        {
            int n = digits[i] - '0';
            if ((doubleLeftmost ? i : digits.Length - 1 - i) % 2 == 0) n *= 2;
            sum += n > 9 ? n - 9 : n;
        }
        return (char)('0' + (10 - sum % 10) % 10);
    }

    public static char Mod43(string data)
    {
        int sum = 0;
        foreach (char c in data)
        {
            if (c is >= 'a' and <= 'z' or '*') continue;
            int index = Mod43Alphabet.IndexOf(c);
            sum += index >= 0 ? index : c;
        }
        return Mod43Alphabet[sum % 43];
    }

    public static string Ean13P7(string data)
    {
        if (HasPrinterVariable(data)) return data;
        if (data.Length is not (12 or 13) || !Digits(data)) throw Invalid(BarCodeType.EAN13P7);
        // GoLabel SAN-4 changes the seventh position, then treats the result as ordinary EAN-13.
        int sum = "0516273849"[data[7] - '0'] + "0246891357"[data[8] - '0']
            + "0594837261"[data[9] - '0'] + "0516273849"[data[10] - '0'] + "0246891357"[data[11] - '0'] - 5 * '0';
        return data[..6] + "0975318642"[(10 - sum % 10) % 10] + data.Substring(7, 5);
    }
}
