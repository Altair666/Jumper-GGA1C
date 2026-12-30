// Полный перенос окон двойного клика текстовых объектов GoLabel II
// (PrinterText, WindowText, WordWrapText, TextBoxForm): состав и названия вкладок,
// видимость пунктов «Основные настройки», чтение/запись XML и модели без лишних изменений.
using System.Globalization;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public sealed record TextDialogTab(string Id, string Title);

public static class TextDialogProperties
{
    public static bool IsSupported(string typeName) =>
        typeName is "Text" or "WindowText" or "WindowTextBox" or "GdiWindowTextBox";

    public static IReadOnlyList<TextDialogTab> DialogTabs(string typeName) => typeName switch
    {
        "Text" =>
        [
            new("fonts", "Шрифты"),
            new("base", "Основные настройки"),
        ],
        "WindowText" =>
        [
            new("text", "Текст"),
            new("fmt", "Форматировать настройки вывода"),
            new("filter", "Filter and Replace"),
            new("trunc", "Truncate"),
            new("base", "Основные настройки"),
        ],
        "WindowTextBox" or "GdiWindowTextBox" =>
        [
            new("box", "Настройки текстового поля"),
            new("para", "Текст"),
            new("fmt", "Форматировать настройки вывода"),
            new("filter", "Filter and Replace"),
            new("trunc", "Truncate"),
            new("base", "Основные настройки"),
        ],
        _ => throw new InvalidOperationException($"Для типа {typeName} окно текста не предусмотрено."),
    };

    public static string FormTitle(string typeName) => typeName switch
    {
        "Text" => "Настройки текста шрифтами принтера",
        "WindowText" => "Настройки текста шрифтами Windows",
        "WindowTextBox" or "GdiWindowTextBox" => "Настройки текстового поля Windows",
        _ => "Настройки текста",
    };

    // ── Видимость специальных пунктов «Основные настройки» (проверено живым дампом и BaseObjectForm) ──
    public static bool IsBox(string typeName) => EzpxTextProperties.IsTextBoxType(typeName);
    public static bool HasDbAlignment(string typeName) => typeName == "Text";
    public static bool HasCheckDigit(string typeName) => typeName == "Text";
    public static bool HasInverse(string typeName) => typeName is "Text" or "WindowText" or "GdiWindowTextBox";
    public static bool HasUtf8(string typeName) => typeName == "Text";
    public static bool HasClock(string typeName) => typeName == "Text";
    public static bool HasWrap(string typeName) => IsBox(typeName);
    public static bool HasDlAi(string typeName) => typeName is "WindowText" or "WindowTextBox" or "GdiWindowTextBox";

    public static readonly (string Value, string Caption)[] RotationCaptions =
    [
        ("Angle0", "0°"), ("Angle90", "90°"), ("Angle180", "180°"), ("Angle270", "270°"),
        ("Angle0_Vertical", "По вертикали 0 °"), ("Angle90_Vertical", "Вертикальный 90 °"),
        ("Angle180_Vertical", "Вертикальный 180 °"), ("Angle270_Vertical", "Вертикальный 270 °"),
    ];

    public static IReadOnlyList<(string Value, string Caption)> DirectionOptions(string typeName) =>
        typeName is "Text" or "WindowText"
            ? RotationCaptions
            : RotationCaptions.Take(4).ToArray();

    public static readonly (string Value, string Caption)[] TextAlignOptions =
        [("Left", "Налево"), ("Center", "По центру"), ("Right", "Направо")];

    public static readonly (string Value, string Caption)[] DbAlignOptions =
        [("Left", "Левый"), ("Center", "Центр"), ("Right", "Правильно")];

    public static readonly string[] FontSizes =
        ["8", "9", "10", "11", "12", "14", "16", "18", "20", "22", "24", "26", "28", "36", "48", "72"];

    public static readonly string[] FontStyles = ["Regular", "Bold", "Italic", "Bold Italic"];

    public static readonly (string Value, string Caption)[] LineSpacings =
    [
        ("Single", "Single"), ("SingleHalf", "1.5 lines"), ("Double", "Double"),
        ("ExactSingle", "At least"), ("Exact", "Exactly"), ("Multiple", "Multiple"),
    ];

    public static readonly (string Value, string Caption)[] FilterRules =
    [
        ("None", "None"), ("NumericOnly", "Numeric Only"), ("HexOnly", "Hex Only"),
        ("AlphaOnly", "Alpha Only"), ("AlphaNumericOnly", "Alpha and Numeric Only"),
        ("Custom", "Custom"), ("RegularExpression", "Regular Expression"),
    ];

    // Порядок подписей — как на DataFormat в GoLabel II.
    public static readonly (string Value, string Caption)[] FormatTypes =
    [
        ("None", "Никто"), ("Numeric", "Числовые данные"), ("Percent", "Процент"),
        ("InsertStr", "Вставить определенные строки между данными"), ("StrFmt", "String Format"),
        ("Date", "Дата"), ("Time", "Время"), ("DateTime", "Дата и время"),
    ];

    /// <summary>Список внутренних шрифтов принтера — _Internal_Key из PrinterText (203/300 dpi).</summary>
    public static IReadOnlyList<(string FontId, string Caption)> BuiltInFontOptions(float dpi)
    {
        bool low = dpi < 250f;
        string[] captions = low
            ? ["A    (6 Points)", "B    (8 Points)", "C    (10 Points)", "D    (12 Points)", "E    (14 Points)",
               "F    (18 Points)", "G    (24 Points)", "H    (30 Points)", "I    (16x26 dots)"]
            : ["A    (4 Points)", "B    (5 Points)", "C    (6 Points)", "D    (8 Points)", "E    (9 Points)",
               "F    (12 Points)", "G    (16 Points)", "H    (20 Points)", "I    (24 Points)", "J    (10x17 dots)"];
        var list = new List<(string, string)> { ("Default", "Default") };
        for (int i = 0; i < captions.Length; i++)
            list.Add((((FontIDs)(i + 1)).ToString(), captions[i]));
        return list;
    }

    public static string FontTabOf(FontSource type) => type switch
    {
        FontSource.BuiltIn_Bitmap_Font => "internal",
        FontSource.DownLoad_Bitmap_Font => "soft",
        FontSource.TrueType_Font => "ttot",
        _ => "asian",
    };

    public static string FontTypeOfTab(string fontTab) => fontTab switch
    {
        "internal" => FontSource.BuiltIn_Bitmap_Font.ToString(),
        "soft" => FontSource.DownLoad_Bitmap_Font.ToString(),
        "ttot" => FontSource.TrueType_Font.ToString(),
        "asian" => FontSource.DownLoad_Asia_Font_1.ToString(),
        _ => throw new InvalidOperationException("Неизвестная вкладка шрифта."),
    };

    private static string Inv(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    private static string Bool(bool b) => b ? "true" : "false";
    private static bool ParseBool(string? raw) => raw is "true" or "1";

    private static string Attr(XElement e, string name, string fallback) => (string?)e.Attribute(name) ?? fallback;
    private static string Elem(XElement e, string name, string fallback) => (string?)e.Element(name)?.Value ?? fallback;

    private static float AttrFloat(XElement e, string name, float fallback) =>
        float.TryParse(Attr(e, name, ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : fallback;

    private static float ElemFloat(XElement e, string name, float fallback) =>
        float.TryParse(Elem(e, name, ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : fallback;

    private static int ElemInt(XElement e, string name, int fallback) =>
        int.TryParse(Elem(e, name, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : fallback;

    private static (string Family, string Size, string Style) ParseFontCmd(XElement e)
    {
        string raw = Attr(e, "FontCmd", "Microsoft Sans Serif,24").TrimEnd('\r', '\n');
        string[] parts = raw.Split(',');
        string family = parts[0].Length > 0 ? parts[0] : "Microsoft Sans Serif";
        string size = parts.Length > 1 && float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var s)
            ? Inv(s) : "24";
        string style = parts.Length > 2 ? parts[2].Trim() : "";
        return (family, size, style);
    }

    private static string BuildFontCmd(string family, string size, bool bold, bool italic, bool underline, bool strikeout)
    {
        string letters = (bold ? "B" : "") + (italic ? "I" : "") + (underline ? "U" : "") + (strikeout ? "S" : "");
        return $"{family},{size},{letters}";
    }

    private static string StyleName(bool bold, bool italic) =>
        bold && italic ? "Bold Italic" : bold ? "Bold" : italic ? "Italic" : "Regular";

    public static Dictionary<string, string> ReadValues(EzpxGraphic shape, float dpi)
    {
        var e = shape.Element!;
        string type = shape.TypeName;
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Direction"] = Attr(e, "Direction", shape.Direction.ToString()),
            ["RemoveEmpty"] = Bool(shape.RemovePreZeroAndEmpty),
            ["IsInverse"] = Bool(EzpxTextProperties.IsInverse(shape)),
            ["GetAiFromDigitalLink"] = Bool(e.Element("GetAiFromDigitalLink") is { } dl ? ParseBool(dl.Value) : shape.GetAiFromDigitalLink),
            ["Alignment"] = Attr(e, "Alignment", shape.Alignment.ToString()),
            ["AlignmentDb"] = shape.Alignment is TextAlignment.Left or TextAlignment.Center or TextAlignment.Right
                ? shape.Alignment.ToString() : "Left",
            ["Bounding"] = Attr(e, "BoundingAlignment", "Top") is "Center" or "Bottom" ? Attr(e, "BoundingAlignment", "Top") : "Top",
            ["AutoFontResize"] = Bool(EzpxTextProperties.ReadBool(shape, "AutoFontResize")),
            ["Hebrew"] = Bool(Attr(e, "FontScript", "Default") == "Hebrew"),
            ["SpaceCropping"] = Bool(EzpxTextProperties.ReadBool(shape, "bSpaceCropping")),
            ["WrapByChar"] = Bool(Elem(e, "WrapMode", "WordWrap") == "WordBreak"),
            ["BoxWidth"] = Inv(shape.BoundRect.Width),
            ["BoxHeight"] = Inv(shape.BoundRect.Height),
        };

        values["AlignmentGrid"] = values["Alignment"] + values["Bounding"];

        var (fcFamily, fcSize, fcStyle) = ParseFontCmd(e);
        bool fcBold = fcStyle.Contains('B'), fcItalic = fcStyle.Contains('I');
        values["FontFamily"] = fcFamily;
        values["FontSize"] = fcSize;
        values["Bold"] = Bool(fcBold);
        values["Italic"] = Bool(fcItalic);
        values["Underline"] = Bool(fcStyle.Contains('U'));
        values["Strikeout"] = Bool(fcStyle.Contains('S'));
        values["FontStyle"] = StyleName(fcBold, fcItalic);

        if (shape is EzpxText text)
        {
            values["IsCheckDigit"] = Bool(text.IsCheckDigit);
            values["IsUTF8"] = Bool(text.IsUTF8);
            values["UsePrinterClock"] = Bool(text.UsePrinterClock);
            values["FontType"] = text.FontType.ToString();
            values["FontId"] = text.FontId.ToString();
            values["Encoding"] = text.Encoding.ToString();
            values["FontHeight"] = Inv(text.FontHeight);
            values["FontWidth"] = Inv(text.FontWidth);
            values["NormalRatio"] = Bool(Math.Abs(text.FontWidth - text.FontHeight) < 0.001f);
            values["TextAlign"] = text.TextAlign is TextAlignment.Center or TextAlignment.Right ? text.TextAlign.ToString() : "Left";
            values["FontFamily"] = string.IsNullOrWhiteSpace(text.FontFamily) ? fcFamily : text.FontFamily;
            values["FontSize"] = Inv(text.FontType == FontSource.TrueType_Font ? text.FontHeight : float.TryParse(fcSize, out var fs) ? fs : 24f);
            values["FontStyle"] = StyleName(text.Bold, text.Italic);
            values["Bold"] = Bool(text.Bold);
            values["Italic"] = Bool(text.Italic);
            values["Underline"] = Bool(text.Underline);
            values["Strikeout"] = Bool(text.Strikeout);
        }

        if (type == "WindowText")
        {
            float fw = AttrFloat(e, "FontWidth", 1000f), fh = AttrFloat(e, "FontHeight", 1000f);
            float ratio = fh > 0 ? fw / fh : 1f;
            values["FontRatio"] = ratio.ToString("0.##", CultureInfo.InvariantCulture);
            values["CharacterSpacingPct"] = Math.Clamp((int)Math.Round(ElemFloat(e, "CharacterSpacingRate", 0f) * 100f), -25, 200)
                .ToString(CultureInfo.InvariantCulture);
            values["VerticalKerningOffset"] = Math.Clamp(ElemInt(e, "VerticalKerningOffset", 0), -50, 50)
                .ToString(CultureInfo.InvariantCulture);
            values["Angle"] = Math.Clamp(ElemInt(e, "Angle", 0), 0, 359).ToString(CultureInfo.InvariantCulture);
        }

        if (IsBox(type))
        {
            values["LineSpacing"] = Attr(e, "LineSpacing", "Single");
            values["LineHeight"] = Attr(e, "LineHeight", "1");
            values["Multiple"] = Attr(e, "Multiple", "10");
            values["DotBeforePara"] = Attr(e, "DotBeforePara", "0");
            values["DotAfterPara"] = Attr(e, "DotAfterPara", "0");
        }

        values["FormatType"] = shape.FormatType;
        foreach (string p in new[] { "P1", "P2", "P3", "P4" }) values[p] = Elem(e, p, "");
        values["CharFilterRule"] = Elem(e, "CharFilterRule", shape.CharFilterRule);
        values["CharFilterData"] = Elem(e, "CharFilterData", "");

        var t = shape.CharTruncateRule;
        values["TrimLeft"] = Bool(t.TrimLeft);
        values["TrimRight"] = Bool(t.TrimRight);
        values["RemoveCharLeft"] = Bool(t.RemoveCharLeft);
        values["RemoveCharLeftNo"] = t.RemoveCharLeftNo.ToString(CultureInfo.InvariantCulture);
        values["RemoveCharRight"] = Bool(t.RemoveCharRight);
        values["RemoveCharRightNo"] = t.RemoveCharRightNo.ToString(CultureInfo.InvariantCulture);
        values["KeepCharLeft"] = Bool(t.KeepCharLeft);
        values["KeepCharLeftNo"] = t.KeepCharLeftNo.ToString(CultureInfo.InvariantCulture);
        values["KeepCharRight"] = Bool(t.KeepCharRight);
        values["KeepCharRightNo"] = t.KeepCharRightNo.ToString(CultureInfo.InvariantCulture);
        values["RemoveDotZero"] = Bool(t.RemoveDotZero);
        return values;
    }

    public static List<(string Find, string Replace)> ReadReplacements(EzpxGraphic shape) =>
        shape.Element?.Element("ReplaceInfoItems")?.Elements("ReplaceInfo")
            .Select(r => (r.Element("FindText")?.Value ?? "", r.Element("ReplaceText")?.Value ?? ""))
            .ToList() ?? [];

    // ── Идемпотентная запись XML ─────────────────────────────────────────────

    private static void SetAttr(XElement e, string name, string value)
    {
        if ((string?)e.Attribute(name) != value) e.SetAttributeValue(name, value);
    }

    private static void SetElem(XElement e, string name, string value)
    {
        if (e.Element(name) is { } existing)
        {
            if (existing.Value != value) existing.Value = value;
        }
        else
        {
            e.Add(new XElement(name, value));
        }
    }

    private static void SetBoolAttr(XElement e, string name, bool value) => SetAttr(e, name, Bool(value));

    // Если узла/атрибута ещё нет и значение равно дефолту чтения — не создаём его (иначе «ОК» без правок портит XML).
    private static void SetElemDef(XElement e, string name, string value, string defaultValue)
    {
        if (e.Element(name) is { } ex)
        {
            if (ex.Value != value) ex.Value = value;
        }
        else if (value != defaultValue)
        {
            e.Add(new XElement(name, value));
        }
    }

    private static void SetAttrDef(XElement e, string name, string value, string defaultValue)
    {
        if ((string?)e.Attribute(name) is { } cur)
        {
            if (cur != value) e.SetAttributeValue(name, value);
        }
        else if (value != defaultValue)
        {
            e.SetAttributeValue(name, value);
        }
    }

    private static void SetBoolAttrDef(XElement e, string name, bool value)
        => SetAttrDef(e, name, Bool(value), "false");

    private static void SetFontCmdSem(XElement e, string family, string size, bool bold, bool italic, bool ul, bool st)
    {
        var cur = ParseFontCmd(e);
        var curStyle = cur.Style;
        bool cb = curStyle.Contains('B'), ci = curStyle.Contains('I');
        bool cu = curStyle.Contains('U'), cs = curStyle.Contains('S');
        string normSize = float.TryParse(size, NumberStyles.Float, CultureInfo.InvariantCulture, out var sv) ? Inv(sv) : size;
        if (cur.Family == family.Trim() && cur.Size == normSize && cb == bold && ci == italic && cu == ul && cs == st)
            return;
        SetAttr(e, "FontCmd", BuildFontCmd(family.Trim(), normSize, bold, italic, ul, st));
    }

    private static string RangeInt(string raw, string label, int min, int max)
    {
        if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) || n < min || n > max)
            throw new InvalidOperationException($"{label}: допустимо целое число от {min} до {max}.");
        return n.ToString(CultureInfo.InvariantCulture);
    }

    private static string RangeFloat(string raw, string label, float min, float max)
    {
        if (!float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var n)
            || float.IsNaN(n) || float.IsInfinity(n) || n < min || n > max)
            throw new InvalidOperationException($"{label}: допустимо число от {min.ToString(CultureInfo.InvariantCulture)} до {max.ToString(CultureInfo.InvariantCulture)}.");
        return Inv(n);
    }

    private static void ApplyBoolAttr(XElement e, IReadOnlyDictionary<string, string> v, string key, string attr, Action<bool> sync)
    {
        if (!v.TryGetValue(key, out var raw)) return;
        bool b = ParseBool(raw);
        SetBoolAttr(e, attr, b);
        sync(b);
    }

    private static void ApplyBoolAttrCur(XElement e, IReadOnlyDictionary<string, string> v, string key, string attr, bool current, Action<bool> sync)
    {
        if (!v.TryGetValue(key, out var raw)) return;
        bool b = ParseBool(raw);
        if (e.Attribute(attr) != null || b != current) SetBoolAttr(e, attr, b);
        sync(b);
    }

    private static void ApplyBoolElem(XElement e, IReadOnlyDictionary<string, string> v, string key, string elem, Action<bool>? sync = null)
    {
        if (!v.TryGetValue(key, out var raw)) return;
        bool b = ParseBool(raw);
        SetElem(e, elem, Bool(b));
        sync?.Invoke(b);
    }

    public static void ApplyValues(EzpxGraphic shape, IReadOnlyDictionary<string, string> v,
        IReadOnlyList<(string Find, string Replace)> replacements, float dpi)
    {
        var e = shape.Element ?? throw new InvalidOperationException("У объекта нет XML.");
        string type = shape.TypeName;
        if (!IsSupported(type)) throw new InvalidOperationException($"Неизвестный тип текста {type}.");
        var text = shape as EzpxText;

        if (v.TryGetValue("Direction", out var dirRaw))
        {
            if (!DirectionOptions(type).Any(o => o.Value == dirRaw))
                throw new InvalidOperationException("Недопустимый угол поворота текста.");
            var direction = Enum.Parse<Orientation>(dirRaw);
            SetAttr(e, "Direction", dirRaw);
            shape.Direction = direction;
        }

        if (v.TryGetValue("RemoveEmpty", out var remRaw)) { bool rem = ParseBool(remRaw); SetElemDef(e, "bRemovePreZeroAndEmpty", Bool(rem), "false"); shape.RemovePreZeroAndEmpty = rem; }

        if (type == "Text" && v.TryGetValue("AlignmentDb", out var alignDb))
        {
            if (alignDb is not ("Left" or "Center" or "Right"))
                throw new InvalidOperationException("Недопустимое выравнивание по базе данных.");
            SetAttr(e, "Alignment", alignDb);
            shape.Alignment = Enum.Parse<TextAlignment>(alignDb);
        }

        if (HasInverse(type) && v.TryGetValue("IsInverse", out var invRaw))
        {
            bool inv = ParseBool(invRaw);
            if (text != null)
            {
                SetBoolAttr(e, "IsInverse", inv);
                text.IsInverse = inv;
            }
            else
            {
                SetElemDef(e, "IsInverse", Bool(inv), "false");
                if (e.Attribute("IsInverse") is not null) SetBoolAttr(e, "IsInverse", inv);
            }
        }

        if (text != null)
        {
            ApplyBoolAttrCur(e, v, "IsCheckDigit", "IsCheckDigit", text.IsCheckDigit, b => text.IsCheckDigit = b);
            ApplyBoolAttrCur(e, v, "IsUTF8", "IsUTF8", text.IsUTF8, b => text.IsUTF8 = b);
            ApplyBoolAttrCur(e, v, "UsePrinterClock", "UsePrinterClock", text.UsePrinterClock, b => text.UsePrinterClock = b);
        }

        if (HasWrap(type) && v.TryGetValue("WrapByChar", out var wrapRaw))
            SetElemDef(e, "WrapMode", ParseBool(wrapRaw) ? "WordBreak" : "WordWrap", "WordWrap");

        if (HasDlAi(type) && v.TryGetValue("GetAiFromDigitalLink", out var dlRaw))
        {
            bool dl = ParseBool(dlRaw);
            bool curDl = e.Element("GetAiFromDigitalLink") is { } dle ? ParseBool(dle.Value) : shape.GetAiFromDigitalLink;
            if (e.Element("GetAiFromDigitalLink") != null || dl != curDl)
                SetElemDef(e, "GetAiFromDigitalLink", Bool(dl), "false");
            shape.GetAiFromDigitalLink = dl;
        }

        // Вкладка «Шрифты» (Text).
        if (text != null)
        {
            if (v.TryGetValue("FontType", out var ftRaw))
            {
                if (!Enum.TryParse<FontSource>(ftRaw, out var ft) || !Enum.IsDefined(ft))
                    throw new InvalidOperationException("Неизвестный тип шрифта.");
                SetAttr(e, "FontType", ft.ToString());
                text.FontType = ft;
            }
            bool btt = text.FontType == FontSource.TrueType_Font;
            // В шаблонах GoLabel у встроенного шрифта бывает <BTrueType>true</BTrueType>: не переписываем
            // этот флаг, пока пользователь не сменил сам тип шрифта (иначе «ОК» без правок портит XML).
            bool ftChanged = v.TryGetValue("FontType", out var ftNow) && ftNow != text.FontType.ToString();
            bool bttXmlCur = e.Element("BTrueType") is { } btEl && ParseBool(btEl.Value);
            if (ftChanged && (e.Element("BTrueType") != null || btt != bttXmlCur))
                SetElem(e, "BTrueType", Bool(btt));
            if (ftChanged) text.BTrueType = btt;

            if (v.TryGetValue("FontId", out var fidRaw))
            {
                if (!Enum.TryParse<FontIDs>(fidRaw, out var fid) || !Enum.IsDefined(fid) || (int)fid < 0 || (int)fid > 26)
                    throw new InvalidOperationException("Неизвестный номер шрифта.");
                if (text.FontType == FontSource.DownLoad_Bitmap_Font && fid == FontIDs.Default) fid = FontIDs.A;
                SetAttr(e, "FontId", fid.ToString());
                text.FontId = fid;
            }

            if (v.TryGetValue("Encoding", out var encRaw))
            {
                if (!Enum.TryParse<FontEncodings>(encRaw, out var enc) || !Enum.IsDefined(enc) || (int)enc < 0 || (int)enc > 26)
                    throw new InvalidOperationException("Неизвестная кодировка шрифта.");
                SetAttr(e, "Encoding", enc.ToString());
                text.Encoding = enc;
            }

            if (v.TryGetValue("FontHeight", out var fhRaw) || v.TryGetValue("FontWidth", out var fwRaw))
            {
                string fhCur = Inv(text.FontHeight), fwCur = Inv(text.FontWidth);
                string fhNew = v.TryGetValue("FontHeight", out var h0) ? h0 : fhCur;
                string fwNew = v.TryGetValue("FontWidth", out var w0) ? w0 : fwCur;
                if (fhNew != fhCur)
                {
                    SetAttr(e, "FontHeight", RangeFloat(fhNew, "Размер шрифта", 1f, text.FontType == FontSource.TrueType_Font ? Math.Max(500f, 144000f / (dpi > 0 ? dpi : 203f)) : 10f));
                    text.FontHeight = float.Parse(fhNew, CultureInfo.InvariantCulture);
                }
                if (fwNew != fwCur)
                {
                    SetAttr(e, "FontWidth", RangeFloat(fwNew, "Горизонтальное увеличение", 1f, text.FontType == FontSource.TrueType_Font ? Math.Max(500f, 144000f / (dpi > 0 ? dpi : 203f)) : 10f));
                    text.FontWidth = float.Parse(fwNew, CultureInfo.InvariantCulture);
                }
            }

            if (v.TryGetValue("TextAlign", out var taRaw))
            {
                if (taRaw is not ("Left" or "Center" or "Right"))
                    throw new InvalidOperationException("Недопустимое выравнивание строки.");
                SetAttr(e, "TextAlign", taRaw);
                text.TextAlign = Enum.Parse<TextAlignment>(taRaw);
            }

            bool anyStyle = v.Keys.Any(k => k is "FontFamily" or "FontSize" or "Bold" or "Italic" or "Underline" or "Strikeout");
            if (anyStyle)
            {
                string fam = v.TryGetValue("FontFamily", out var famRaw) && !string.IsNullOrWhiteSpace(famRaw) ? famRaw : text.FontFamily;
                bool bold = ParseBool(v.GetValueOrDefault("Bold", Bool(text.Bold)));
                bool italic = ParseBool(v.GetValueOrDefault("Italic", Bool(text.Italic)));
                bool ul = ParseBool(v.GetValueOrDefault("Underline", Bool(text.Underline)));
                bool st = ParseBool(v.GetValueOrDefault("Strikeout", Bool(text.Strikeout)));
                string size = text.FontType == FontSource.TrueType_Font
                    ? ((int)Math.Round(text.FontHeight, MidpointRounding.AwayFromZero)).ToString(CultureInfo.InvariantCulture)
                    : ParseFontCmd(e).Size;
                SetFontCmdSem(e, fam, size, bold, italic, ul, st);
                text.FontFamily = fam; text.Bold = bold; text.Italic = italic; text.Underline = ul; text.Strikeout = st;
            }
        }

        // Вкладка «Текст» у WindowText.
        if (type == "WindowText")
        {
            if (v.TryGetValue("FontRatio", out var ratioRaw))
            {
                string norm = RangeFloat(ratioRaw, "Соотношение сторон", 0.1f, 10f);
                float curRatio = AttrFloat(e, "FontHeight", 1000f) is > 0 and var fhCur
                    ? AttrFloat(e, "FontWidth", 1000f) / fhCur : 1f;
                if (norm != Inv(curRatio))
                {
                    float ratio = float.Parse(norm, CultureInfo.InvariantCulture);
                    SetAttr(e, "FontHeight", "1000");
                    SetAttr(e, "FontWidth", Inv(ratio * 1000f));
                }
            }
            if (v.TryGetValue("CharacterSpacingPct", out var csRaw))
            {
                string norm = RangeInt(csRaw, "Character Spacing", -25, 200);
                int pct = int.Parse(norm, CultureInfo.InvariantCulture);
                int curPct = Math.Clamp((int)Math.Round(ElemFloat(e, "CharacterSpacingRate", 0f) * 100f), -25, 200);
                if (pct != curPct)
                    SetElem(e, "CharacterSpacingRate", ((float)pct / 100f).ToString("0.####", CultureInfo.InvariantCulture));
            }
            if (v.TryGetValue("VerticalKerningOffset", out var vkRaw))
            {
                string norm = RangeInt(vkRaw, "Vertical Kerning Offset", -50, 50);
                if (norm != ElemInt(e, "VerticalKerningOffset", 0).ToString(CultureInfo.InvariantCulture))
                    SetElemDef(e, "VerticalKerningOffset", norm, "0");
            }
            if (v.TryGetValue("Angle", out var angRaw))
            {
                string norm = RangeInt(angRaw, "Угол", 0, 359);
                if (norm != Math.Clamp(ElemInt(e, "Angle", 0), 0, 359).ToString(CultureInfo.InvariantCulture))
                    SetElemDef(e, "Angle", norm, "0");
            }
        }

        if ((type is "WindowText" or "WindowTextBox" or "GdiWindowTextBox") && v.TryGetValue("Hebrew", out var hebRaw))
        {
            bool heb = ParseBool(hebRaw);
            if (heb != (Attr(e, "FontScript", "Default") == "Hebrew"))
                SetAttrDef(e, "FontScript", heb ? "Hebrew" : "Default", "Default");
        }

        if ((type is "WindowText" or "GdiWindowTextBox") && v.TryGetValue("SpaceCropping", out var cropRaw))
        {
            bool cr = ParseBool(cropRaw);
            if (e.Attribute("bSpaceCropping") != null || cr != EzpxTextProperties.ReadBool(shape, "bSpaceCropping"))
                SetBoolAttrDef(e, "bSpaceCropping", cr);
        }

        // Вкладка «Настройки текстового поля».
        if (IsBox(type))
        {
            if (v.TryGetValue("Alignment", out var alRaw))
            {
                if (alRaw is not ("Left" or "Center" or "Right" or "Distributed") || (alRaw == "Distributed" && type != "GdiWindowTextBox"))
                    throw new InvalidOperationException("Недопустимое выравнивание текстового поля.");
                if (alRaw != Attr(e, "Alignment", "Left")) SetAttr(e, "Alignment", alRaw);
                shape.Alignment = Enum.Parse<TextAlignment>(alRaw);
            }
            if (type == "GdiWindowTextBox" && v.TryGetValue("Bounding", out var bRaw))
            {
                if (bRaw is not ("Top" or "Center" or "Bottom"))
                    throw new InvalidOperationException("Недопустимое вертикальное выравнивание.");
                SetAttrDef(e, "BoundingAlignment", bRaw, "Top");
            }
            if (v.TryGetValue("BoxWidth", out var bwRaw) || v.TryGetValue("BoxHeight", out var bhRaw))
            {
                string curW = Inv(shape.BoundRect.Width), curH = Inv(shape.BoundRect.Height);
                string newW = v.TryGetValue("BoxWidth", out var bw0) ? bw0 : curW;
                string newH = v.TryGetValue("BoxHeight", out var bh0) ? bh0 : curH;
                float w = shape.BoundRect.Width, h = shape.BoundRect.Height;
                if (newW != curW)
                    w = float.Parse(RangeFloat(newW, "Ширина текстового поля", 1f, 100000f), CultureInfo.InvariantCulture);
                if (newH != curH)
                    h = float.Parse(RangeFloat(newH, "Высота текстового поля", 1f, 100000f), CultureInfo.InvariantCulture);
                if (newW != curW || newH != curH)
                {
                    SetElem(e, "BoundRectWidth", Inv(w));
                    SetElem(e, "BoundRectHeight", Inv(h));
                    if (e.Element("BoundRect") is { } br)
                    {
                        SetElem(br, "Width", Inv(w));
                        SetElem(br, "Height", Inv(h));
                        if (br.Element("Size") is { } sz)
                        {
                            SetElem(sz, "Width", Inv(w));
                            SetElem(sz, "Height", Inv(h));
                        }
                    }
                    else
                    {
                        e.Add(new XElement("BoundRect", new XElement("Width", Inv(w)), new XElement("Height", Inv(h))));
                    }
                    shape.BoundRect = new RectF(shape.BoundRect.X, shape.BoundRect.Y, w, h);
                }
            }
            if (type == "GdiWindowTextBox" && v.TryGetValue("AutoFontResize", out var afRaw))
                SetBoolAttrDef(e, "AutoFontResize", ParseBool(afRaw));
        }

        // Вкладка «Шрифт / абзац» (поля).
        if (IsBox(type))
        {
            if (v.TryGetValue("LineSpacing", out var lsRaw))
            {
                if (!LineSpacings.Any(o => o.Value == lsRaw))
                    throw new InvalidOperationException("Недопустимый межстрочный интервал.");
                SetAttrDef(e, "LineSpacing", lsRaw, "Single");
            }
            if (v.TryGetValue("LineHeight", out var lhRaw))
            {
                string n = RangeInt(lhRaw, "Высота линии", 1, 100000);
                if (!int.TryParse(Attr(e, "LineHeight", "1"), out var curLh) || n != curLh.ToString(CultureInfo.InvariantCulture))
                    SetAttrDef(e, "LineHeight", n, "1");
            }
            if (v.TryGetValue("Multiple", out var muRaw))
            {
                string n = RangeInt(muRaw, "Multiple", 10, 100);
                if (n != RangeInt(Attr(e, "Multiple", "10"), "Multiple", 10, 100)) SetAttrDef(e, "Multiple", n, "10");
            }
            if (v.TryGetValue("DotBeforePara", out var dbRaw))
            {
                string n = RangeInt(dbRaw, "Интервал до", 0, 100000);
                if (n != RangeInt(Attr(e, "DotBeforePara", "0"), "Интервал до", 0, 100000)) SetAttrDef(e, "DotBeforePara", n, "0");
            }
            if (v.TryGetValue("DotAfterPara", out var daRaw))
            {
                string n = RangeInt(daRaw, "Интервал после", 0, 100000);
                if (n != RangeInt(Attr(e, "DotAfterPara", "0"), "Интервал после", 0, 100000)) SetAttrDef(e, "DotAfterPara", n, "0");
            }
        }

        // Группа «Настройка шрифта» (FontCmd) для Windows-текста и полей.
        if (type != "Text" && v.Keys.Any(k => k is "FontFamily" or "FontSize" or "Bold" or "Italic" or "Underline" or "Strikeout"))
        {
            string fam = v.TryGetValue("FontFamily", out var famRaw) && !string.IsNullOrWhiteSpace(famRaw) ? famRaw.Trim() : "Microsoft Sans Serif";
            string size = v.TryGetValue("FontSize", out var szRaw) ? RangeFloat(szRaw, "Размер шрифта", 1f, 500f) : ParseFontCmd(e).Size;
            bool bold = ParseBool(v.GetValueOrDefault("Bold", "false"));
            bool italic = ParseBool(v.GetValueOrDefault("Italic", "false"));
            bool ul = ParseBool(v.GetValueOrDefault("Underline", "false"));
            bool st = ParseBool(v.GetValueOrDefault("Strikeout", "false"));
            SetFontCmdSem(e, fam, size, bold, italic, ul, st);
        }

        // Форматировать настройки вывода.
        if (v.TryGetValue("FormatType", out var fmtRaw))
        {
            if (!FormatTypes.Any(f => f.Value == fmtRaw))
                throw new InvalidOperationException("Неизвестный формат вывода текста.");
            SetElemDef(e, "FormatType", fmtRaw, "None");
            shape.FormatType = fmtRaw;
        }
        foreach (string p in new[] { "P1", "P2", "P3", "P4" })
            if (v.TryGetValue(p, out var pRaw)) SetElemDef(e, p, pRaw, "");

        // Filter and Replace.
        if (v.TryGetValue("CharFilterRule", out var ruleRaw))
        {
            if (!FilterRules.Any(r => r.Value == ruleRaw))
                throw new InvalidOperationException("Неизвестное правило фильтра.");
            SetElemDef(e, "CharFilterRule", ruleRaw, "None");
            shape.CharFilterRule = ruleRaw;
        }
        if (v.TryGetValue("CharFilterData", out var fdRaw)) SetElemDef(e, "CharFilterData", fdRaw, "");

        var currentRepl = ReadReplacements(shape);
        var desiredRepl = replacements ?? [];
        if (!currentRepl.SequenceEqual(desiredRepl))
        {
            var container = e.Element("ReplaceInfoItems");
            if (container == null)
            {
                container = new XElement("ReplaceInfoItems");
                e.Add(container);
            }
            container.RemoveNodes();
            foreach (var (find, replace) in desiredRepl)
                container.Add(new XElement("ReplaceInfo",
                    new XElement("FindText", find ?? ""),
                    new XElement("ReplaceText", replace ?? "")));
            shape.ReplaceInfoCount = desiredRepl.Count;
        }

        // Truncate — элементы внутри <CharTruncateRule> и модель clsCharTruncateRule.
        var t = shape.CharTruncateRule;
        if (TruncateChanged(v, t))
        {
            var te = e.Element("CharTruncateRule");
            if (te == null)
            {
                te = new XElement("CharTruncateRule");
                e.Add(te);
            }
            if (v.TryGetValue("TrimLeft", out var v1)) { t.TrimLeft = ParseBool(v1); SetElem(te, "TrimLeft", Bool(t.TrimLeft)); }
            if (v.TryGetValue("TrimRight", out var v2)) { t.TrimRight = ParseBool(v2); SetElem(te, "TrimRight", Bool(t.TrimRight)); }
            if (v.TryGetValue("RemoveCharLeft", out var v3)) { t.RemoveCharLeft = ParseBool(v3); SetElem(te, "RemoveCharLeft", Bool(t.RemoveCharLeft)); }
            if (v.TryGetValue("RemoveCharLeftNo", out var v4)) { t.RemoveCharLeftNo = int.Parse(RangeInt(v4, "Remove characters from left", 0, 99)); SetElem(te, "RemoveCharLeftNo", t.RemoveCharLeftNo.ToString(CultureInfo.InvariantCulture)); }
            if (v.TryGetValue("RemoveCharRight", out var v5)) { t.RemoveCharRight = ParseBool(v5); SetElem(te, "RemoveCharRight", Bool(t.RemoveCharRight)); }
            if (v.TryGetValue("RemoveCharRightNo", out var v6)) { t.RemoveCharRightNo = int.Parse(RangeInt(v6, "Remove characters from right", 0, 99)); SetElem(te, "RemoveCharRightNo", t.RemoveCharRightNo.ToString(CultureInfo.InvariantCulture)); }
            if (v.TryGetValue("KeepCharLeft", out var v7)) { t.KeepCharLeft = ParseBool(v7); SetElem(te, "KeepCharLeft", Bool(t.KeepCharLeft)); }
            if (v.TryGetValue("KeepCharLeftNo", out var v8)) { t.KeepCharLeftNo = int.Parse(RangeInt(v8, "Keep left character", 0, 99)); SetElem(te, "KeepCharLeftNo", t.KeepCharLeftNo.ToString(CultureInfo.InvariantCulture)); }
            if (v.TryGetValue("KeepCharRight", out var v9)) { t.KeepCharRight = ParseBool(v9); SetElem(te, "KeepCharRight", Bool(t.KeepCharRight)); }
            if (v.TryGetValue("KeepCharRightNo", out var v10)) { t.KeepCharRightNo = int.Parse(RangeInt(v10, "Keep right character", 0, 99)); SetElem(te, "KeepCharRightNo", t.KeepCharRightNo.ToString(CultureInfo.InvariantCulture)); }
            if (v.TryGetValue("RemoveDotZero", out var v11)) { t.RemoveDotZero = ParseBool(v11); SetElem(te, "RemoveDotZero", Bool(t.RemoveDotZero)); }
        }
    }

    private static bool TruncateChanged(IReadOnlyDictionary<string, string> v, CharTruncateRule t) =>
        (v.TryGetValue("TrimLeft", out var a) && ParseBool(a) != t.TrimLeft)
        || (v.TryGetValue("TrimRight", out var b) && ParseBool(b) != t.TrimRight)
        || (v.TryGetValue("RemoveCharLeft", out var c) && ParseBool(c) != t.RemoveCharLeft)
        || (v.TryGetValue("RemoveCharLeftNo", out var d) && d != t.RemoveCharLeftNo.ToString(CultureInfo.InvariantCulture))
        || (v.TryGetValue("RemoveCharRight", out var f) && ParseBool(f) != t.RemoveCharRight)
        || (v.TryGetValue("RemoveCharRightNo", out var g) && g != t.RemoveCharRightNo.ToString(CultureInfo.InvariantCulture))
        || (v.TryGetValue("KeepCharLeft", out var h) && ParseBool(h) != t.KeepCharLeft)
        || (v.TryGetValue("KeepCharLeftNo", out var i) && i != t.KeepCharLeftNo.ToString(CultureInfo.InvariantCulture))
        || (v.TryGetValue("KeepCharRight", out var j) && ParseBool(j) != t.KeepCharRight)
        || (v.TryGetValue("KeepCharRightNo", out var k) && k != t.KeepCharRightNo.ToString(CultureInfo.InvariantCulture))
        || (v.TryGetValue("RemoveDotZero", out var l) && ParseBool(l) != t.RemoveDotZero);
}
