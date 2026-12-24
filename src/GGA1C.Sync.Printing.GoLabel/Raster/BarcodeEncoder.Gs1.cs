using System.Text;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

internal static partial class BarcodeEncoder
{
    private static (string Data, string Caption) Gs1Data(string data)
    {
        // EZPL uses &G for explicit FNC1 separators. Parenthesised AIs are HRI, not part of the payload.
        var ais = EzpxGs1Text.ApplicationIdentifier().Matches(data);
        if (ais.Count == 0 || ais[0].Index != 0)
        {
            if (data.StartsWith("00", StringComparison.Ordinal) || data.StartsWith("01", StringComparison.Ordinal))
            {
                int length = data[1] == '0' ? 18 : 14;
                if (data.Length >= length + 1)
                {
                    string digits = data.Substring(2, length - 1);
                    if (EzpxBarcodeData.Digits(digits))
                    {
                        string rest = data.Length == length + 1 ? "" : data[(length + 2)..];
                        data = data[..2] + digits + EzpxBarcodeData.Mod10(digits) + rest;
                    }
                }
            }
            return (data, data.Replace("&G", " ", StringComparison.Ordinal).Replace('\x1d', ' '));
        }

        var payload = new StringBuilder(data.Length);
        var caption = new StringBuilder(data.Length);
        for (int i = 0; i < ais.Count; i++)
        {
            string ai = ais[i].Groups[1].Value;
            int start = ais[i].Index + ais[i].Length;
            int end = i + 1 == ais.Count ? data.Length : ais[i + 1].Index;
            string item = data[start..end];
            if (item.EndsWith("&G", StringComparison.Ordinal)) item = item[..^2];
            if (item.EndsWith('\x1d')) item = item[..^1];
            int length = EzpxGs1Text.PredefinedLength(ai);
            if (ai is "00" or "01" or "02" && (item.Length == length - 1 || item.Length == length) && EzpxBarcodeData.Digits(item))
                item = item[..(length - 1)] + EzpxBarcodeData.Mod10(item[..(length - 1)]);
            if (item.Length == 0 || length != 0 && (item.Length != length || !EzpxBarcodeData.Digits(item)))
                throw EzpxBarcodeData.Invalid(BarCodeType.EAN128);
            payload.Append(ai).Append(item);
            if (length == 0 && i < ais.Count - 1) payload.Append(Fnc1);
            caption.Append('(').Append(ai).Append(')').Append(item);
        }
        return (payload.ToString(), caption.ToString());
    }
}
