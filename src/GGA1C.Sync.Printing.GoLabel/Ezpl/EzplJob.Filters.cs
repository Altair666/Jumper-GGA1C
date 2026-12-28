// Фильтр символов и извлечение AI из GS1 Digital Link при подстановке данных.
// Источник: clsCharFilter.DoFilter (QLabelSDK/clsCharFilter.cs) и
// Graphic.Get_AI_From_GS1_DigitalLink (QLabelSDK/Graphic.cs:1557).
using System.Text.RegularExpressions;

namespace GGA1C.Sync.Printing.GoLabel.Ezpl;

public sealed partial class EzplJob
{
    private static string DoCharFilter(string data, string rule, string filterData)
    {
        try
        {
            switch (rule)
            {
                case "None" or "":
                    return data;
                case "AlphaNumericOnly":
                    return Regex.Replace(data, "[^A-Za-z0-9]", "");
                case "AlphaOnly":
                    return Regex.Replace(data, "[^A-Za-z]", "");
                case "NumericOnly":
                    return Regex.Replace(data, "[^0-9]", "");
                case "HexOnly":
                    return Regex.Replace(data, "[^A-Fa-f0-9]", "");
                case "RegularExpression":
                    return Regex.Replace(data, filterData, "");
                case "Custom":
                    if (filterData.Replace("0", "", StringComparison.Ordinal) == "")
                    {
                        return data.PadLeft(filterData.Length, '0');
                    }
                    return Regex.Replace(data, "[^" + filterData + "]", "");
                default:
                    return data;
            }
        }
        catch (Exception)
        {
            return data;
        }
    }

    private static string GetAiFromDigitalLinkText(string data)
    {
        if (!data.StartsWith("http", StringComparison.Ordinal))
        {
            return data;
        }
        string text = "";
        string[] array = data.Split('?');
        string[] array2 = array[0].Split('/');
        int num = array2.Length - 1;
        while (num > -1 && num - 1 >= 0)
        {
            string text2 = array2[num - 1];
            string text3 = array2[num];
            if (!int.TryParse(text2, out _))
            {
                break;
            }
            text = "(" + text2 + ")" + text3 + "\r\n" + text;
            num -= 2;
        }
        if (array.Length > 1)
        {
            foreach (string pair in array[1].Split('&'))
            {
                string[] kv = pair.Split('=');
                if (kv.Length > 0 && int.TryParse(kv[0], out _))
                {
                    text += "(" + kv[0] + ")";
                    if (kv.Length > 1)
                    {
                        text += kv[1];
                    }
                    text += "\r\n";
                }
            }
        }
        if (text.EndsWith("\r\n", StringComparison.Ordinal))
        {
            text = text[..^2];
        }
        return text;
    }
}
