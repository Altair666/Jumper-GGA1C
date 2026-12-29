using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>
/// П17.10, этап «текст»: точечные правки текстовых блоков в правой панели. Подписи — из
/// русских ресурсов GoLabel II с уточнениями пользователя для компактной панели.
/// </summary>
public static class EzpxTextProperties
{
    public const string RotateCaption = "Поворот";
    public const string ExpandHorizCaption = "Horiz. Расширять";
    public const string ExpandVertCaption = "Verti. Расширять";
    public const string HorizontalAlignCaption = "гориз. выр.";
    public const string BoxWidthCaption = "Ширина";
    public const string BoxHeightCaption = "Высота";
    public const string CropCaption = "Обрезка пространства";
    public const string AttachTopCaption = "Прикрепить текст вверх";
    public const string AlignCaption = "Выравнивание";
    public const string AlignLeftCaption = "слева";
    public const string AlignCenterCaption = "по центру";
    public const string AlignRightCaption = "справа";
    public const string PointSizeCaption = "Размер точки";
    public const string AspectRatioCaption = "Соотношение сторон";
    public const string VerticalAlignCaption = "верт. выр.";
    public const string AutoFitCaption = "Автоматически настраивать размер шрифта в соответствии с окном";

    /// <summary>Пункты «Поворот» — как в нативном списке (UC_Base, comboItem5–8).</summary>
    public static readonly (int Degrees, string Caption)[] Rotations =
    [
        (0, "По вертикали 0 °"),
        (90, "Вертикальный 90 °"),
        (180, "Вертикальный 180 °"),
        (270, "Вертикальный 270 °"),
    ];

    public static readonly (string Value, string Caption)[] WindowsDirections =
    [
        ("Angle0", "0°"), ("Angle90", "90°"), ("Angle180", "180°"), ("Angle270", "270°"),
        ("Angle0_Vertical", "По вертикали 0 °"), ("Angle90_Vertical", "Вертикальный 90 °"),
        ("Angle180_Vertical", "Вертикальный 180 °"), ("Angle270_Vertical", "Вертикальный 270 °"),
    ];

    public static bool IsWindowsText(string typeName) => typeName == "WindowText" || IsTextBoxType(typeName);

    /// <summary>Тип и слот как в боковой панели GoLabel II (SvgArtiste).</summary>
    public static string? PrinterFontType(EzpxText text) => text.FontType switch
    {
        FontSource.BuiltIn_Bitmap_Font => $"Внутренний шрифт ({text.FontId})",
        FontSource.TrueType_Font => "True Type / Open Type Font " +
            (text.FontId == FontIDs.Default ? "(Built-in)" : $"(T{text.FontId})"),
        FontSource.DownLoad_Bitmap_Font => $"Мягкий шрифт (V{text.FontId})",
        >= FontSource.DownLoad_Asia_Font_1 and <= FontSource.DownLoad_Asia_Font_8 =>
            $"Азиатский шрифт (AZ{(int)text.FontType - (int)FontSource.DownLoad_Asia_Font_1 + 1})",
        _ => null,
    };

    /// <summary>Семейство из того же FontCmd, который читает Windows-растр.</summary>
    public static string WindowsFontFamily(EzpxShape shape) =>
        ((string?)shape.Element?.Attribute("FontCmd") ?? "Microsoft Sans Serif,24").Split(',', 2)[0];

    /// <summary>Кегль Windows-текста в пунктах: второе поле FontCmd («семейство,кегль,стиль»),
    /// а не атрибут FontHeight (у Windows-текста это нейтральный множитель 1000).</summary>
    public static float WindowsFontSizePoints(EzpxShape shape)
    {
        string[] parts = ((string?)shape.Element?.Attribute("FontCmd") ?? "Microsoft Sans Serif,24")
            .TrimEnd('\r', '\n').Split(',');
        return parts.Length > 1 && float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var s)
            && float.IsFinite(s) && s > 0 ? s : 24f;
    }

    /// <summary>Флаги начертания Windows-текста из третьего поля FontCmd (B/I/U/S).</summary>
    public static (bool Bold, bool Italic, bool Underline) WindowsFontStyleFlags(EzpxShape shape)
    {
        string[] parts = ((string?)shape.Element?.Attribute("FontCmd") ?? "").TrimEnd('\r', '\n').Split(',');
        string style = parts.Length > 2 ? parts[2].Trim() : "";
        return (style.Contains('B'), style.Contains('I'), style.Contains('U'));
    }

    private static void SetWindowsFontCmd(XElement e, string? family = null, string? size = null,
        bool? bold = null, bool? italic = null, bool? ul = null, bool? strike = null)
    {
        string[] parts = ((string?)e.Attribute("FontCmd") ?? "Microsoft Sans Serif,24")
            .TrimEnd('\r', '\n').Split(',');
        string fam = (family ?? parts[0]).Trim();
        if (fam.Length == 0) fam = "Microsoft Sans Serif";
        string sz = size ?? (parts.Length > 1 ? parts[1].Trim() : "24");
        string curStyle = parts.Length > 2 ? parts[2].Trim() : "";
        string flags = ((bold ?? curStyle.Contains('B')) ? "B" : "")
            + ((italic ?? curStyle.Contains('I')) ? "I" : "")
            + ((ul ?? curStyle.Contains('U')) ? "U" : "")
            + ((strike ?? curStyle.Contains('S')) ? "S" : "");
        SetAttr(e, "FontCmd", $"{fam},{sz},{flags}");
    }

    public static bool IsInverse(EzpxShape shape) => shape is EzpxText text ? text.IsInverse
        : shape.TypeName is "WindowText" or "GdiWindowTextBox" && ReadBool(shape, "IsInverse", childFirst: true);

    public static bool ReadBool(EzpxShape shape, string name, bool childFirst = false) =>
        (childFirst ? (string?)shape.Element?.Element(name) ?? (string?)shape.Element?.Attribute(name)
            : (string?)shape.Element?.Attribute(name)) is "true" or "1";

    /// <summary>Пункты «верт. выр.» текстового поля (Item_Top/Item_VCenter/Item_Bottom).</summary>
    public static readonly (string Value, string Caption)[] BoundingValues =
    [
        ("Top", "Сверху"),
        ("Center", AlignCenterCaption),
        ("Bottom", "Снизу"),
    ];

    public static bool SupportsRotation(EzpxShape shape) =>
        (shape.TypeName is "Text" or "WindowText" || Raster.TwoDBarcode.IsTwoD(shape.TypeName))
        && shape.Direction is Orientation.Angle0 or Orientation.Angle90
            or Orientation.Angle180 or Orientation.Angle270;

    public static bool IsTextBox(EzpxShape shape) => IsTextBoxType(shape.TypeName);

    public static bool IsTextBoxType(string typeName) => typeName is "WindowTextBox" or "GdiWindowTextBox";

    /// <summary>Применить точечные правки нативных полей текста.</summary>
    public static void Apply(EzpxShape shape, IReadOnlyDictionary<string, string> patch)
    {
        var e = shape.Element!;
        foreach (var (key, raw) in patch)
        {
            switch (key)
            {
                case "Direction":
                    if (!SupportsRotation(shape))
                        throw new InvalidOperationException("Поворот этого объекта не переносится.");
                    var degrees = int.Parse(raw, CultureInfo.InvariantCulture);
                    var direction = degrees switch
                    {
                        0 => Orientation.Angle0,
                        90 => Orientation.Angle90,
                        180 => Orientation.Angle180,
                        270 => Orientation.Angle270,
                        _ => throw new InvalidOperationException("Недопустимый угол поворота текста."),
                    };
                    shape.Direction = direction;
                    SetAttr(e, "Direction", direction.ToString());
                    break;
                case "FormatType" or "P1" or "P2" or "P3" or "P4":
                    if (!IsWindowsText(shape.TypeName) || shape is not EzpxGraphic formatted)
                        throw new InvalidOperationException("Этот объект не поддерживает формат вывода Windows-текста.");
                    if (key == "FormatType")
                    {
                        if (!EzpxWindowsTextFormat.Types.Any(option => option.Value == raw))
                            throw new InvalidOperationException("Неизвестный формат вывода текста.");
                        formatted.FormatType = raw;
                    }
                    e.SetElementValue(key, raw);
                    break;
                case "WindowsDirection":
                    if (!IsWindowsText(shape.TypeName) || !WindowsDirections.Any(option => option.Value == raw)
                        || (shape.TypeName != "WindowText" && raw.EndsWith("_Vertical", StringComparison.Ordinal)))
                        throw new InvalidOperationException("Недопустимое направление текста Windows.");
                    shape.Direction = Enum.Parse<Orientation>(raw);
                    SetAttr(e, "Direction", raw);
                    break;
                case "Angle":
                    if (shape.TypeName != "WindowText" || !int.TryParse(raw, CultureInfo.InvariantCulture, out var angle)
                        || angle is < 0 or > 359)
                        throw new InvalidOperationException("Угол 0–359° доступен только у надписи Windows.");
                    e.SetElementValue("Angle", XmlConvert.ToString(angle));
                    break;
                case "Alignment":
                    if ((!IsTextBox(shape) && shape.TypeName != "WindowText") || !(raw is "Left" or "Center" or "Right"
                        || raw == "Distributed" && shape.TypeName == "GdiWindowTextBox"))
                        throw new InvalidOperationException("Недопустимое выравнивание текстового поля.");
                    shape.Alignment = Enum.Parse<TextAlignment>(raw);
                    SetAttr(e, "Alignment", raw);
                    break;
                case "bSpaceCropping":
                    if (shape.TypeName is not ("WindowText" or "GdiWindowTextBox"))
                        throw new InvalidOperationException("У этого типа нет обрезки пространства.");
                    SetAttr(e, key, XmlConvert.ToString(bool.Parse(raw)));
                    break;
                case "IsInverse" when shape.TypeName is "WindowText" or "GdiWindowTextBox":
                    var inverse = XmlConvert.ToString(bool.Parse(raw));
                    e.SetElementValue("IsInverse", inverse);
                    if (e.Attribute("IsInverse") is not null) SetAttr(e, "IsInverse", inverse);
                    break;
                case "FontFamily" when IsWindowsText(shape.TypeName):
                    if (string.IsNullOrWhiteSpace(raw) || raw.Trim().IndexOfAny([',', '\r', '\n']) >= 0)
                        throw new InvalidOperationException("Недопустимое имя шрифта Windows.");
                    SetWindowsFontCmd(e, family: raw);
                    break;
                case "FontSize" when IsWindowsText(shape.TypeName):
                    var fsize = float.Parse(raw, CultureInfo.InvariantCulture);
                    if (!float.IsFinite(fsize) || fsize is < 1f or > 500f)
                        throw new InvalidOperationException("Размер шрифта: допустимо значение от 1 до 500 пт.");
                    SetWindowsFontCmd(e, size: EzpxXml.Num(fsize));
                    break;
                case "Bold" when IsWindowsText(shape.TypeName):
                    SetWindowsFontCmd(e, bold: bool.Parse(raw));
                    break;
                case "Italic" when IsWindowsText(shape.TypeName):
                    SetWindowsFontCmd(e, italic: bool.Parse(raw));
                    break;
                case "Underline" when IsWindowsText(shape.TypeName):
                    SetWindowsFontCmd(e, ul: bool.Parse(raw));
                    break;
                case "Strikeout" when IsWindowsText(shape.TypeName):
                    SetWindowsFontCmd(e, strike: bool.Parse(raw));
                    break;
                case "FontWidth":
                    if (shape is not EzpxText text)
                        throw new InvalidOperationException("Ширина знака есть только у «Текста» принтера.");
                    var width = float.Parse(raw, CultureInfo.InvariantCulture);
                    if (!float.IsFinite(width) || width <= 0)
                        throw new InvalidOperationException("Ширина знака должна быть положительным числом.");
                    if (text.FontType != FontSource.TrueType_Font)
                    {
                        // Встроенный/загруженный шрифт: множитель целыми шагами, как рисует порт.
                        width = (float)Math.Round(width, MidpointRounding.AwayFromZero);
                        if (width < 1) throw new InvalidOperationException("Ширина знака — целое число от 1.");
                    }
                    text.FontWidth = width;
                    SetAttr(e, "FontWidth", EzpxXml.Num(width));
                    break;
                case "FontWidthRatio":
                    if (shape.TypeName != "WindowText")
                        throw new InvalidOperationException("Соотношение сторон есть только у текста Windows.");
                    var ratio = float.Parse(raw, CultureInfo.InvariantCulture);
                    if (!float.IsFinite(ratio) || ratio is < 0.1f or > 10f)
                        throw new InvalidOperationException("Соотношение сторон должно быть от 0,1 до 10.");
                    SetAttr(e, "FontHeight", "1000");
                    SetAttr(e, "FontWidth", EzpxXml.Num(ratio * 1000f));
                    break;
                case "Bounding":
                    if (shape.TypeName != "GdiWindowTextBox")
                        throw new InvalidOperationException("Вертикальное выравнивание есть только у GdiWindowTextBox.");
                    var bounding = raw switch
                    {
                        "None" or "Top" => "Top",
                        "Center" => "Center",
                        "Bottom" => "Bottom",
                        _ => throw new InvalidOperationException("Недопустимое вертикальное выравнивание."),
                    };
                    e.SetAttributeValue("BoundingAlignment", bounding);
                    break;
                case "AutoFontResize":
                    if (shape.TypeName != "GdiWindowTextBox")
                        throw new InvalidOperationException("Авто-подбор кегля есть только у текстового поля Windows.");
                    e.SetAttributeValue("AutoFontResize", XmlConvert.ToString(bool.Parse(raw)));
                    break;
                case "IsCheckDigit":
                case "IsInverse":
                case "IsUTF8":
                case "UsePrinterClock":
                    if (shape is not EzpxText flagText)
                        throw new InvalidOperationException("Флаги есть только у «Текста» принтера.");
                    var flag = bool.Parse(raw);
                    switch (key)
                    {
                        case "IsCheckDigit": flagText.IsCheckDigit = flag; break;
                        case "IsInverse": flagText.IsInverse = flag; break;
                        case "IsUTF8": flagText.IsUTF8 = flag; break;
                        default: flagText.UsePrinterClock = flag; break;
                    }
                    SetAttr(e, key, XmlConvert.ToString(flag));
                    break;
                case "RemoveEmpty":
                    if (shape is not EzpxGraphic graphic)
                        throw new InvalidOperationException("Удаление пустых есть только у графических объектов.");
                    graphic.RemovePreZeroAndEmpty = bool.Parse(raw);
                    e.SetElementValue("bRemovePreZeroAndEmpty", XmlConvert.ToString(graphic.RemovePreZeroAndEmpty));
                    break;
                default:
                    throw new InvalidOperationException($"Неизвестное свойство текста: {key}.");
            }
        }
    }

    private static void SetAttr(XElement e, string name, string value) => e.SetAttributeValue(name, value);
}
