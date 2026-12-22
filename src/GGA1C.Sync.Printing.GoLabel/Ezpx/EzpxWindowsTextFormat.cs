using System.Globalization;
using System.Text;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>FrmDataFormat/clsFormat GoLabel II: сохраняются только FormatType и P1–P4.</summary>
public sealed record EzpxWindowsTextFormat(string Type, string P1 = "", string P2 = "", string P3 = "", string P4 = "")
{
    public const string ButtonCaption = "Форматировать настройки вывода";
    public static readonly (string Value, string Caption)[] Types =
    [
        ("None", "Никто"), ("Numeric", "Числовые данные"), ("Date", "Дата"), ("Time", "Время"),
        ("DateTime", "ДатаВремя"), ("Percent", "Процент"), ("InsertStr", "Insert Symbol"), ("StrFmt", "String Format"),
    ];

    public static IReadOnlyList<string> Patterns(string type) => type switch
    {
        "Date" => ["yy/MM/dd", "yyyy/MM/dd", "yyyy/MM/dd ddd", "MM/dd", "MMM-dd", "MMM-dd-yy", "MM/dd/yyyy",
            "M/d/yyyy", "yDDD", "DDD/yy", "DDD/yyyy", "yyww"],
        "Time" => ["HH:mm", "HH:mm:ss", "hh:mm", "hh:mm:ss", "hh:mm tt", "hh:mm:ss tt"],
        "DateTime" => ["yy/MM/dd HH:mm", "yy/MM/dd HH:mm:ss", "yy/MM/dd hh:mm tt", "yy/MM/dd hh:mm:ss tt",
            "yyyy/MM/dd HH:mm", "yyyy/MM/dd HH:mm:ss", "yyyy/MM/dd hh:mm tt", "yyyy/MM/dd hh:mm:ss tt",
            "MM/dd HH:mm:ss", "MM/dd hh:mm:ss tt", "MMM-dd HH:mm:ss", "MMM-dd hh:mm:ss tt", "MM/dd/yyyy HH:mm:ss", "M/d/yyyy HH:mm:ss"],
        _ => [],
    };

    public static EzpxWindowsTextFormat Read(EzpxGraphic shape) => new(shape.FormatType,
        (string?)shape.Element?.Element("P1") ?? "", (string?)shape.Element?.Element("P2") ?? "",
        (string?)shape.Element?.Element("P3") ?? "", (string?)shape.Element?.Element("P4") ?? "");

    public static string Render(EzpxGraphic shape, string data) => Read(shape).Apply(data,
        (string?)shape.Element?.Element("Culture"), (string?)shape.Element?.Element("calendar"));

    public string Apply(string data, string? language = null, string? calendar = null)
    {
        try
        {
            return Type switch
            {
                "Numeric" => Number(data, Math.Clamp(int.Parse(P3), 0, 10), percent: false),
                "Percent" => Number(data, Math.Clamp(int.Parse(P1), 0, 10), percent: true),
                "Date" or "Time" or "DateTime" => Date(data, language, calendar),
                "InsertStr" => Insert(data),
                "StrFmt" => StringMask(data),
                _ => data,
            };
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException or OverflowException)
        {
            return data; // clsFormat.DoFormat оставляет исходные данные при ошибке преобразования.
        }
    }

    private string Number(string data, int decimals, bool percent)
    {
        if (!double.TryParse(data, out var value)) return data;
        if (!percent && P2 == "1") value = Math.Abs(value);
        var digits = decimals == 0 ? "" : "." + new string('0', decimals);
        var format = percent ? "0" + digits + "%" : P4 + (P1 == "1" ? "#,0" : "#0") + digits;
        return value.ToString(format, CultureInfo.CurrentCulture);
    }

    private string Date(string data, string? language, string? calendar)
    {
        var en = CultureInfo.GetCultureInfo("en-US");
        var time = DateTime.Parse(data, en);
        var culture = CultureInfo.CreateSpecificCulture(string.IsNullOrEmpty(language) ? CultureInfo.CurrentCulture.Name : language);
        if (!string.IsNullOrEmpty(calendar))
        {
            var candidate = culture.OptionalCalendars.FirstOrDefault(c => c.GetType().Name == calendar);
            if (candidate is not null) culture.DateTimeFormat.Calendar = candidate;
        }
        var day = time.DayOfYear.ToString("000", CultureInfo.InvariantCulture);
        if (P1 == "yDDD") return (time.Year % 10).ToString(CultureInfo.InvariantCulture) + day;
        var token = P1.Contains("DDD", StringComparison.Ordinal) ? "DDD" : "ww";
        if (!P1.Contains(token, StringComparison.Ordinal)) return time.ToString(P1, culture);
        var value = token == "DDD" ? day : en.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek,
            DayOfWeek.Monday).ToString("00", CultureInfo.InvariantCulture);
        return string.Join(value, P1.Split(token).Select(part => part.Length == 0 ? "" : time.ToString(part, culture)));
    }

    private string Insert(string data)
    {
        var direction = P2.Split(',');
        var limit = P4.Split(',');
        int chunk = int.Parse(P3), max = int.Parse(limit[0]);
        if (direction.Length != 2 || chunk <= 0 || max < 0 || P1.Length == 0) return data;
        bool right = direction[0] != "0", atEnd = direction[1] == "1", hex = limit.Length > 1 && limit[1] == "1";
        var parts = new List<string>();
        int separators = 0;
        if (atEnd) { parts.Add(""); separators++; }
        for (int used = 0; ;)
        {
            int remaining = data.Length - used;
            if (remaining < chunk || max > 0 && separators >= max)
            {
                parts.Add(right ? data[..remaining] : data[used..]);
                break;
            }
            int start = right ? remaining - chunk : used;
            parts.Add(data.Substring(start, chunk));
            used += chunk;
            separators++;
        }
        if (hex)
        {
            for (int i = 0; i < parts.Count && (i == 0 || i <= max); i++)
                if (int.TryParse(parts[i], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int number))
                    parts[i] = number.ToString(CultureInfo.CurrentCulture);
        }
        if (right) parts.Reverse();
        return string.Join(P1, parts);
    }

    private string StringMask(string data)
    {
        var result = new StringBuilder();
        int index = 0;
        foreach (char c in P1)
        {
            if (index >= data.Length) break;
            if (c is >= '0' and <= '9')
            {
                int count = Math.Min(c - '0', data.Length - index);
                result.Append(data, index, count);
                index += count;
            }
            else result.Append(c);
        }
        return result.Append(data.AsSpan(index)).ToString();
    }
}
