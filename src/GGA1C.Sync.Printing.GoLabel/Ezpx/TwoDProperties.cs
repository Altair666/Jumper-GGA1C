// Настройки 2D-штрихкодов (диалог двойного клика и правая панель «Свойства»).
// Состав полей сопоставлен с диалогами GoLabel (QLabelNet.NewToolForms.Barcode.*) и боковыми
// панелями UC_Barcode_*. В описание включены только настройки, которые реально влияют на нашу
// печать EZPL либо на модуль кодирования NeoEncoderCore (превью канвы и растр Q): косметика
// текста подписи, которую наш растровый путь не рисует, сюда не вынесена.
// Поле пишется туда же, где лежит в сериализованном QL XML (атрибут или дочерний элемент) —
// читает его TwoDBarcode.Val / QLabelSDK XmlSerializer.
using System.Globalization;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Raster;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public enum TwoDFieldKind
{
    Int,
    Bool,
    Select,
    Text,
}

public sealed record TwoDFieldOption(string Value, string Caption);

public sealed record TwoDFieldSpec
{
    public required string Key { get; init; }
    public required string Label { get; init; }
    public TwoDFieldKind Kind { get; init; } = TwoDFieldKind.Int;
    public string Group { get; init; } = "Символика";
    /// <summary>Входит ли в краткий набор правой панели (в диалоге видны все поля).</summary>
    public bool InPanel { get; init; }
    public double Min { get; init; }
    public double Max { get; init; } = 1000;
    /// <summary>Значение хранится в точках принтера; UI пересчитывает показ в мм/единицы.</summary>
    public bool InDots { get; init; }
    /// <summary>Если узла нет в XML, создавать дочерний элемент, а не атрибут.</summary>
    public bool AsElement { get; init; }
    /// <summary>Виртуальный ключ (не пишется в XML напрямую, раскрывается в реальные узлы).</summary>
    public bool Virtual { get; init; }
    public string DefaultValue { get; init; } = "";
    public string? Hint { get; init; }
    public IReadOnlyList<TwoDFieldOption> Options { get; init; } = [];
    public Func<IReadOnlyDictionary<string, string>, IReadOnlyList<TwoDFieldOption>>? OptionsFor { get; init; }
    public Func<IReadOnlyDictionary<string, string>, bool>? VisibleWhen { get; init; }
    public Func<IReadOnlyDictionary<string, string>, bool>? EnabledWhen { get; init; }

    public IReadOnlyList<TwoDFieldOption> EffectiveOptions(IReadOnlyDictionary<string, string> values) =>
        OptionsFor?.Invoke(values) ?? Options;

    public bool IsVisible(IReadOnlyDictionary<string, string> values) => VisibleWhen?.Invoke(values) ?? true;

    public bool IsEnabled(IReadOnlyDictionary<string, string> values) => EnabledWhen?.Invoke(values) ?? true;
}

/// <summary>Строка на странице «Настройки символов» диалога 2D по образцу GrpSymblolgySettings GoLabel2.
/// Kind: "row" (подпись слева, поле справа), "check" (один флажок), "switches" (переключатели в ряд), "logo" (группа Logo QR).</summary>
public sealed record TwoDLayoutRow(string Kind, IReadOnlyList<string> Keys, string? Label = null);

public sealed record TwoDSymbologyPage(string GroupCaption, bool SampleAndSymbologyAbove, IReadOnlyList<TwoDLayoutRow> Rows);

public sealed record TwoDDialogTab(string Id, string Title);

public static class TwoDProperties
{
    private const string GSym = "Символика";
    private const string GSize = "Размер и масштаб";
    private const string GEcc = "Коррекция ошибок";
    private const string GCode = "Кодирование данных";
    private const string GCaption = "Подпись";
    private const string GBase = "Основные настройки";
    private const string RemovePaddingKey = "bRemovePreZeroAndEmpty";

    private static readonly CultureInfo Ci = CultureInfo.InvariantCulture;

    private static readonly IReadOnlyList<TwoDFieldOption> CaptionOptions =
    [
        new("None", "Нет"),
        new("BottomAndLeft", "Снизу слева"),
        new("TopAndLeft", "Сверху слева"),
        new("BottomAndCenter", "Снизу по центру"),
        new("TopAndCenter", "Сверху по центру"),
        new("BottomAndRight", "Снизу справа"),
        new("TopAndRight", "Сверху справа"),
    ];

    private static readonly IReadOnlyList<TwoDFieldOption> CaptionJustifyOptions =
    [
        new("None", "Нет"),
        new("BottomAndJustify", "Снизу по ширине кода"),
        new("TopAndJustify", "Сверху по ширине кода"),
    ];

    private static readonly IReadOnlyList<TwoDFieldOption> CodePageOptions =
    [
        new("65001", "UTF-8 (65001)"),
        new("0", "Системная ANSI"),
        new("1250", "Windows-1250 (восточноевроп.)"),
        new("1251", "Windows-1251 (кириллица)"),
        new("1252", "Windows-1252 (латиница)"),
        new("1253", "Windows-1253 (греческая)"),
        new("1254", "Windows-1254 (турецкая)"),
        new("1255", "Windows-1255 (иврит)"),
        new("936", "GB2312 (китайская)"),
    ];

    private static readonly string[] DataBarNames =
    [
        "GS1Omnidir", "GS1Truncated", "GS1Stacked", "GS1StackedOmnidir",
        "GS1Limited", "GS1Expanded", "GS1ExpandedStacked",
    ];

    private static readonly string[] DataBarCaptions =
    [
        "GS1 DataBar Omnidirectional", "GS1 DataBar Truncated", "GS1 DataBar Stacked",
        "GS1 DataBar Stacked Omnidirectional", "GS1 DataBar Limited", "GS1 DataBar Expanded",
        "GS1 DataBar Expanded Stacked",
    ];

    private static readonly string[] CompositeNames =
    [
        "GS1Omnidirectional", "GS1Truncated", "GS1Stacked", "GS1StackedOmnidirectional",
        "GS1Limited", "GS1Expanded", "GS1ExpandedStacked", "GS1UpcA", "GS1UpcE", "GS1Ean13",
        "GS1Ean8", "GS1128CCA", "GS1128CCC",
    ];

    private static readonly IReadOnlyList<TwoDFieldOption> CompositeSymbologyOptions = new[]
    {
        "GS1 DataBar Omnidirectional CC", "GS1 DataBar Truncated CC", "GS1 DataBar Stacked CC",
        "GS1 DataBar Stacked Omnidirectional CC", "GS1 DataBar Limited CC", "GS1 DataBar Expanded CC",
        "GS1 DataBar Expanded Stacked CC", "UPC-A + CC", "UPC-E + CC", "EAN-13 + CC",
        "EAN-8 + CC", "GS1-128 (CCA) + CC", "GS1-128 (CCC) + CC",
    }.Select((c, i) => new TwoDFieldOption(CompositeNames[i], c)).ToArray();

    private static readonly Dictionary<string, IReadOnlyList<TwoDFieldSpec>> ByType = BuildAll();

    public static IReadOnlyList<TwoDFieldSpec> FieldsFor(string typeName) =>
        ByType.GetValueOrDefault(typeName) ?? [];

    private static TwoDFieldSpec RemovePaddingField() =>
        Bool(RemovePaddingKey, "без проб/0", GBase, false, false) with { AsElement = true };

    private static TwoDFieldSpec CenterOnPrintField() =>
        Bool("CenterOnPrint", "Центр при печати", GBase, false, false);

    private static TwoDFieldSpec ToAsciiField() =>
        Bool("bReplaceSpecialCharFromDB", "Преобразование <XX> в базе данных в символы ASCII", GBase, false, false) with { AsElement = true };

    /// <summary>Порядок вкладок как в GoLabel2 после BaseForm_Shown (MoveBasicSettingsToLast):
    /// сначала «Символика»/«Символика штрих-кода» (выбрана при открытии), у QR и DataMatrix далее
    /// «Digital Link» (Tab_DigitalLink), для DataBar/Composite — «Текст», последней — «Основные настройки».</summary>
    public static IReadOnlyList<TwoDDialogTab> DialogTabs(string typeName)
    {
        string symTitle = typeName is "DataMatrix" or "Pdf417" or "MaxiCode" or "GS1DataBar"
            ? "Символика штрих-кода" : "Символика";
        var tabs = new List<TwoDDialogTab> { new("sym", symTitle) };
        if (typeName is "QRCode" or "DataMatrix") tabs.Add(new("dl", "Digital Link"));
        if (typeName is "GS1DataBar" or "GS1Composite") tabs.Add(new("cap", "Текст"));
        tabs.Add(new("base", "Основные настройки"));
        return tabs;
    }

    /// <summary>Состав и порядок строк GrpSymblolgySettings («Настройки символов») по Y-координатам
    /// из диалогов GoLabel2 (QRCode.cs, DataMatrix.cs и т.д.); дополнительные рабочие поля нашего движка
    /// стоят после штатных пунктов GoLabel.</summary>
    public static TwoDSymbologyPage SymbologyPage(string typeName) => typeName switch
    {
        "QRCode" => new("Настройки символов", false,
        [
            R("Multiple", "Кратность (1~40):"),
            R("QrcodeVersion", "Версия"),
            R("ErrorCorrectionLevel", "Исправление ошибки"),
            R("Mask", "Фактор маски"),
            R("Type", "Тип"),
            R("Mode", "Режим"),
            R("CaptionAlignment", "Выравнивание"),
            R("TextEncoding", "Кодировка текста"),
            new TwoDLayoutRow("switches", ["bGS1", "DigitalLink"]),
            new TwoDLayoutRow("logo", []),
        ]),
        "DataMatrix" => new("Настройки символов", false,
        [
            R("Multiple", "Кратность (1~40):"),
            R("DataMatrixFormat", "Размер"),
            R("CaptionAlignment", "Выравнивание"),
            R("CodePage", "Кодировка текста"),
            new TwoDLayoutRow("switches", ["bGS1"]),
            new TwoDLayoutRow("switches", ["DigitalLink"]),
            new TwoDLayoutRow("check", ["IsRect"], "Прямоугольный формат DataMatrix"),
            C("GraphicMode"),
        ]),
        "Aztec" => new("Настройки символов", false,
        [
            R("Multiple", "Множитель"),
            R("AztecEccMode", "Режим коррекции ошибок"),
            R("AztecEccValue", "Значение ECC"),
            new TwoDLayoutRow("check", ["bECIC"], "Данные содержат ECIC"),
            new TwoDLayoutRow("check", ["bMenu"], "Установить как символ меню"),
            R("CodePage", "Кодировка текста"),
        ]),
        "Pdf417" => new("Настройки символов", false,
        [
            R("Symbology", "Символика"),
            R("Width", "Ширина бара"),
            R("Height", "Высота бара"),
            R("ErrorCorrectionLevel", "Исправление ошибки"),
            R("Rows", "Ряд"),
            R("Columns", "Столбец"),
            R("MacroOffsetX", "Горизонтальное смещение"),
            R("MacroOffsetY", "Вертикальное смещение"),
        ]),
        "MicroPdf417" => new("Настройки символов", false,
        [
            R("Width", "Ширина"),
            R("Height", "Высота"),
            R("Mode", "Режим"),
        ]),
        "CodaBlockF" => new("Настройки символов", false,
        [
            R("Narrow", "Узкая ширина штанги"),
            R("Height", "Высота бара"),
            R("ColsPerRow", "Количество символов в строке"),
            R("Rows", "Число строк"),
        ]),
        "DotCode" => new("Настройки символов", false,
        [
            R("Multiple", "Кратность (1~40):"),
            R("ModuleShape", "Форма модуля"),
            C("bBuiltinFont"),
        ]),
        "HanXin" => new("Настройки символов", false,
        [
            R("Multiple", "Кратность (1~40):"),
            R("Version", "Версия"),
            R("ErrorCorrectionLevel", "Исправление ошибки"),
            R("Encoding", "Режим кодирования"),
        ]),
        "MaxiCode" => new("Настройки символов", false,
        [
            R("SymbolIndex", "Номер символа"),
            R("SymbolCount", "Количество символов"),
            R("Mode", "Режим"),
            R("PostalCode", "Почтовый индекс"),
            R("CountryCode", "Код страны (3 цифры)"),
            R("Class", "Класс сервиса (3 цифры)"),
        ]),
        "GS1DataBar" => new("Настройки символов", true,
        [
            R("Narrow", "Узкая ширина штанги"),
            R("SegmentsPerRow", "Сег. На строку"),
            R("Height", "Высота полос"),
            C("GraphicMode"),
        ]),
        "GS1Composite" => new("Настройки символов", true,
        [
            R("Narrow", "Узкая ширина штанги"),
            R("SegmentsPerRow", "Сег. На строку"),
            R("Height", "Высота полос"),
        ]),
        _ => new("Настройки символов", false, []),
    };

    private static TwoDLayoutRow R(string key, string label) => new("row", [key], label);
    private static TwoDLayoutRow C(string key) => new("check", [key]);

    public static bool HasPanelFields(string typeName) => FieldsFor(typeName).Any(f => f.InPanel);

    public static bool HasPrinterVariables(string data) => EzpxBarcodeData.HasPrinterVariable(data);

    public static Dictionary<string, string> Read(EzpxShape shape) =>
        TwoDBarcode.IsTwoD(shape.TypeName) ? ReadXml(shape.TypeName, shape.Element) : new Dictionary<string, string>();

    public static Dictionary<string, string> ReadXml(string typeName, XElement? e)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var f in FieldsFor(typeName))
        {
            string value;
            if (f.Key == "TextEncoding")
            {
                value = TwoDBarcode.BoolVal(e, "IsUTF8", true)
                    ? "65001" : TwoDBarcode.IntVal(e, "CodePage", 0).ToString(Ci);
            }
            else if (f.Key == "AztecEccMode")
            {
                var ecc = TwoDBarcode.IntVal(e, "ErrorCorrectionLevel", 0);
                value = ecc == 0 ? "Default"
                    : ecc is >= 1 and <= 100 ? "Percent"
                    : ecc is >= 101 and <= 104 ? "Compact"
                    : ecc is >= 201 and <= 232 ? "Full" : "Default";
            }
            else if (f.Key == "AztecEccValue")
            {
                var ecc = TwoDBarcode.IntVal(e, "ErrorCorrectionLevel", 0);
                value = (ecc is >= 1 and <= 100 ? ecc
                    : ecc is >= 101 and <= 104 ? ecc - 100
                    : ecc is >= 201 and <= 232 ? ecc - 200 : 1).ToString(Ci);
            }
            else if (typeName == "QRCode" && f.Key == "ErrorCorrectionLevel")
            {
                value = TwoDBarcode.QrEccChar(e).ToString();
            }
            else if (typeName == "QRCode" && f.Key == "Mode")
            {
                value = TwoDBarcode.QrModeInt(e) switch
                {
                    1 => "Numeric", 2 => "AlphaNumeric", 3 => "Byte", 4 => "Kanji", _ => "Auto",
                };
            }
            else if (f.Key == "CenterOnPrint")
            {
                value = (string?)e.Attribute("PageAlignment") == "Center" ? "true" : "false";
            }
            else if (f.Kind == TwoDFieldKind.Bool)
            {
                var def = f.DefaultValue == "true";
                value = TwoDBarcode.BoolVal(e, f.Key, def) ? "true" : "false";
            }
            else if (typeName == "HanXin" && f.Key == "Version")
            {
                var v = TwoDBarcode.Val(e, "Version", "Auto");
                value = v == "0" ? "Auto" : v;
            }
            else
            {
                value = TwoDBarcode.Val(e, f.Key, f.DefaultValue);
            }
            result[f.Key] = value;
        }
        return result;
    }

    /// <summary>Новый словарь значений с одним изменённым полем и синхронизацией связанных полей.</summary>
    public static Dictionary<string, string> WithValue(string typeName, IReadOnlyDictionary<string, string> current,
        string key, string value)
    {
        var next = new Dictionary<string, string>(current, StringComparer.Ordinal);
        next[key] = value;
        ApplyInvariants(typeName, next, new HashSet<string>(StringComparer.Ordinal) { key });
        return next;
    }

    /// <summary>Применить точечный патч к XML объекта. Неизвестные ключи игнорируются,
    /// неверные значения дают InvalidOperationException с русским пояснением.</summary>
    public static void Apply(EzpxShape shape, IReadOnlyDictionary<string, string> patch)
    {
        if (shape is not EzpxRasterShape raster || !TwoDBarcode.IsTwoD(raster.TypeName))
            throw new InvalidOperationException("Параметры 2D относятся только к 2D-штрихкодам.");

        var fields = FieldsFor(raster.TypeName);
        var byKey = fields.ToDictionary(f => f.Key, StringComparer.Ordinal);
        var e = raster.Element!;
        var current = Read(raster);
        var merged = new Dictionary<string, string>(current, StringComparer.Ordinal);
        var touched = new HashSet<string>(StringComparer.Ordinal);

        foreach (var kv in patch)
        {
            if (kv.Key == "LogoBase64" && raster.TypeName == "QRCode")
            {
                ApplyLogo(e, kv.Value);
                continue;
            }
            if (!byKey.TryGetValue(kv.Key, out var spec)) continue;
            var val = ValidateAndCanonicalize(spec, kv.Value, merged, raster.TypeName);
            merged[kv.Key] = val;
            touched.Add(kv.Key);
        }

        ApplyInvariants(raster.TypeName, merged, touched);

        foreach (var f in fields)
        {
            if (!touched.Contains(f.Key) && merged[f.Key] == current[f.Key]) continue;
            if (f.Key == "TextEncoding")
            {
                SetNode(e, "IsUTF8", merged["TextEncoding"] == "65001" ? "true" : "false", asElement: false);
                if (merged["TextEncoding"] != "65001")
                    SetNode(e, "CodePage", merged["TextEncoding"], asElement: false);
                continue;
            }
            if (f.Key is "AztecEccMode" or "AztecEccValue")
            {
                if (touched.Contains("AztecEccMode") || touched.Contains("AztecEccValue"))
                {
                    SetNode(e, "ErrorCorrectionLevel", AztecEccXmlValue(merged).ToString(Ci), asElement: false);
                    // Отражаем нормализованную пару в текущих значениях для последующих итераций.
                    var nextRead = ReadXml(raster.TypeName, e);
                    current["AztecEccMode"] = nextRead["AztecEccMode"];
                    current["AztecEccValue"] = nextRead["AztecEccValue"];
                }
                continue;
            }

            if (f.Key == "CenterOnPrint")
            {
                bool center = merged[f.Key] == "true";
                SetNode(e, "PageAlignment", center ? "Center" : "None", asElement: false);
                shape.PageAlignment = center ? PageAlignment.Center : PageAlignment.None;
                continue;
            }
            var xmlValue = f.Kind == TwoDFieldKind.Bool ? merged[f.Key]
                : raster.TypeName == "QRCode" && f.Key == "ErrorCorrectionLevel"
                    ? ((int)merged[f.Key][0]).ToString(Ci)
                    : merged[f.Key];
            SetNode(e, f.Key, xmlValue, f.AsElement);
            if (f.Key == "GraphicMode")
                raster.GraphicMode = xmlValue == "true";
            if (f.Key == RemovePaddingKey)
                raster.RemovePreZeroAndEmpty = xmlValue == "true";
            if (f.Key == "bReplaceSpecialCharFromDB")
                raster.ReplaceSpecialCharFromDB = xmlValue == "true";
        }
    }

    /// <summary>Пересчитать BoundRect W/H под текущие данные и настройки (с учётом поворота),
    /// не трогая координаты X/Y и смещение объекта. Если код сейчас не кодируется (например,
    /// переменная ^F00 или ошибочные данные), рамка сохраняет прежний размер.</summary>
    public static void RefreshBounds(EzpxRasterShape raster, float dpi)
    {
        var natural = TwoDBarcode.NaturalDotSize(raster.TypeName, raster.Data, raster.Element, dpi);
        int w, h;
        if (natural is { } size) (w, h) = size;
        else if (raster.TypeName == "CodaBlockF") (w, h) = TwoDBarcode.CodaBlockFrameDots(raster.Element);
        else return;
        if (raster.Direction is Orientation.Angle90 or Orientation.Angle90_Vertical
            or Orientation.Angle270 or Orientation.Angle270_Vertical)
            (w, h) = (h, w);

        w = Math.Max(1, w);
        h = Math.Max(1, h);
        var rect = raster.BoundRect;
        rect.Width = w;
        rect.Height = h;
        raster.BoundRect = rect;

        var e = raster.Element!;
        ShapePositionXml.SetBoundRectSize(e, w, h);
    }

    public static string SampleData(string typeName, IReadOnlyDictionary<string, string>? values = null)
    {
        var sym = values != null ? values.GetValueOrDefault("Symbology", "") : "";
        return typeName switch
        {
            "Pdf417" or "MicroPdf417" => "123456789012",
            "CodaBlockF" => "0061414199999",
            "HanXin" => "12345678",
            "GS1DataBar" when sym is "GS1Expanded" or "GS1ExpandedStacked" => "(01)00640000692891(10)ABC123",
            "GS1DataBar" when sym == "GS1Limited" => "1064000069289",
            "GS1DataBar" => "0061414199999",
            "GS1Composite" when sym is "GS1Expanded" or "GS1ExpandedStacked" => "(01)00640000692891|12",
            "GS1Composite" when sym == "GS1Ean13" => "4006381333931|12",
            "GS1Composite" => "0061414199999|12",
            _ => "1234",
        };
    }

    // ── Связи между полями (как в диалогах GoLabel) ───────────────────────────

    private static void ApplyInvariants(string typeName, Dictionary<string, string> values, HashSet<string> touched)
    {
        if (typeName == "QRCode")
        {
            if (values.GetValueOrDefault("Type") == "3")
            {
                if (values.GetValueOrDefault("ErrorCorrectionLevel") == "H")
                    values["ErrorCorrectionLevel"] = "M";
                if (int.TryParse(values.GetValueOrDefault("QrcodeVersion", "0"), out var ver) && ver > 4)
                    values["QrcodeVersion"] = "4";
            }
            if (values.GetValueOrDefault("DigitalLink") == "true" && touched.Contains("DigitalLink"))
                values["bGS1"] = "false";
            if (values.GetValueOrDefault("bGS1") == "true" && touched.Contains("bGS1"))
                values["DigitalLink"] = "false";
        }
        else if (typeName == "DataMatrix")
        {
            if (values.GetValueOrDefault("IsRect") == "true" && touched.Contains("IsRect"))
                values["DataMatrixFormat"] = "0";
        }
        else if (typeName == "Aztec")
        {
            var mode = values.GetValueOrDefault("AztecEccMode", "Default");
            if (touched.Contains("AztecEccMode"))
            {
                var def = mode switch { "Percent" => 23, "Compact" => 1, "Full" => 1, _ => 1 };
                if (mode == "Default") values["AztecEccValue"] = "1";
                else if (!touched.Contains("AztecEccValue")) values["AztecEccValue"] = def.ToString(Ci);
            }
            if (int.TryParse(values.GetValueOrDefault("AztecEccValue", "1"), out var v))
            {
                var (lo, hi) = AztecValueRange(mode);
                values["AztecEccValue"] = Math.Clamp(v, lo, hi).ToString(Ci);
            }
        }
        else if (typeName == "MaxiCode")
        {
            if (int.TryParse(values.GetValueOrDefault("SymbolCount", "1"), out var cnt)
                && int.TryParse(values.GetValueOrDefault("SymbolIndex", "1"), out var idx) && idx > cnt)
                values["SymbolIndex"] = cnt.ToString(Ci);
        }
    }

    private static (int Lo, int Hi) AztecValueRange(string mode) => mode switch
    {
        "Compact" => (1, 4),
        "Full" => (1, 32),
        _ => (1, 99),
    };

    private static int AztecEccXmlValue(IReadOnlyDictionary<string, string> values)
    {
        var mode = values.GetValueOrDefault("AztecEccMode", "Default");
        var v = int.TryParse(values.GetValueOrDefault("AztecEccValue", "1"), out var n) ? n : 1;
        return mode switch
        {
            "Default" => 0,
            "Compact" => Math.Clamp(v, 1, 4) + 100,
            "Full" => Math.Clamp(v, 1, 32) + 200,
            _ => Math.Clamp(v, 1, 99),
        };
    }

    // ── Проверка значений ─────────────────────────────────────────────────────

    private static string ValidateAndCanonicalize(TwoDFieldSpec spec, string? raw, Dictionary<string, string> values,
        string typeName)
    {
        raw ??= "";
        switch (spec.Kind)
        {
            case TwoDFieldKind.Int:
            {
                if (!int.TryParse(raw.Trim(), NumberStyles.Integer, Ci, out var n))
                    throw new InvalidOperationException($"{spec.Label}: введите целое число.");
                double lo = spec.Min, hi = spec.Max;
                if (typeName == "QRCode" && spec.Key == "QrcodeVersion" && values.GetValueOrDefault("Type") == "3")
                    hi = 4;
                if (spec.Key == "AztecEccValue")
                    (lo, hi) = AztecValueRange(values.GetValueOrDefault("AztecEccMode", "Default"));
                if (n < lo || n > hi)
                    throw new InvalidOperationException($"{spec.Label}: допустимо от {(int)lo} до {(int)hi}.");
                return n.ToString(Ci);
            }
            case TwoDFieldKind.Bool:
            {
                if (bool.TryParse(raw, out var b) || raw is "1" or "0")
                    return (b || raw == "1") ? "true" : "false";
                throw new InvalidOperationException($"{spec.Label}: ожидается вкл./выкл.");
            }
            case TwoDFieldKind.Select:
            {
                var val = raw;
                if (typeName == "QRCode" && spec.Key == "Mode" && int.TryParse(val, out var mn) && mn is >= 1 and <= 5)
                {
                    val = mn switch
                    {
                        1 => "Numeric", 2 => "AlphaNumeric", 3 => "Byte", 4 => "Kanji", _ => "Auto",
                    };
                }
                if (spec.Key == "CodePage" && spec.Options.All(o => o.Value != val)
                    && int.TryParse(val, out var cp) && cp is >= 0 and <= 65535)
                {
                    // Старый шаблон может хранить редкую кодовую страницу — разрешаем целое 0..65535.
                    return cp.ToString(Ci);
                }
                // Проверяем и базовый список: динамический OptionsFor может сужаться по связанному полю
                // из того же патча (например Type=3 и ECC=H), а инвариант ниже сам приведёт значение к допустимому.
                if (spec.EffectiveOptions(values).Any(o => o.Value == val) || spec.Options.Any(o => o.Value == val))
                    return val;
                throw new InvalidOperationException($"{spec.Label}: недопустимое значение «{raw}».");
            }
            case TwoDFieldKind.Text:
            {
                var text = raw.Trim();
                if (text.Length == 0 || text.Length > 12 || !text.All(char.IsLetterOrDigit))
                    throw new InvalidOperationException($"{spec.Label}: укажите буквенно-цифровое значение до 12 знаков.");
                if (spec.Key is "CountryCode" or "Class" && (text.Length > 3 || !text.All(char.IsDigit)))
                    throw new InvalidOperationException($"{spec.Label}: требуется от 1 до 3 цифр.");
                return text;
            }
            default:
                throw new InvalidOperationException("Неизвестный тип поля 2D.");
        }
    }

    private static void ApplyLogo(XElement e, string? base64)
    {
        if (string.IsNullOrWhiteSpace(base64))
        {
            e.SetAttributeValue("LogoBase64", null);
            return;
        }
        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(base64.Trim());
        }
        catch (FormatException)
        {
            throw new InvalidOperationException("Логотип: файл не является корректным изображением.");
        }
        if (bytes.Length == 0 || bytes.Length > 2 * 1024 * 1024)
            throw new InvalidOperationException("Логотип: размер файла должен быть до 2 МБ.");
        string canonical = Convert.ToBase64String(bytes);
        if (e.Attribute("LogoBase64")?.Value != canonical)
            e.SetAttributeValue("LogoBase64", canonical);
    }

    private static void SetNode(XElement e, string key, string value, bool asElement)
    {
        if (e.Attribute(key) != null)
        {
            if (e.Attribute(key)!.Value != value) e.SetAttributeValue(key, value);
        }
        else if (e.Element(key) is { } child)
        {
            if (child.Value != value) child.Value = value;
        }
        else if (asElement)
        {
            e.SetElementValue(key, value);
        }
        else
        {
            e.SetAttributeValue(key, value);
        }
    }

    // ── Описания полей по типам ───────────────────────────────────────────────

    private static Dictionary<string, IReadOnlyList<TwoDFieldSpec>> BuildAll()
    {
        var map = new Dictionary<string, IReadOnlyList<TwoDFieldSpec>>(StringComparer.Ordinal)
    {
        ["QRCode"] =
        [
            Select("Type", "Тип", GSym, true, "1",
                ("1", "QR Code"), ("2", "QR Code Enhanced"), ("3", "Micro QR Code")),
            Select("Mode", "Режим", GCode, true, "Auto",
                ("Auto", "Смешанный"), ("Numeric", "Цифровой"), ("AlphaNumeric", "Алфавитно-цифровой"),
                ("Byte", "Байтовый (8 бит)"), ("Kanji", "Кандзи")),
            new TwoDFieldSpec
            {
                Key = "ErrorCorrectionLevel", Label = "Исправление ошибки", Group = GEcc, InPanel = true,
                Kind = TwoDFieldKind.Select, DefaultValue = "M",
                Options =
                [
                    new("L", "Low - 7%"), new("M", "Medium - 15%"), new("Q", "Medium High - 25%"), new("H", "High - 30%"),
                ],
                OptionsFor = v => v.GetValueOrDefault("Type") == "3"
                    ? new TwoDFieldOption[]
                    {
                        new("L", "Low - 7%"), new("M", "Medium - 15%"), new("Q", "Medium High - 25%"),
                    }
                    : new TwoDFieldOption[] { new("L", "Low - 7%"), new("M", "Medium - 15%"), new("Q", "Medium High - 25%"), new("H", "High - 30%") },
            },
            Select("QrcodeVersion", "Версия", GSym, true, "0",
                Enumerable.Range(0, 41).Select(i => (i.ToString(Ci), i == 0 ? "Авто" : i.ToString(Ci))).ToArray())
                with
                {
                    OptionsFor = v => Enumerable.Range(0, v.GetValueOrDefault("Type") == "3" ? 5 : 41)
                        .Select(i => new TwoDFieldOption(i.ToString(Ci), i == 0 ? "Авто" : i.ToString(Ci))).ToArray(),
                },
            Int("Multiple", "Модуль (1–40)", GSize, true, 1, 40, "5"),
            Select("Mask", "Фактор маски", GSym, true, "8",
                Enumerable.Range(0, 9).Select(i => (i.ToString(Ci), i == 8 ? "Авто" : i.ToString(Ci))).ToArray())
                with
                {
                    EnabledWhen = v => v.GetValueOrDefault("Type") != "3",
                },
            Select("TextEncoding", "Кодировка текста", GCode, true, "65001")
                with { Options = CodePageOptions },
            Bool("bGS1", "GS1 QR Code", GCode, true, false) with
            {
                EnabledWhen = v => v.GetValueOrDefault("DigitalLink") != "true",
            },
            Bool("DigitalLink", "GS1 Digital Link", GCode, false, false) with
            {
                EnabledWhen = v => v.GetValueOrDefault("bGS1") != "true",
            },
            Select("CaptionAlignment", "Выравнивание подписи", GCaption, true, "None", null)
                with
                {
                    Options = CaptionOptions,
                    Hint = "Для QR при выборе подписи печать переходит на растр Q; текст подписи в растровом режиме не выводится.",
                },
        ],

        ["DataMatrix"] =
        [
            Int("Multiple", "Модуль (1–40)", GSize, true, 1, 40, "4"),
            Select("DataMatrixFormat", "Размер матрицы", GSym, true, "0", null)
                with
                {
                    Options = DmFormatOptions(),
                    EnabledWhen = v => v.GetValueOrDefault("bGS1") != "true" && v.GetValueOrDefault("IsRect") != "true",
                },
            Bool("IsRect", "Прямоугольная матрица (Rect)", GSym, true, false),
            Bool("bGS1", "GS1 DataMatrix", GCode, true, false) with
            {
                EnabledWhen = v => v.GetValueOrDefault("DigitalLink") != "true",
            },
            Select("CodePage", "Кодировка текста", GCode, true, "65001", null) with { Options = CodePageOptions },
            Bool("DigitalLink", "GS1 Digital Link", GCode, false, false) with
            {
                EnabledWhen = v => v.GetValueOrDefault("bGS1") != "true",
            },
            Select("CaptionAlignment", "Выравнивание подписи", GCaption, true, "None", null)
                with
                {
                    Options = CaptionOptions,
                    Hint = "Для Data Matrix при выборе подписи печать переходит на растр Q; текст подписи не выводится.",
                },
            Bool("GraphicMode", "Печать картинкой (GraphicMode)", GCaption, true, false) with
            {
                Hint = "Переводит печать Data Matrix с нативной команды XRB на растровый блок Q.",
            },
        ],

        ["Aztec"] =
        [
            Int("Multiple", "Модуль (1–10)", GSize, true, 1, 10, "4"),
            Select("AztecEccMode", "Режим коррекции ECC", GEcc, true, "Default")
                with
                {
                    Virtual = true,
                    Options =
                    [
                        new("Default", "По умолчанию (примерно 23%)"),
                        new("Percent", "Процент коррекции (1–99%)"),
                        new("Compact", "Compact (слои 1–4)"),
                        new("Full", "Full Range (слои 1–32)"),
                    ],
                },
            Int("AztecEccValue", "Значение ECC", GEcc, true, 1, 99, "1") with
            {
                Virtual = true,
                VisibleWhen = v => v.GetValueOrDefault("AztecEccMode", "Default") != "Default",
            },
            Bool("bECIC", "В данных есть коды ECIC", GCode, true, false),
            Bool("bMenu", "Меню-символ (Menu symbol)", GSym, true, false),
            Select("CodePage", "Кодировка текста", GCode, true, "65001", null) with { Options = CodePageOptions },
        ],

        ["Pdf417"] =
        [
            Select("Symbology", "Символика", GSym, true, "Pdf417",
                ("Pdf417", "PDF417"), ("MacroPdf417", "Macro PDF417")) with { AsElement = true },
            Int("ErrorCorrectionLevel", "Коррекция ошибок (0–8)", GEcc, true, 0, 8, "1"),
            Int("Columns", "Столбцов (1–30)", GSym, true, 1, 30, "3"),
            Int("Rows", "Строк (3–90)", GSym, true, 3, 90, "3"),
            Int("Width", "Ширина узкой полосы", GSize, true, 1, 30, "2", inDots: true),
            Int("Height", "Высота строки полосы", GSize, true, 1, 100, "4", inDots: true),
            Int("MacroOffsetX", "Смещение Macro X", GSize, true, 0, 1000, "0", inDots: true) with
            {
                VisibleWhen = v => v.GetValueOrDefault("Symbology") == "MacroPdf417",
            },
            Int("MacroOffsetY", "Смещение Macro Y", GSize, true, 0, 1000, "0", inDots: true) with
            {
                VisibleWhen = v => v.GetValueOrDefault("Symbology") == "MacroPdf417",
            },
        ],

        ["MicroPdf417"] =
        [
            Int("Mode", "Режим (0–33)", GSym, true, 0, 33, "3") with
            {
                Hint = "Индекс конфигурации столбцов и строк Micro PDF417 (0–33), как в GoLabel.",
            },
            Int("Width", "Ширина узкой полосы", GSize, true, 1, 30, "2", inDots: true),
            Int("Height", "Высота строки полосы", GSize, true, 1, 100, "4", inDots: true),
        ],

        ["CodaBlockF"] =
        [
            Int("Narrow", "Узкий модуль (Narrow)", GSize, true, 1, 10, "2", inDots: true),
            Int("Height", "Высота строки", GSize, true, 1, 200, "24", inDots: true),
            Int("ColsPerRow", "Символов в строке (1–62)", GSym, true, 1, 62, "4"),
            Int("Rows", "Число строк (Rows)", GSym, true, 1, 40, "2"),
        ],

        ["DotCode"] =
        [
            Int("Multiple", "Модуль (1–40)", GSize, true, 1, 40, "4"),
            Select("ModuleShape", "Форма модуля", GSym, true, "Square",
                ("Square", "Квадратный"), ("Circle", "Круглый")),
            Bool("bBuiltinFont", "Печать встроенным шрифтом (B053)", GSym, true, false) with
            {
                Hint = "Включено — нативная команда принтера B053. Выключено — печать растром Q, как при системном шрифте в GoLabel.",
            },
        ],

        ["HanXin"] =
        [
            Int("Multiple", "Модуль (1–40)", GSize, true, 1, 40, "4"),
            Select("Version", "Версия (размер)", GSym, true, "Auto", null)
                with
                {
                    Options = new TwoDFieldOption[] { new("Auto", "Авто") }.Concat(
                        Enumerable.Range(1, 84).Select(i =>
                            new TwoDFieldOption($"V{i:D2}", $"V{i:D2} (версия {i})"))).ToArray(),
                },
            Select("ErrorCorrectionLevel", "Коррекция ошибок (ECC)", GEcc, true, "L1",
                ("L1", "L1 (базовая)"), ("L2", "L2"), ("L3", "L3"), ("L4", "L4 (максимальная)")),
            Select("Encoding", "Режим кодирования", GCode, true, "Auto",
                ("Auto", "Авто"), ("Numeric", "Цифровой"), ("Text", "Текстовый"), ("BinaryByte", "Байтовый"),
                ("ChineseReg1", "Chinese Region 1"), ("ChineseReg2", "Chinese Region 2"),
                ("GB18030Bytes2", "GB18030 (2 байта)"), ("GB18030Bytes4", "GB18030 (4 байта)")),
        ],

        ["MaxiCode"] =
        [
            Select("Mode", "Режим MaxiCode", GSym, true, "4",
                ("2", "2 — транспортный (сообщение EEC)"), ("3", "3 — транспортный (числовой)"),
                ("4", "4 — стандартный"), ("5", "5 — транспортный расширенный"), ("6", "6 — программирование считывателя")),
            Text("PostalCode", "Почтовый индекс (Post code)", GSym, true, "068107317"),
            Text("CountryCode", "Код страны (3 цифры)", GSym, true, "840"),
            Text("Class", "Класс сервиса (3 цифры)", GSym, true, "666"),
            Int("SymbolIndex", "Номер кода в наборе (1–8)", GSym, true, 1, 8, "1"),
            Int("SymbolCount", "Число кодов в наборе (1–8)", GSym, true, 1, 8, "1"),
        ],

        ["GS1DataBar"] =
        [
            Select("Symbology", "Символика DataBar", GSym, true, "GS1Omnidir", null)
                with { Options = DataBarNames.Zip(DataBarCaptions, (v, c) => new TwoDFieldOption(v, c)).ToArray() },
            Int("Narrow", "Узкий модуль (Narrow)", GSize, true, 1, 32, "2", inDots: true),
            Int("Height", "Высота полос (0 — авто)", GSize, true, 0, 300, "24", inDots: true) with
            {
                Hint = "Высота полос в нативной команде B5 принтера. На экране, как в GoLabel2, высота полос = Narrow × множитель символики.",
            },
            Int("SegmentsPerRow", "Сегментов в строке (2–20)", GSym, true, 2, 20, "4") with
            {
                EnabledWhen = v => v.GetValueOrDefault("Symbology") == "GS1ExpandedStacked",
            },
            Bool("bBuiltinFont", "Встроенный шрифт (нативный B5…)", GSym, true, true) with
            {
                Hint = "Включено — нативная команда принтера B5… (с подписью, если задано выравнивание). Выключено — растр Q.",
            },
            Bool("GraphicMode", "Печать картинкой (GraphicMode)", GSym, false, false) with
            {
                Hint = "Переводит печать GS1 DataBar на растровый блок Q независимо от режима шрифта.",
            },
            Select("CaptionAlignment", "Выравнивание подписи", GCaption, true, "BottomAndLeft", null)
                with
                {
                    Options = CaptionOptions,
                    Hint = "Передаётся в параметр выравнивания нативной команды B5… принтера (подпись рисует принтер).",
                },
        ],

        ["GS1Composite"] =
        [
            Select("Symbology", "Символика Composite", GSym, true, "GS1Omnidirectional", null)
                with { Options = CompositeSymbologyOptions },
            Int("Narrow", "Узкий модуль (Narrow)", GSize, true, 1, 32, "2", inDots: true),
            Int("Height", "Высота полос (0 — авто)", GSize, true, 0, 300, "0", inDots: true) with
            {
                Hint = "Высота в параметре нативной команды B6. На экране и в растре высота берётся из движка кода (как в GoLabel2).",
            },
            Int("SegmentsPerRow", "Сегментов в строке (2–20)", GSym, true, 2, 20, "4") with
            {
                EnabledWhen = v => v.GetValueOrDefault("Symbology") == "GS1ExpandedStacked",
            },
            Select("CaptionAlignment", "Выравнивание подписи", GCaption, true, "BottomAndLeft", null)
                with
                {
                    OptionsFor = v => IsEanComposite(v.GetValueOrDefault("Symbology")) ? CaptionJustifyOptions : CaptionOptions,
                    Hint = "Передаётся в параметр выравнивания нативной команды B6… принтера (подпись рисует принтер). Для UPC/EAN доступны варианты по ширине.",
                },
        ],
        };

        foreach (var key in map.Keys.ToArray())
        {
            var list = map[key].ToList();
            list.Add(RemovePaddingField());
            if (key is "Aztec" or "Pdf417" or "DataMatrix" or "QRCode" or "MicroPdf417")
                list.Add(ToAsciiField());
            if (key is "GS1DataBar" or "Pdf417" or "MaxiCode" or "DataMatrix" or "QRCode" or "MicroPdf417")
                list.Add(CenterOnPrintField());
            map[key] = list;
        }
        return map;
    }

    private static bool IsEanComposite(string? sym) =>
        sym is "GS1Ean8" or "GS1Ean13" or "GS1UpcA" or "GS1UpcE";

    private static IReadOnlyList<TwoDFieldOption> DmFormatOptions()
    {
        var names = TwoDBarcode.DataMatrixFormats;
        var result = new List<TwoDFieldOption>(names.Count);
        for (int i = 0; i < names.Count; i++)
        {
            var n = names[i];
            var caption = i switch
            {
                0 => "Авто (по данным)",
                1 => "Авто DMRE",
                _ when n.StartsWith("DMRE", StringComparison.Ordinal) => n.Replace("X", "×"),
                _ when n.StartsWith("C", StringComparison.Ordinal) => n[1..].Replace("X", "×"),
                _ => n,
            };
            result.Add(new TwoDFieldOption(i.ToString(Ci), caption));
        }
        return result;
    }

    private static TwoDFieldSpec Int(string key, string label, string group, bool panel, double min, double max,
        string def, bool inDots = false) => new()
    {
        Key = key, Label = label, Group = group, InPanel = panel, Kind = TwoDFieldKind.Int,
        Min = min, Max = max, DefaultValue = def, InDots = inDots,
    };

    private static TwoDFieldSpec Bool(string key, string label, string group, bool panel, bool def) => new()
    {
        Key = key, Label = label, Group = group, InPanel = panel, Kind = TwoDFieldKind.Bool,
        DefaultValue = def ? "true" : "false",
    };

    private static TwoDFieldSpec Text(string key, string label, string group, bool panel, string def) => new()
    {
        Key = key, Label = label, Group = group, InPanel = panel, Kind = TwoDFieldKind.Text, DefaultValue = def,
    };

    private static TwoDFieldSpec Select(string key, string label, string group, bool panel, string def,
        params (string Value, string Caption)[] options) => new()
    {
        Key = key, Label = label, Group = group, InPanel = panel, Kind = TwoDFieldKind.Select,
        DefaultValue = def,
        Options = options?.Select(o => new TwoDFieldOption(o.Value, o.Caption)).ToArray() ?? [],
    };
}
