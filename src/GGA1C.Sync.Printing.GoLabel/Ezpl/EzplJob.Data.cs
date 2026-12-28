// Подстановка данных объекта: счётчики ^C, переменные ^V, поля ^F, дата ^D/^T.
// Источник: Graphic.FillPrintingData/FillPrintingDataEZPL/getSerial (QLabelSDK/Graphic.cs:1517,
// :1952, :1236). Окна запроса GoLabel не переносятся: значения даёт PrintValues.
using System.Text.RegularExpressions;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Ezpl;

public sealed partial class EzplJob
{
    // QLabel.DataRow — строка базы при печати из данных (шаг 6). Без базы — null.
    private IReadOnlyList<object?>? _dataRow;

    /// <summary>Graphic.FillPrintingData(bformat, ..., bcmd).</summary>
    /// <param name="measureOnly">
    /// Результат нужен GoLabel только для замера (выравнивание): дату ПК не подставляем, но
    /// побочные эффекты подстановки (выравнивание по формату переменной) сохраняются.
    /// </param>
    /// <summary>
    /// Данные объекта к печати: переменные, счётчики, поля базы. Публичный, потому что
    /// <see cref="IRasterRenderer"/> — часть договора с внешним транспортом (отладочный
    /// MarkerRasterRenderer редактора П12.1 тоже подставляет данные в метки Q).
    /// </summary>
    public string FillPrintingData(EzpxGraphic g, bool bformat, bool bcmd = false, bool measureOnly = false) =>
        FillPrintingDataCore(g, bformat, bcmd, measureOnly, resolvedLinkData: null);

    private string FillPrintingDataCore(EzpxGraphic g, bool bformat, bool bcmd, bool measureOnly, string? resolvedLinkData)
    {
        if (g.FormatType != "None" && !EzpxTextProperties.IsWindowsText(g.TypeName))
        {
            throw new NotSupportedException($"Форматирование данных ({g.FormatType}) не перенесено.");
        }
        string text = FillPrintingDataEZPL(g, bformat, bcmd, usePrinterClock: true, measureOnly, resolvedLinkData);
        // Нативный WindowTextBox.PrintMyToString вызывает FillPrintingDataEZPL напрямую.
        if (g.FormatType != "None" && g.TypeName != "WindowTextBox")
            text = EzpxWindowsTextFormat.Render(g, text);
        string filterRule = g.Element?.Element("CharFilterRule")?.Value ?? g.CharFilterRule;
        if (!string.IsNullOrEmpty(filterRule) && filterRule != "None")
        {
            text = DoCharFilter(text, filterRule, (string?)g.Element?.Element("CharFilterData")?.Value ?? "");
        }
        var replaceItems = g.Element?.Element("ReplaceInfoItems")?.Elements("ReplaceInfo").ToArray();
        if (replaceItems is { Length: > 0 })
        {
            foreach (var item in replaceItems)
            {
                string find = item.Element("FindText")?.Value ?? "";
                string replace = item.Element("ReplaceText")?.Value ?? "";
                if (find.Length > 0)
                {
                    text = text.Replace(find, replace);
                }
            }
            if (g.TypeName is "CurvedText" or "WindowText" or "WinWordArt" or "WindowTextBox")
            {
                text = text.Trim();
            }
        }
        text = g.CharTruncateRule.DoTruncate(text);
        bool parseDl = g.Element?.Element("GetAiFromDigitalLink") is { } dlNode
            ? bool.TryParse(dlNode.Value, out var dlFlag) && dlFlag
            : g.GetAiFromDigitalLink;
        if (parseDl)
        {
            text = GetAiFromDigitalLinkText(text);
        }
        return text;
    }

    private string FillPrintingDataEZPL(EzpxGraphic g, bool bformat, bool bcmd, bool usePrinterClock, bool measureOnly, string? resolvedLinkData = null)
    {
        var matches = new List<(char Label, int Id)>();
        if (g.Prompt != "None" && bformat)
        {
            throw new NotSupportedException($"Объект с окном ввода ({g.Prompt}) не перенесён: значение должен дать хаб.");
        }
        string linkData = resolvedLinkData ?? GetLinkData(g, displayValues: true);
        char[] a = linkData.ToCharArray();
        string text = "";
        bool flag = false;
        int len = linkData.Length;
        var serial = Label.SerialFormat;
        var variable = Label.VariableFormat;
        for (int i = 0; i < len; i++)
        {
            if (a[i] == '^' && !flag)
            {
                if (i != len - 1)
                {
                    if (i == len - 2 && a[i + 1] != 'T' && a[i + 1] != 'D' && a[i + 1] != '^')
                    {
                        text += a[i];
                        text += a[i + 1];
                        i++;
                        flag = false;
                        continue;
                    }
                    if (a[i + 1] is 'C' or 'V' or 'F' or 'T' or 'D' or '^')
                    {
                        flag = true;
                        continue;
                    }
                }
                goto Tail;
            }
            if ((a[i] == 'Y' || a[i] == 'M' || a[i] == 'H') && !flag)
            {
                if (i == len - 1 || i < 3)
                {
                    goto Tail;
                }
                if (a[i - 3] == '^' && (a[i - 2] == 'D' || a[i - 2] == 'T') && (a[i - 1] == '+' || a[i - 1] == '-') && a[i + 1] == 'V')
                {
                    text += a[i];
                    flag = true;
                    continue;
                }
            }
            if (flag)
            {
                switch (a[i])
                {
                    case '^':
                        text += bformat ? "^^" : "^";
                        flag = false;
                        continue;
                    case 'D':
                    case 'T':
                        if (!bformat || !usePrinterClock)
                        {
                            matches.Add((a[i], text.Length));
                        }
                        text += "^" + a[i];
                        flag = false;
                        continue;
                    case 'C':
                    {
                        if (i + 1 != len && char.IsDigit(a[i + 1]))
                        {
                            int num = a[i + 1] - '0';
                            if (i + 2 == len || !char.IsDigit(a[i + 2]) || EzpxLabel.MaxSerial <= 10)
                            {
                                if (!string.IsNullOrEmpty(serial[num]))
                                {
                                    if (!bformat || !bcmd)
                                    {
                                        text += GetSerial(g, serial[num]!.Split(',')[0], !string.IsNullOrEmpty(Label.SerialCustomSequence[num]));
                                        i++;
                                    }
                                    else
                                    {
                                        text += "^C";
                                    }
                                }
                                else
                                {
                                    text += "^C";
                                }
                                flag = false;
                                continue;
                            }
                            int num2 = num * 10 + a[i + 2] - '0';
                            if (num2 < EzpxLabel.MaxSerial)
                            {
                                if (!string.IsNullOrEmpty(serial[num2]))
                                {
                                    if (!bformat || !bcmd)
                                    {
                                        text += GetSerial(g, serial[num2]!.Split(',')[0], !string.IsNullOrEmpty(Label.SerialCustomSequence[num2]));
                                        i += 2;
                                    }
                                    else
                                    {
                                        text += "^C";
                                    }
                                }
                                else
                                {
                                    text += "^C";
                                }
                                flag = false;
                                continue;
                            }
                        }
                        text += "^C";
                        flag = false;
                        continue;
                    }
                    case 'V':
                    {
                        if (i + 1 != len && char.IsDigit(a[i + 1]))
                        {
                            int num = a[i + 1] - '0';
                            if (i + 2 == len || !char.IsDigit(a[i + 2]))
                            {
                                if (!string.IsNullOrEmpty(variable[num]))
                                {
                                    string[] parts = variable[num]!.Split(',');
                                    if (!bformat)
                                    {
                                        text += "0".PadLeft(Convert.ToInt16(parts[0]), '0');
                                        i++;
                                    }
                                    else if (bcmd)
                                    {
                                        text += VariableTagText(a, i);
                                    }
                                    else
                                    {
                                        if (parts.Length < 4)
                                        {
                                            text += " ";
                                        }
                                        else
                                        {
                                            int totalWidth = Convert.ToInt16(parts[0]);
                                            string value = VariableValue(parts);
                                            CheckFloatFormat(num);
                                            if (value.Length >= totalWidth)
                                            {
                                                text += value;
                                            }
                                            else if (parts[2][1] == 'r')
                                            {
                                                text += value.PadLeft(totalWidth, ' ');
                                            }
                                            else
                                            {
                                                text += parts[2][1] != 'c' ? value : value.PadLeft(totalWidth - (totalWidth - value.Length) / 2, ' ');
                                            }
                                        }
                                        i++;
                                    }
                                    flag = false;
                                }
                                else
                                {
                                    text += VariableTagText(a, i);
                                    flag = false;
                                }
                                continue;
                            }
                            int num2 = num * 10 + a[i + 2] - '0';
                            if (num2 <= EzpxLabel.MaxVariable)
                            {
                                if (!string.IsNullOrEmpty(variable[num2]))
                                {
                                    string[] parts = variable[num2]!.Split(',');
                                    if (!bformat)
                                    {
                                        if (parts.Length == 1)
                                        {
                                            parts = (parts[0] + ",Prompt,jl8").Split(',');
                                        }
                                        else if (parts.Length == 2)
                                        {
                                            parts = (parts[0] + "," + parts[1] + ",jl8").Split(',');
                                        }
                                        SetAlignmentFromFormat(g, parts[2]);
                                        if (parts[1].StartsWith("V#OP", StringComparison.Ordinal))
                                        {
                                            text = g is not EzpxBarCode ? "##,##" : "000000000000";
                                        }
                                        else if (parts.Length < 4)
                                        {
                                            int totalWidth = Convert.ToInt16(parts[0]);
                                            bool dateOffset = i > 3 && a[i - 4] == '^' && (a[i - 3] == 'D' || a[i - 3] == 'T')
                                                && (a[i - 2] == '+' || a[i - 2] == '-') && (a[i - 1] == 'Y' || a[i - 1] == 'M' || a[i - 1] == 'H');
                                            text += dateOffset ? "0000.00" : "0".PadLeft(totalWidth, '0');
                                        }
                                        else
                                        {
                                            int totalWidth = Convert.ToInt16(parts[0]);
                                            string value = VariableValue(parts);
                                            if (Label.VariableOpFormat.Contains("V#SETZERO,V" + num2.ToString().PadLeft(2, '0')))
                                            {
                                                if (value.Trim() == "")
                                                {
                                                    value = value.Trim();
                                                }
                                                value = value.PadLeft(totalWidth, '0');
                                            }
                                            CheckFloatFormat(num2);
                                            text += value;
                                            if (value.Length < totalWidth)
                                            {
                                                SetAlignmentFromFormat(g, parts[2]);
                                            }
                                        }
                                        i += 2;
                                    }
                                    else if (bcmd)
                                    {
                                        text += VariableTagText(a, i);
                                    }
                                    else
                                    {
                                        if (parts.Length < 4)
                                        {
                                            text += " ";
                                        }
                                        else
                                        {
                                            int totalWidth = Convert.ToInt16(parts[0]);
                                            string value = VariableValue(parts);
                                            CheckFloatFormat(num2);
                                            text += value;
                                            if (value.Length < totalWidth)
                                            {
                                                SetAlignmentFromFormat(g, parts[2]);
                                            }
                                        }
                                        i += 2;
                                    }
                                    flag = false;
                                }
                                else
                                {
                                    text += VariableTagText(a, i);
                                    flag = false;
                                }
                                continue;
                            }
                        }
                        text += VariableTagText(a, i);
                        flag = false;
                        continue;
                    }
                    case 'F':
                    {
                        if (a.Length > i + 2 && a[i + 1] == 'P' && a[i + 2] == 'G')
                        {
                            throw new NotSupportedException("Номер страницы базы (^FPG) не перенесён.");
                        }
                        if (i + 1 != len && char.IsDigit(a[i + 1]))
                        {
                            int num = a[i + 1] - '0';
                            if (i + 2 == len || !char.IsDigit(a[i + 2]))
                            {
                                // GoLabel: исключение (нет строки базы) — continue без сброса флага.
                                if (_dataRow == null || num >= _dataRow.Count)
                                {
                                    continue;
                                }
                                text += _dataRow[num]?.ToString();
                                i++;
                                flag = false;
                                continue;
                            }
                            int num2 = num * 10 + a[i + 2] - '0';
                            if (num2 <= EzpxLabel.MaxField)
                            {
                                if (_dataRow != null)
                                {
                                    if (num2 >= _dataRow.Count)
                                        throw new InvalidOperationException($"В строке базы нет поля F{num2:D2}.");
                                    if (_dataRow[num2] is DateTime date)
                                    {
                                        text += date.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                                    }
                                    else
                                    {
                                        text += _dataRow[num2]?.ToString();
                                        if (g.ReplaceSpecialCharFromDB)
                                        {
                                            text = SpecialCharConverter.Convert(text);
                                        }
                                    }
                                }
                                i += 2;
                                flag = false;
                                continue;
                            }
                        }
                        text += "^F";
                        flag = false;
                        continue;
                    }
                }
            }
        Tail:
            if (!flag)
            {
                text += a[i];
            }
            else
            {
                flag = false;
            }
        }
        if (string.IsNullOrEmpty(text))
        {
            return " ";
        }
        if ((bformat && usePrinterClock) || matches.Count == 0 || measureOnly)
        {
            return text;
        }
        string dFormat = string.IsNullOrEmpty(g.DateFormat) ? Label.DateFormat ?? "y2-me-dd" : g.DateFormat;
        string tFormat = string.IsNullOrEmpty(g.TimeFormat) ? Label.TimeFormat ?? "h:m:s" : g.TimeFormat;
        return ConvDateTimeToStrEZPL(text, dFormat, tFormat, matches);
    }

    /// <summary>
    /// MyTimeDate.ConvDateTimeToStrEZPL (QLabelSDK/MyTimeDate.cs:241), bShowNowDateTime = true: дата
    /// ПК подставляется в данные (штрихкод растром). Часы — PrintValues.Clock, не DateTime.Now.
    /// Используются нативные метки даты/времени, включая сдвиг на дни/часы или часы/минуты.
    /// </summary>
    private string ConvDateTimeToStrEZPL(string input, string dFormat, string tFormat, List<(char Label, int Id)> matches)
    {
        DateTime now = _values.Clock.GetLocalNow().DateTime;
        var en = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
        string text = input.Substring(0, matches[0].Id);
        for (int k = 0; k < matches.Count; k++)
        {
            int start = matches[k].Id;
            int remain = k != matches.Count - 1 ? matches[k + 1].Id - start : input.Length - start;
            string part = input.Substring(start, remain);
            if (matches[k].Label == 'T')
            {
                var time = Regex.Match(part, @"\A\^T(?:%(?<part>[HMS]))?(?:(?<sign>[+-])(?<hour>[0-9]{3})\.(?<minute>[0-5][0-9]))?");
                int minutes = time.Groups["hour"].Success ? (ReadNumber(time, "hour") * 60 + ReadNumber(time, "minute")) * Sign(time) : 0;
                string format = time.Groups["part"].Value switch
                {
                    "H" => "HH", "M" => "mm", "S" => "ss", _ => tFormat
                        .Replace("h", tFormat.EndsWith('+') ? "hh" : "HH", StringComparison.Ordinal)
                        .Replace("m", "mm", StringComparison.Ordinal).Replace("s", "ss", StringComparison.Ordinal)
                        .Replace("+", tFormat.StartsWith('+') ? "tt " : " tt", StringComparison.Ordinal),
                };
                text += now.AddMinutes(minutes).ToString(format, en) + part[time.Length..];
                continue;
            }
            var date = Regex.Match(part, @"\A\^D(?:%(?<part>[ymd]))?(?<sign>[+-])(?:(?<calendar>[YM])(?<amount>[0-9]{4})|(?<day>[0-9]{4})\.(?<hour>[0-9]{2}))");
            if (date.Success && (date.Groups["day"].Success || date.Groups["part"].Success))
            {
                int sign = Sign(date);
                DateTime run = date.Groups["calendar"].Value switch
                {
                    "Y" => now.AddYears(sign * ReadNumber(date, "amount")),
                    "M" => now.AddMonths(sign * ReadNumber(date, "amount")),
                    _ => now.AddHours(sign * (ReadNumber(date, "day") * 24 + ReadNumber(date, "hour"))),
                };
                text += (date.Groups["part"].Success ? run.ToString(DateFormatPart(date.Groups["part"].Value[0], dFormat), en)
                    : RunDateFormat(run, dFormat, en)) + part[date.Length..];
                continue;
            }
            if (remain >= 8 && Regex.IsMatch(part.Substring(0, 8), @"\b[+-][YMH]\d{4}"))
            {
                // Get_YMHxxxxyy_Date: «^D+Y0000[.yy]».
                string tail = input.Substring(start + 4);
                if (tail.Length > 7)
                {
                    tail = tail.Substring(0, 7);
                }
                string[] pieces = tail.Split('.');
                int digits = NumericLen(pieces[0], 4);
                int fraction = pieces.Length > 1 && pieces[0].Length <= 4 && digits == pieces[0].Length ? NumericLen(pieces[1], 2) : 0;
                if (fraction != 0)
                {
                    throw new NotSupportedException("Сдвиг даты с дробной частью не перенесён.");
                }
                int length = digits + 4;
                int amount = int.Parse(pieces[0].Substring(0, digits), System.Globalization.CultureInfo.InvariantCulture);
                DateTime run = part.Substring(2, 2) switch
                {
                    "+Y" => now.AddYears(now.Year + amount > 9999 ? (now.Year + amount) % 10000 - now.Year : amount),
                    "-Y" => now.AddYears(-(now.Year - amount < 0 ? -((10000 + now.Year - amount) % 10000 - now.Year) : amount)),
                    "+M" => now.AddMonths(amount),
                    "-M" => now.AddMonths(-amount),
                    "+H" => now.AddHours(amount),
                    _ => now.AddHours(-amount),
                };
                text += RunDateFormat(run, dFormat, en);
                text += input.Substring(start + length, remain - length);
            }
            else if (remain >= 4 && part.Substring(2, 2) is "%y" or "%m" or "%d")
            {
                // GoLabel форматирует текущей культурой: для yy/MM/dd цифры те же.
                text += now.ToString(DateFormatPart(part[3], dFormat), System.Globalization.CultureInfo.InvariantCulture);
                text += input.Substring(start + 4, remain - 4);
            }
            else
            {
                text += RunDateFormat(now, dFormat, en) + part[2..];
            }
        }
        return text;

        static int ReadNumber(Match m, string key) => int.Parse(m.Groups[key].Value, System.Globalization.CultureInfo.InvariantCulture);
        static int Sign(Match m) => m.Groups["sign"].Value == "-" ? -1 : 1;
    }

    private static int NumericLen(string data, int max)
    {
        int n = 0;
        for (int i = 0; i < data.Length; i++)
        {
            if (char.IsAsciiDigit(data[i]))
            {
                n = i + 1;
                if (n >= max)
                {
                    break;
                }
            }
        }
        return n;
    }

    /// <summary>MyTimeDate.GetDateFormat: часть формата даты («y2-me-dd») для %y, %m, %d.</summary>
    private static string DateFormatPart(char ymd, string format)
    {
        if (ymd == 'y')
        {
            string f = format.Substring(0, 2);
            return f.Contains("y2") ? f.Replace("y2", "yy") : f.Replace("y4", "yyyy");
        }
        if (ymd == 'm')
        {
            return format.Substring(3, 2).Replace("mn", "MM").Replace("me", "MM").Replace("m1", "MMM").Replace("m2", "MMMM");
        }
        return format.Substring(6, 2);
    }

    /// <summary>MyTimeDate.GetRunDateFormat без недель, юлианского дня и дня недели.</summary>
    private static string RunDateFormat(DateTime run, string format, System.Globalization.CultureInfo en)
    {
        if (format.Contains("wy") || format.Contains("jj"))
        {
            throw new NotSupportedException($"Формат даты «{format}» (неделя, юлианский день) не перенесён.");
        }
        string f = format.Contains("y2") ? format.Replace("y2", "yy") : format.Replace("y4", "yyyy");
        f = f.Replace("mn", "MM").Replace("me", "MMM").Replace("m1", "MMM").Replace("m2", "MMMM");
        return f.Contains("yy") || f.Contains("MM") || f.Contains("dd") ? run.ToString(f, en) : f;
    }

    private static string VariableTagText(char[] a, int i) =>
        i <= 0 || a[i] != 'V' || (a[i - 1] != 'Y' && a[i - 1] != 'M' && a[i - 1] != 'H') ? "^V" : "V";

    /// <summary>Значение из формата переменной «ширина,подсказка,выравнивание,значение[,...],режим».</summary>
    private static string VariableValue(string[] parts)
    {
        if (parts.Length <= 5)
        {
            return parts[3];
        }
        string value = parts[3];
        for (int k = 4; k < parts.Length - 1; k++)
        {
            value = value + "," + parts[k];
        }
        return value;
    }

    // QLabel.FLOATFORMATx заполняет ParseVariableOpEZPL — только при VariableOpFormat (не перенесено).
    private void CheckFloatFormat(int index)
    {
        if (Label.VariableOpFormat.Count > 0)
        {
            throw new NotSupportedException("Операции над переменными (VariableOpFormat) не перенесены.");
        }
    }

    /// <summary>Побочный эффект подстановки переменной: Alignment объекта по формату («jl», «jr», «jc»).</summary>
    private static void SetAlignmentFromFormat(EzpxGraphic g, string format)
    {
        if (g.TypeName == "CurvedText")
        {
            return;
        }
        if (g.Direction > Orientation.Angle270)
        {
            g.Alignment = TextAlignment.Left;
        }
        else if (format[1] == 'r')
        {
            g.Alignment = TextAlignment.Right;
        }
        else if (format[1] == 'c')
        {
            g.Alignment = TextAlignment.Center;
        }
        else if (format[1] == 'l')
        {
            g.Alignment = TextAlignment.Left;
        }
    }

    /// <summary>Graphic.GetLinkData: живое значение объекта, со снимком ItemData при отсутствии источника.</summary>
    private string GetLinkData(EzpxGraphic graphic, bool displayValues = false)
    {
        return Resolve(graphic, new HashSet<EzpxGraphic>());

        string Resolve(EzpxGraphic g, HashSet<EzpxGraphic> path)
        {
            if (g.ItemInfoCount == 0 || g.LinkMode != "DisplayData") return g.Data;
            if (!path.Add(g) || path.Count > 64)
                throw new InvalidOperationException("Циклическая или слишком длинная цепочка связей объектов этикетки.");
            var result = new System.Text.StringBuilder();
            var items = g.Element?.Element("ItemInfoList")?.Elements("Item") ?? [];
            foreach (var item in items)
            {
                string value = (string?)item.Element("ItemData") ?? "";
                if ((string?)item.Element("ItemSymbol") == "4" && (string?)item.Element("LinkItemLabel") is { Length: > 0 } name)
                {
                    var sources = Label.Shapes.OfType<EzpxGraphic>().Where(s => s.ItemLabel == name).Take(2).ToArray();
                    if (sources.Length > 1) throw new InvalidOperationException("Связь указывает на неоднозначное имя объекта этикетки.");
                    if (sources.Length == 1)
                    {
                        var source = sources[0];
                        value = Resolve(source, path);
                        if (displayValues)
                        {
                            // Значение уже отформатировано источником; не разбираем полученные ^D/^T/^V как новые команды.
                            value = FillPrintingDataCore(source, bformat: false, bcmd: false, measureOnly: false, value)
                                .Replace("^", "^^", StringComparison.Ordinal);
                        }
                    }
                }
                if (value.Length > 32768 - result.Length) throw new InvalidOperationException("Слишком длинные данные связанных объектов.");
                result.Append(value);
            }
            path.Remove(g);
            return result.ToString();
        }
    }

    public string? PreviewComposedBarcode(EzpxGraphic barcode, IReadOnlyList<object?>? record)
    {
        if (MissingField(GetLinkData(barcode), record)) return null;
        _dataRow = record;
        try { return FillPrintingData(barcode, bformat: false); }
        finally { _dataRow = null; }
    }

    private static bool MissingField(string data, IReadOnlyList<object?>? record)
    {
        foreach (Match match in Regex.Matches(data, @"\^\^|\^F(?<index>[0-9]{1,2}|PG)"))
        {
            if (!match.Groups["index"].Success) continue;
            if (record == null || !int.TryParse(match.Groups["index"].Value, out int index) || index >= record.Count || record[index] == null)
                return true;
        }
        return false;
    }

    // Как GetDisplayData в GoLabel: подстановка для каждой части отдельно, до обрезки всего штрихкода.
    public string?[] PreviewPartValues(EzpxGraphic barcode, IReadOnlyList<object?>? record)
    {
        var items = barcode.Element?.Element("ItemInfoList")?.Elements("Item") ?? [];
        _dataRow = record;
        try
        {
            return items.Select(item =>
            {
                var value = (string?)item.Element("ItemData") ?? "";
                if ((string?)item.Element("ItemSymbol") == "1") return null;
                try
                {
                    if ((string?)item.Element("ItemSymbol") == "4" && barcode.LinkMode == "DisplayData")
                    {
                        var source = Label.Shapes.OfType<EzpxGraphic>().SingleOrDefault(g => g.ItemLabel == (string?)item.Element("LinkItemLabel"));
                        if (source != null)
                            return MissingField(GetLinkData(source), record) ? null : FillPrintingData(source, bformat: false);
                    }
                    if (MissingField(value, record)) return null;
                    return FillPrintingDataEZPL(barcode, false, false, true, false, value);
                }
                catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException or ArgumentException or FormatException or OverflowException or IndexOutOfRangeException)
                {
                    return null;
                }
            }).ToArray();
        }
        finally { _dataRow = null; }
    }

    /// <summary>Graphic.getSerial: значение счётчика без префикса системы счисления.</summary>
    private static string GetSerial(EzpxGraphic g, string sub, bool isCustomSeq)
    {
        char[] trim = ['0', ' '];
        char c = sub[0];
        bool prefixed = !(c >= '0' && c <= '9') && c != ' ' && !isCustomSeq && (c is 'A' or 'a' or 'C' or 'c');
        string value = prefixed ? sub.Substring(1) : sub;
        return g.RemovePreZeroAndEmpty ? value.TrimStart(trim) : value;
    }
}
