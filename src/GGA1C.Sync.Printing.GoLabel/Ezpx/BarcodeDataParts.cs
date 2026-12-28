using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Одна часть дерева «Содержание данных» (ItemInfoList.Item в QL XML).
/// Kind совпадает с ItemSymbol GoLabel: 1 текст, 2 счётчик ^C, 3 переменная ^V,
/// 4 значение объекта, 5 поле базы ^F, 6 дата ^D, 7 время ^T.</summary>
public sealed record BarcodeDataPart(int Kind, string Value, string? LinkItemLabel = null);

public static class BarcodeDataParts
{
    public const int MaxParts = 64;
    public const int MaxValueLength = 4096;

    private static readonly Regex TokenRegex = new(
        @"(\^C[0-9]{2}|\^V[0-9]{2}|\^F[0-9]{2}|\^D(?:%[ymd])?(?:[+-][0-9]{4}\.[0-9]{2})?|\^T(?:%[HMS])?(?:[+-][0-9]{3}\.[0-5][0-9])?)",
        RegexOptions.Compiled);

    private static readonly Regex DateToken = new(
        @"\A\^D(?:%[ymd])?(?:[+-](?:[0-9]{4}\.[0-9]{2}|[YMH][0-9]{4}))?\z", RegexOptions.Compiled);
    private static readonly Regex TimeToken = new(
        @"\A\^T(?:%[HMS])?(?:[+-][0-9]{3}\.[0-5][0-9])?\z", RegexOptions.Compiled);

    public static IReadOnlyList<BarcodeDataPart> Read(XElement? element, string data)
    {
        var items = element?.Element("ItemInfoList")?.Elements("Item").ToArray();
        if (items is { Length: > 0 and <= MaxParts })
        {
            var list = new List<BarcodeDataPart>(items.Length);
            foreach (var item in items)
            {
                if (!int.TryParse(item.Element("ItemSymbol")?.Value, NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out int kind) || kind is < 1 or > 7)
                {
                    list.Clear();
                    break;
                }
                list.Add(new BarcodeDataPart(kind, item.Element("ItemData")?.Value ?? "",
                    item.Element("LinkItemLabel")?.Value is { Length: > 0 } link ? link : null));
            }
            if (list.Count > 0) return list;
        }
        return Split(data);
    }

    /// <summary>Разбирает строку данных на части так, чтобы конкатенация Value давала исходную строку.</summary>
    public static IReadOnlyList<BarcodeDataPart> Split(string? data)
    {
        data ??= "";
        var result = new List<BarcodeDataPart>();
        int pos = 0;
        foreach (Match m in TokenRegex.Matches(data))
        {
            if (m.Index > pos) result.Add(new BarcodeDataPart(1, data[pos..m.Index]));
            string token = m.Value;
            int kind = token[1] switch
            {
                'C' => 2, 'V' => 3, 'F' => 5, 'D' => 6, _ => 7,
            };
            result.Add(new BarcodeDataPart(kind, token));
            pos = m.Index + m.Length;
        }
        if (pos < data.Length) result.Add(new BarcodeDataPart(1, data[pos..]));
        if (result.Count == 0) result.Add(new BarcodeDataPart(1, data));
        return result;
    }

    public static string Compose(IEnumerable<BarcodeDataPart> parts) => string.Concat(parts.Select(p => p.Value));

    /// <summary>Проверяет части (как ApplyBarcodeDraft для 1D) и возвращает нормализованный список
    /// (для Kind=4 Value заполняется снимком Data связанного объекта). Может выбросить InvalidOperationException.</summary>
    public static IReadOnlyList<BarcodeDataPart> Validate(EzpxLabel label, EzpxGraphic self,
        IReadOnlyList<BarcodeDataPart> parts, bool allowNewLines = true)
    {
        if (parts.Count > MaxParts)
            throw new InvalidOperationException("Не более 64 частей данных.");
        var normalized = new List<BarcodeDataPart>(parts.Count);
        foreach (var part in parts)
        {
            if (part.Value == null || part.Value.Length > MaxValueLength
                || part.Value.Any(c => char.IsControl(c) && !(allowNewLines && c is '\r' or '\n'))
                || part.Kind != 4 && !string.IsNullOrEmpty(part.LinkItemLabel))
                throw new InvalidOperationException("Недопустимая часть данных штрихкода.");

            bool valid = part.Kind switch
            {
                1 => true,
                2 => IsIndex(part.Value, 'C', label.SerialFormat),
                3 => IsIndex(part.Value, 'V', label.VariableFormat),
                4 => false,
                5 => FieldIndex(part.Value) is var field && field >= 0 && field <= EzpxLabel.MaxField,
                6 => DateToken.IsMatch(part.Value),
                7 => TimeToken.IsMatch(part.Value),
                _ => false,
            };
            string? link = null;
            var value = part.Value;
            if (part.Kind == 4 && !string.IsNullOrWhiteSpace(part.LinkItemLabel))
            {
                var sources = label.Shapes.OfType<EzpxGraphic>()
                    .Where(g => !ReferenceEquals(g, self) && g.ItemLabel == part.LinkItemLabel
                        && EzpxObjectProperties.CanHaveTextData(g))
                    .Take(2).ToArray();
                if (sources.Length == 1)
                {
                    value = sources[0].Data;
                    link = part.LinkItemLabel;
                    valid = true;
                }
            }
            if (!valid) throw new InvalidOperationException("Некорректный источник данных штрихкода.");
            XmlConvert.VerifyXmlChars(value);
            normalized.Add(new BarcodeDataPart(part.Kind, value, link));
        }
        string data = Compose(normalized);
        XmlConvert.VerifyXmlChars(data);
        return normalized;
    }

    /// <summary>Пишет Data/DispData/ItemInfoList и форматы даты-времени, обновляя и объект модели.
    /// Повторная запись тех же значений не трогает XDocument (не выставляет HasXmlChanges).</summary>
    public static void WriteXml(EzpxGraphic graphic, IReadOnlyList<BarcodeDataPart>? parts, string data,
        string? dateFormat, string? timeFormat, bool useDisplayedObjectValue)
    {
        if (dateFormat != null && !Regex.IsMatch(dateFormat, @"\Ay[24][ ./-]m[en12][ ./-]dd\z"))
            throw new InvalidOperationException("Некорректный формат даты.");
        if (timeFormat != null && !Regex.IsMatch(timeFormat, @"\A(?:\+h|h)[.:]m[.:]s\+?\z"))
            throw new InvalidOperationException("Некорректный формат времени.");

        var e = graphic.Element!;
        SetNodeValue(e, "Data", data);
        SetNodeValue(e, "DispData", data);
        graphic.Data = data;

        if (parts != null)
        {
            var items = e.Element("ItemInfoList");
            var wanted = parts.Select(p => new XElement("Item",
                new XElement("ItemSymbol", p.Kind.ToString(CultureInfo.InvariantCulture)),
                new XElement("ItemData", p.Value),
                p.LinkItemLabel == null ? null : new XElement("LinkItemLabel", p.LinkItemLabel))).ToList();
            bool same = items != null
                && items.Elements("Item").Count() == wanted.Count
                && items.Elements("Item").Zip(wanted, (a, b) => XNode.DeepEquals(a, b)).All(x => x);
            // Без частей в ItemInfoList GoLabel строит одну часть из Data: если parts — ровно этот разбор,
            // пустой/отсутствующий ItemInfoList оставляем как есть (неизменённое «ОК» не портит XML).
            bool keptImplicit = false;
            if (!same && parts.Count == 1 && (items == null || !items.Elements("Item").Any()))
            {
                var implied = Split(data).Select(q => new BarcodeDataPart(q.Kind, q.Value, q.LinkItemLabel)).ToList();
                if (implied.SequenceEqual(parts.Select(q => new BarcodeDataPart(q.Kind, q.Value, q.LinkItemLabel))))
                {
                    same = true;
                    keptImplicit = true;
                }
            }
            if (!same)
            {
                if (items == null)
                {
                    items = new XElement("ItemInfoList");
                    e.Add(items);
                }
                items.ReplaceNodes(wanted);
            }
            graphic.ItemInfoCount = keptImplicit ? 0 : parts.Count;
        }

        if (dateFormat != graphic.DateFormat)
        {
            SetNodeValue(e, "DateFormat", dateFormat);
            graphic.DateFormat = dateFormat;
        }
        if (timeFormat != graphic.TimeFormat)
        {
            SetNodeValue(e, "TimeFormat", timeFormat);
            graphic.TimeFormat = timeFormat;
        }
        string linkMode = useDisplayedObjectValue && (parts?.Any(p => p.Kind == 4) == true)
            ? "DisplayData" : "OriginalData";
        if (linkMode != graphic.LinkMode)
        {
            SetNodeValue(e, "LinkMode", linkMode);
            graphic.LinkMode = linkMode;
        }
    }

    private static int FieldIndex(string value) => Index(value, 'F');

    private static int Index(string value, char kind) => value.Length == 4 && value[0] == '^' && value[1] == kind
        && char.IsAsciiDigit(value[2]) && char.IsAsciiDigit(value[3]) ? (value[2] - '0') * 10 + value[3] - '0' : -1;

    private static bool IsIndex(string value, char kind, string?[] formats) => Index(value, kind) is var i
        && i >= 0 && i < formats.Length && !string.IsNullOrWhiteSpace(formats[i]);

    private static void SetNodeValue(XElement e, string name, string? value)
    {
        if (e.Element(name) is { } child)
        {
            if (child.Value != (value ?? "")) child.Value = value ?? "";
        }
        else if (e.Attribute(name) is { } attr)
        {
            if (attr.Value != (value ?? "")) attr.Value = value ?? "";
        }
        else if (value != null)
        {
            e.SetElementValue(name, value);
        }
    }
}
