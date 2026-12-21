using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>
/// П17.10, этап «текст»: точечные правки текстовых блоков в правой панели. Подписи — из
/// русских ресурсов GoLabel II (LibView.ObjectControl.UC_Txt_*, QLabelNet.NewToolForms.TextForms).
/// Поля, которые печать не переносит, панель не показывает: произвольный угол и
/// «Обрезка пространства» текста Windows, иврит, поворот текстовых полей.
/// </summary>
public static class EzpxTextProperties
{
    public const string RotateCaption = "Повернуть";
    public const string ExpandHorizCaption = "Horiz. Расширять";
    public const string ExpandVertCaption = "Verti. Расширять";
    public const string NarCaption = "Шрифт с нормальным соотношением сторон";
    public const string CarCaption = "Шрифт с настраиваемым соотношением сторон";
    public const string AlignCaption = "Выравнивание";
    public const string AlignLeftCaption = "Левый";
    public const string AlignCenterCaption = "Центр";
    public const string AlignRightCaption = "Правильно";
    public const string PointSizeCaption = "Размер точки";
    public const string AspectRatioCaption = "Соотношение сторон";
    public const string VerticalAlignCaption = "Verti. Выравнивание";
    public const string AutoFitCaption = "Автоматически настраивать размер шрифта в соответствии с окном";

    /// <summary>Пункты «Повернуть» — как в нативном списке (UC_Base, comboItem5–8).</summary>
    public static readonly (int Degrees, string Caption)[] Rotations =
    [
        (0, "По вертикали 0 °"),
        (90, "Вертикальный 90 °"),
        (180, "Вертикальный 180 °"),
        (270, "Вертикальный 270 °"),
    ];

    /// <summary>Пункты «Verti. Выравнивание» текстового поля (Item_Top/Item_VCenter/Item_Bottom).</summary>
    public static readonly (string Value, string Caption)[] BoundingValues =
    [
        ("Top", "Вверх"),
        ("Center", "Центр"),
        ("Bottom", "Нижний"),
    ];

    public static bool SupportsRotation(EzpxShape shape) =>
        shape.TypeName is "Text" or "WindowText"
        && shape.Direction is Orientation.Angle0 or Orientation.Angle90
            or Orientation.Angle180 or Orientation.Angle270;

    public static bool IsTextBox(EzpxShape shape) => IsTextBoxType(shape.TypeName);

    public static bool IsTextBoxType(string typeName) => typeName is "WindowTextBox" or "GdiWindowTextBox";

    /// <summary>Применить точечные правки текста. Ключи: Direction (0/90/180/270),
    /// FontWidth (Текст принтера), FontWidthRatio (Текст Windows), Bounding, AutoFontResize.</summary>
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
                    if (!float.IsFinite(ratio) || ratio <= 0)
                        throw new InvalidOperationException("Соотношение сторон должно быть положительным числом.");
                    var height = float.Parse((string?)e.Attribute("FontHeight") ?? "1000", CultureInfo.InvariantCulture);
                    var fontWidth = ratio * height;
                    shape.Element!.SetAttributeValue("FontWidth", EzpxXml.Num(fontWidth));
                    break;
                case "Bounding":
                    if (!IsTextBox(shape))
                        throw new InvalidOperationException("Вертикальное выравнивание есть только у текстовых полей.");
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
