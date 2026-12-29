// Создание новых объектов наклейки (П17.4). Владелец схемы .ezpx — QLabelSDK: XmlSerializer
// читает недостающие элементы как значения конструкторов (Text(), BarCode(), QRectangle()…),
// поэтому новый объект собирается по образцу файлов, сохранённых самим GoLabel (эталоны
// C:\GGA1C\golden: все свойства без [DefaultValue] — на месте, значения — конструкторные),
// с подстановкой положения, данных и размеров. Единицы X/Y/размеров — точки принтера,
// как в самих файлах (GraphicShape.UnitType = Dot).
using System.Globalization;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Виды объектов, которые добавляет панель инструментов редактора (П17.4).</summary>
public enum EzpxShapeKind
{
    /// <summary>«Текст» — шрифт принтера (команда A/AT).</summary>
    Text,

    /// <summary>«Текстовое поле» — шрифт Windows (растр Q, WindowText).</summary>
    WindowText,

    /// <summary>Штрихкод Code39 (команда B, подпись встроенным шрифтом).</summary>
    BarCode,

    /// <summary>Линия (команда L).</summary>
    Line,

    /// <summary>Рамка (команда R, QRectangle).</summary>
    Rectangle,

    /// <summary>Закрашенный прямоугольник — линия с заливкой (команда L, lineShape FillRect).</summary>
    RectangleFill,

    /// <summary>Эллипс (растр Q, как рисует GoLabel).</summary>
    Ellipse,

    /// <summary>Картинка (растр Q, Image с BitmapCmd).</summary>
    Image,

    RoundRect,
    Triangle,
    Diamond,
    Table,

    // 2D «Другие виды штрихкодов» (внедрено 28.12.2026 по варианту 1: команды EZPL принтера где есть,
    // иначе растр Q через NeoEncoderCore).
    QrCode,
    DataMatrix,
    Aztec,
    Pdf417,
    MicroPdf417,
    CodaBlockF,
    DotCode,
    HanXin,
    MaxiCode,
    Gs1DataBar,
    Gs1Composite,
}

public static class EzpxShapeKinds
{
    /// <summary>Имена видов для DTO и JS: text, windowtext, barcode, line, rect, rectfill, ellipse, image.</summary>
    public static bool IsTwoDKind(EzpxShapeKind kind) => kind is EzpxShapeKind.QrCode or EzpxShapeKind.DataMatrix
        or EzpxShapeKind.Aztec or EzpxShapeKind.Pdf417 or EzpxShapeKind.MicroPdf417 or EzpxShapeKind.CodaBlockF
        or EzpxShapeKind.DotCode or EzpxShapeKind.HanXin or EzpxShapeKind.MaxiCode
        or EzpxShapeKind.Gs1DataBar or EzpxShapeKind.Gs1Composite;

    public static bool TryParse(string? value, out EzpxShapeKind kind)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "text": kind = EzpxShapeKind.Text; return true;
            case "windowtext": kind = EzpxShapeKind.WindowText; return true;
            case "barcode": kind = EzpxShapeKind.BarCode; return true;
            case "line": kind = EzpxShapeKind.Line; return true;
            case "rect": kind = EzpxShapeKind.Rectangle; return true;
            case "rectfill": kind = EzpxShapeKind.RectangleFill; return true;
            case "ellipse": kind = EzpxShapeKind.Ellipse; return true;
            case "triangle": kind = EzpxShapeKind.Triangle; return true;
            case "diamond": kind = EzpxShapeKind.Diamond; return true;
            case "table": kind = EzpxShapeKind.Table; return true;
            case "roundrect": kind = EzpxShapeKind.RoundRect; return true;
            case "image": kind = EzpxShapeKind.Image; return true;
            case "qrcode" or "qr": kind = EzpxShapeKind.QrCode; return true;
            case "datamatrix": kind = EzpxShapeKind.DataMatrix; return true;
            case "aztec": kind = EzpxShapeKind.Aztec; return true;
            case "pdf417": kind = EzpxShapeKind.Pdf417; return true;
            case "micropdf417": kind = EzpxShapeKind.MicroPdf417; return true;
            case "codablockf": kind = EzpxShapeKind.CodaBlockF; return true;
            case "dotcode": kind = EzpxShapeKind.DotCode; return true;
            case "hanxin": kind = EzpxShapeKind.HanXin; return true;
            case "maxicode": kind = EzpxShapeKind.MaxiCode; return true;
            case "gs1databar": kind = EzpxShapeKind.Gs1DataBar; return true;
            case "gs1composite": kind = EzpxShapeKind.Gs1Composite; return true;
            default: kind = default; return false;
        }
    }
}

/// <summary>Имя атрибута xsi:type.</summary>
public static class EzpxXml
{
    public static readonly XNamespace Xsi = "http://www.w3.org/2001/XMLSchema-instance";

    /// <summary>Число в формате XmlSerializer — инвариантная культура, «R».</summary>
    public static string Num(float value) => value.ToString("R", CultureInfo.InvariantCulture);
}

public static class EzpxShapeFactory
{
    public const double DefaultStrokeMm = 0.333;

    /// <summary>
    /// Новый объект по виду. Место и размеры — точки принтера; данные — конструкторные
    /// значения GoLabel («QLabel» у текстов, «1234» у штрихкода), картинка — содержимое файла.
    /// <paramref name="id"/> — номер объекта: GoLabel ставит Id сам (ObjectId++), здесь —
    /// следующий за максимальным в файле, чтобы ItemLabel не спорил с существующими.
    /// <paramref name="dotsPerMm"/> — масштаб шаблона для перевода толщины контура в точки.
    /// <paramref name="imageFileName"/> — исходное имя файла картинки: GoLabel зависает
    /// на предпросмотре/печати картинки с пустым FileName (грабли П17.4, см. docs/printing);
    /// пишем туда имя загрузки — файла по нему на машине печати нет, GoLabel берёт BitmapCmd.
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    public static XElement Create(EzpxShapeKind kind, float xDots, float yDots, int id,
        float dotsPerMm, string? imageBase64 = null, string? imageFileName = null, BarCodeType barcodeType = BarCodeType.Code39)
    {
        var strokeDots = (float)(DefaultStrokeMm * dotsPerMm);
        return kind switch
        {
            EzpxShapeKind.Text => Text(xDots, yDots, id),
            EzpxShapeKind.WindowText => WindowText(xDots, yDots, id),
            EzpxShapeKind.BarCode => BarCode(xDots, yDots, id, barcodeType),
            EzpxShapeKind.Line => Line(xDots, yDots, id, strokeDots),
            EzpxShapeKind.Rectangle => Rectangle(xDots, yDots, id, strokeDots),
            EzpxShapeKind.RectangleFill => RectangleFill(xDots, yDots, id),
            EzpxShapeKind.Ellipse => Ellipse(xDots, yDots, id, strokeDots),
            EzpxShapeKind.Triangle => Polygon(xDots, yDots, id, "TriangleUp"),
            EzpxShapeKind.Diamond => Polygon(xDots, yDots, id, "Diamond"),
            EzpxShapeKind.Table => Table(xDots, yDots, id),
            EzpxShapeKind.RoundRect => RoundRect(xDots, yDots, id, strokeDots),
            EzpxShapeKind.Image => Image(xDots, yDots, id, imageBase64
                ?? throw new ArgumentException("Для картинки нужен файл (base64).", nameof(imageBase64)),
                imageFileName),
            _ when EzpxShapeKinds.IsTwoDKind(kind) => TwoD(kind, xDots, yDots, id, dotsPerMm),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
        };
    }

    private static string TwoDXmlType(EzpxShapeKind kind) => kind switch
    {
        EzpxShapeKind.QrCode => "QRCode",
        EzpxShapeKind.Gs1DataBar => "GS1DataBar",
        EzpxShapeKind.Gs1Composite => "GS1Composite",
        _ => kind.ToString(),
    };

    /// <summary>
    /// Новый 2D объект собирается из XML, который выдал сам XmlSerializer класса QLabelSDK на чистом
    /// конструкторе (все конструкторные атрибуты, MultiLineCaption, CharTruncateRule — эталонные).
    /// Отличия от пустого конструктора — осознанные, под пользователя «печать командами где можно»:
    /// DotCode оставляем bBuiltinFont=false (при true сам GoLabel2 рисует на канве красный ❌ вместо кода);
    /// GS1Composite даём Data с «|» (основной|составной), чтобы CCA-код сразу рисовался и на канве.
    /// </summary>
    private static XElement TwoD(EzpxShapeKind kind, float xDots, float yDots, int id, float dotsPerMm)
    {
        var xmlName = TwoDXmlType(kind);
        var resource = $"GGA1C.Sync.Printing.GoLabel.Ezpx.TwoDDefaults.{xmlName}.xml";
        var asm = typeof(EzpxShapeFactory).Assembly;
        using var stream = asm.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"Нет ресурса {resource}.");
        var shape = XElement.Load(stream);
        shape.SetAttributeValue("X", EzpxXml.Num(xDots));
        shape.SetAttributeValue("Y", EzpxXml.Num(yDots));
        shape.SetAttributeValue("AlignPointX", EzpxXml.Num(xDots));
        shape.SetAttributeValue("AlignPointY", EzpxXml.Num(yDots));
        shape.SetElementValue("Id", id);
        var label = shape.Element("ItemLabel")?.Value ?? (xmlName + "1");
        var prefix = new string(label.TakeWhile(char.IsLetter).ToArray());
        if (string.IsNullOrEmpty(prefix)) prefix = xmlName;
        shape.SetElementValue("ItemLabel", prefix + id);

        if (kind == EzpxShapeKind.DotCode) shape.SetAttributeValue("bBuiltinFont", "false");
        var data = kind switch
        {
            EzpxShapeKind.Gs1Composite => "0061414199999|12",
            _ => shape.Element("Data")?.Value ?? "1234",
        };
        shape.SetElementValue("Data", data);
        shape.SetElementValue("DispData", data);

        var dpi = Math.Clamp(dotsPerMm * 25.4f, 72f, 1200f);
        var (w, h) = Raster.TwoDBarcode.NaturalDotSize(xmlName, data, shape, dpi)
            ?? Raster.TwoDBarcode.CodaBlockFrameDots(shape);
        // Рамка CODABLOCK F теперь строится энкодером; на случай некодируемых данных — ненулевая заглушка.
        if (kind == EzpxShapeKind.CodaBlockF && w <= 0) (w, h) = Raster.TwoDBarcode.CodaBlockFrameDots(shape);
        w = Math.Max(8, w);
        h = Math.Max(8, h);
        shape.SetElementValue("BoundRectWidth", EzpxXml.Num(w));
        shape.SetElementValue("BoundRectHeight", EzpxXml.Num(h));
        if (shape.Element("BoundRect") is { } b)
        {
            b.SetElementValue("X", EzpxXml.Num(xDots));
            b.SetElementValue("Y", EzpxXml.Num(yDots));
            b.SetElementValue("Width", EzpxXml.Num(w));
            b.SetElementValue("Height", EzpxXml.Num(h));
            if (b.Element("Location") is { } loc)
            {
                loc.SetElementValue("X", EzpxXml.Num(xDots));
                loc.SetElementValue("Y", EzpxXml.Num(yDots));
            }
            if (b.Element("Size") is { } sz)
            {
                sz.SetElementValue("Width", EzpxXml.Num(w));
                sz.SetElementValue("Height", EzpxXml.Num(h));
            }
        }
        return shape;
    }

    /// <summary>Размеры, заданные протяжкой, в родных полях фигуры EZPX.</summary>
    public static void SetDrawnSize(XElement shape, EzpxShapeKind kind, float width, float height, bool verticalLine = false)
    {
        if (kind is not (EzpxShapeKind.Rectangle or EzpxShapeKind.RectangleFill or EzpxShapeKind.Ellipse or EzpxShapeKind.RoundRect or EzpxShapeKind.Triangle or EzpxShapeKind.Diamond or EzpxShapeKind.Table or EzpxShapeKind.Line))
            throw new ArgumentException("У этого вида объекта нет размещения протяжкой.");
        if (!float.IsFinite(width) || !float.IsFinite(height) || width < 1.99f || height < 1.99f
            || width > 32767 || height > 32767 || (kind is EzpxShapeKind.Ellipse or EzpxShapeKind.RoundRect or EzpxShapeKind.Triangle or EzpxShapeKind.Diamond && width * height > 16_000_000))
            throw new ArgumentException("Недопустимый размер фигуры.");

        if (kind == EzpxShapeKind.Line)
        {
            // У линии толщина хранится как поперечный размер, а протяжка задаёт длину.
            var thickness = (float)shape.Element((string?)shape.Element("lineShape") == "VLine" ? "Width" : "Height")!;
            shape.SetElementValue("lineShape", verticalLine ? "VLine" : "HLine");
            if (verticalLine) width = thickness;
            else height = thickness;
        }
        shape.SetElementValue("Width", EzpxXml.Num(width));
        shape.SetElementValue("Height", EzpxXml.Num(height));
        if (kind == EzpxShapeKind.Table) EzpxTable.Sync(shape, 0, 0);
    }

    // ── Общие части — как в файлах GoLabel ────────────────────────────────────

    private static XElement Shape(string type, string name, float x, float y, int id, string itemLabel,
        params object[] extra)
    {
        var shape = new XElement("GraphicShape",
            new XAttribute(EzpxXml.Xsi + "type", type),
            new XAttribute("Style", "Cross"),
            new XAttribute("IsPrint", true),
            new XAttribute("PageAlignment", "None"),
            new XAttribute("Locked", false),
            new XAttribute("bStroke", true),
            new XAttribute("bFill", true),
            new XAttribute("Direction", "Angle0"),
            new XAttribute("X", EzpxXml.Num(x)),
            new XAttribute("Y", EzpxXml.Num(y)),
            new XAttribute("Alignment", "Left"),
            new XAttribute("AlignPointX", EzpxXml.Num(x)),
            new XAttribute("AlignPointY", EzpxXml.Num(y)),
            new XAttribute("FontScript", "Default"),
            new XElement("qHitOnCircumferance", false),
            new XElement("Selected", false),
            new XElement("iBackground_color", 4294967295),
            new XElement("Id", id),
            new XElement("ItemLabel", itemLabel),
            new XElement("ObjectDrawMode", "FW"),
            new XElement("Name", name),
            new XElement("GroupID", 0),
            new XElement("GroupSelected", false));
        foreach (var item in extra)
        {
            shape.Add(item);
        }

        return shape;
    }

    /// <summary>Правило обрезки clsCharTruncateRule — у каждого Graphic в файле GoLabel.</summary>
    private static XElement CharTruncateRule() => new("CharTruncateRule",
        new XElement("TrimLeft", false),
        new XElement("TrimRight", false),
        new XElement("RemoveCharLeft", false),
        new XElement("RemoveCharLeftNo", 0),
        new XElement("RemoveCharRight", false),
        new XElement("RemoveCharRightNo", 0),
        new XElement("KeepCharLeft", false),
        new XElement("KeepCharLeftNo", 6),
        new XElement("KeepCharRight", false),
        new XElement("KeepCharRightNo", 6),
        new XElement("RemoveDotZero", false));

    /// <summary>Общие дети Graphic — как пишет XmlSerializer (свойства без значений по умолчанию).</summary>
    private static object[] GraphicCommon(string data)
    {
        return
        [
            CharTruncateRule(),
            new XElement("bReplaceSpecialCharFromDB", false),
            new XElement("CharFilterRule", "None"),
            new XElement("LinkMode", "OriginalData"),
            new XElement("GraphicMode", false),
            new XElement("ReplaceInfoItems"),
            new XElement("FormatType", "None"),
            new XElement("P1"),
            new XElement("P2"),
            new XElement("P3"),
            new XElement("P4"),
            new XElement("Culture", "ru-RU"),
            new XElement("calendar", "GregorianCalendar"),
            new XElement("GetAiFromDigitalLink", false),
            new XElement("DataField", "None"),
            new XElement("Prompt", "None"),
            new XElement("DispData", data),
            new XElement("bRemovePreZeroAndEmpty", false),
            new XElement("Data", data),
            new XElement("ItemInfoList"),
        ];
    }

    /// <summary>Graphic.rectangle: sibling-элементы Width/Height, затем BoundRect —
    /// у GoLabel он побеждает (см. EzpxReader.ReadBoundRect).</summary>
    private static object[] BoundRect(float x, float y, float width, float height)
    {
        return
        [
            new XElement("BoundRectWidth", EzpxXml.Num(width)),
            new XElement("BoundRectHeight", EzpxXml.Num(height)),
            new XElement("BoundRect",
                new XElement("Location",
                    new XElement("X", EzpxXml.Num(x)),
                    new XElement("Y", EzpxXml.Num(y))),
                new XElement("Size",
                    new XElement("Width", EzpxXml.Num(width)),
                    new XElement("Height", EzpxXml.Num(height))),
                new XElement("X", EzpxXml.Num(x)),
                new XElement("Y", EzpxXml.Num(y)),
                new XElement("Width", EzpxXml.Num(width)),
                new XElement("Height", EzpxXml.Num(height))),
        ];
    }

    // ── Виды объектов ─────────────────────────────────────────────────────────

    /// <summary>Text: шрифт принтера, встроенный слот Default. Начальный кегль — конструкторный
    /// (FontHeight/FontWidth = 1, слот F-размера задаёт принтер); размер рамки — оценка, GoLabel
    /// перемеряет при показе, канва хаба рамку текста считает отдельно.</summary>
    private static XElement Text(float x, float y, int id)
    {
        const string data = "QLabel";
        var shape = Shape("Text", "A", x, y, id, $"A{id}",
            new XAttribute("TextAlign", "Left"),
            new XAttribute("FontCmd", "Microsoft Sans Serif,18\r\n"),
            new XAttribute("FontType", "BuiltIn_Bitmap_Font"),
            new XAttribute("TextSpace", 0),
            new XAttribute("Encoding", "Default"),
            new XAttribute("FontId", "Default"),
            new XAttribute("FontHeight", 1),
            new XAttribute("FontWidth", 1),
            new XAttribute("IsInverse", false),
            new XAttribute("IsUTF8", true),
            new XAttribute("IsCheckDigit", false),
            new XAttribute("UsePrinterClock", true));
        shape.Add(GraphicCommon(data));
        shape.Add(BoundRect(x, y, data.Length * 16f, 40f));
        shape.Add(new XElement("NormalRatio", true));
        shape.Add(new XElement("BTrueType", true));
        return shape;
    }

    /// <summary>WindowText: шрифт Windows, растр. FontHeight/FontWidth = 1000 — нейтральное
    /// отношение, как в файлах GoLabel; размер рамки — натуральный размер растра, его ставит
    /// EzpxEditor.AdjustNewShapeBounds после рендера.</summary>
    private static XElement WindowText(float x, float y, int id)
    {
        const string data = "QLabel";
        var shape = Shape("WindowText", "W", x, y, id, $"WindowText_{id}",
            new XAttribute("FontCmd", "Microsoft Sans Serif,24\r\n"),
            new XAttribute("FontHeight", 1000),
            new XAttribute("FontWidth", 1000),
            new XAttribute("TextSpace", 0),
            new XAttribute("bSpaceCropping", false));
        shape.Add(GraphicCommon(data));
        shape.Add(BoundRect(x, y, 100f, 100f));
        shape.Add(new XElement("BTrueType", true));
        shape.Add(new XElement("Angle", 0));
        shape.Add(new XElement("IsInverse", false));
        shape.Add(new XElement("VerticalKerningOffset", 0));
        shape.Add(new XElement("CharacterSpacingRate", 0));
        return shape;
    }

    /// <summary>BarCode Code39 командой (bBuiltinFont=true — подпись встроенным шрифтом);
    /// высота 60 точек ≈ 7,5 мм — читаемый сканером старт, дальше масштабирование мышью.
    /// Размер рамки — натуральный размер нашего кодера (AdjustNewShapeBounds).</summary>
    private static XElement BarCode(float x, float y, int id, BarCodeType type)
    {
        var data = EzpxBarcodeSymbologies.InsertionData(type);
        var shape = Shape("BarCode", "B", x, y, id, $"BarCode_{id}",
            new XAttribute("FontCmd", "Microsoft Sans Serif,17\r\n"),
            new XAttribute("Symbology", type.ToString()),
            // Подпись по центру под полосами: так в эталонах GoLabel и это выравнивание умеет
            // рисовать растр канвы (TopAndLeft/BottomAndCenter; см. Code39Raster.Render).
            new XAttribute("CaptionAlignment", "BottomAndCenter"),
            new XAttribute("Height", 60),
            new XAttribute("Width", 4),
            new XAttribute("Narrow", 2),
            new XAttribute("BearerBarStyle", 3),
            new XAttribute("BearerBarWidth", 5),
            new XAttribute("QuietZoneWidth", 9),
            new XAttribute("Offset", 1),
            new XAttribute("bDisplayChecksum", true),
            new XAttribute("bDisplayStartStopChar", false),
            new XAttribute("bBuiltinFont", true),
            new XAttribute("bSetBuiltinFontSize", false),
            new XAttribute("Code128Subset", "Auto"));
        shape.Add(GraphicCommon(data));
        shape.Add(new XElement("DateFormat", "y2/me/dd"));
        shape.Add(BoundRect(x, y, 120f, 70f));
        shape.Add(new XElement("CheckDigitType", "MOD_43"));
        shape.Add(new XElement("Use_ITF_T2", true));
        shape.Add(new XElement("CustomizeGuardBar", false));
        shape.Add(new XElement("GuardBarHeight", 0));
        return shape;
    }

    /// <summary>Line: горизонтальная линия длиной 80 точек.</summary>
    private static XElement Line(float x, float y, int id, float strokeDots) =>
        Shape("Line", "L", x, y, id, $"L{id}",
            new XElement("lineShape", "HLine"),
            new XElement("Height", EzpxXml.Num(strokeDots)),
            new XElement("Operation", 111),
            new XElement("Width", 80));

    /// <summary>QRectangle: рамка 48×48 точек при вставке кликом, как в GoLabel II.</summary>
    private static XElement Rectangle(float x, float y, int id, float strokeDots) =>
        Shape("QRectangle", "R", x, y, id, $"R{id}",
            new XElement("Height", 48),
            new XElement("HStroke", EzpxXml.Num(strokeDots)),
            new XElement("VStroke", EzpxXml.Num(strokeDots)),
            new XElement("Width", 48));

    /// <summary>Закрашенный прямоугольник: Line с lineShape=FillRect 80×40 — печатается
    /// командой L с заливкой, как «закрашенный прямоугольник» GoLabel.</summary>
    private static XElement RectangleFill(float x, float y, int id) =>
        Shape("Line", "L", x, y, id, $"L{id}",
            new XElement("lineShape", "FillRect"),
            new XElement("Height", 40),
            new XElement("Operation", 111),
            new XElement("Width", 80));

    /// <summary>Эллипс 80×40 — по схеме эталона GoLabel: заливка выключена,
    /// сплошная линия; рисуется растром Q тем же кодом, что печать (EllipseBitmap).</summary>
    private static XElement Ellipse(float x, float y, int id, float strokeDots)
    {
        var shape = Shape("Ellipse", "E", x, y, id, $"E{id}",
            new XElement("DashStyle", "Solid"),
            new XElement("Height", 40),
            new XElement("Stroke", EzpxXml.Num(strokeDots)),
            new XElement("Width", 80));
        // Общий заголовок ставит bFill="true"; SetAttributeValue перезаписывает на эталонное.
        shape.SetAttributeValue("bFill", false);
        return shape;
    }

    private static XElement RoundRect(float x, float y, int id, float strokeDots)
    {
        var shape = Shape("RoundRect", "RR", x, y, id, $"RR{id}",
            new XElement("DashStyle", "Solid"),
            new XElement("Height", 48),
            new XElement("Stroke", EzpxXml.Num(strokeDots)),
            new XElement("Width", 48),
            new XElement("ArcRadius", 0));
        shape.SetAttributeValue("bFill", false);
        return shape;
    }

    private static XElement Polygon(float x, float y, int id, string type)
    {
        var shape = Shape("VarShape", "RR", x, y, id, $"RR{id}",
            new XElement("DashStyle", "Solid"), new XElement("Height", 48), new XElement("Stroke", 4),
            new XElement("Width", 48), new XElement("ShapeType", type));
        shape.SetAttributeValue("bFill", false);
        return shape;
    }

    private static XElement Table(float x, float y, int id)
    {
        var shape = Shape("TableForm", "R", x, y, id, $"R{id}",
            new XAttribute("Column", 2), new XAttribute("Row", 2), new XAttribute("LineThick", 4),
            new XAttribute("MoveLineH", false), new XAttribute("MoveLineV", false),
            new XElement("Width", 160), new XElement("Height", 80),
            new XElement("HStroke", 4), new XElement("VStroke", 4));
        EzpxTable.Sync(shape, 0, 0);
        return shape;
    }

    /// <summary>Image: картинка из файла (BitmapCmd, base64); рамка — натуральный размер
    /// (точки = пиксели, как вставляет GoLabel), поэтому читаем размер файла здесь.
    /// FileName — непустое имя файла: с пустым GoLabel зависает на предпросмотре/печати
    /// (проверено GoLabel II V2.1.4 через командную строку, 1.12.2026); на машине печати
    /// файла по этому имени нет — GoLabel и хаб берут картинку из BitmapCmd.</summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private static XElement Image(float x, float y, int id, string imageBase64, string? imageFileName)
    {
        using var stream = new MemoryStream(Convert.FromBase64String(imageBase64), writable: false);
        using var bitmap = new System.Drawing.Bitmap(stream);
        var fileName = string.IsNullOrWhiteSpace(imageFileName)
            ? "image.png"
            : Path.GetFileName(imageFileName);
        var shape = Shape("Image", "Y", x, y, id, $"Image_{id}",
            new XAttribute("FixedRatio", true));
        shape.Add(GraphicCommon(""));
        shape.Add(BoundRect(x, y, bitmap.Width, bitmap.Height));
        shape.Add(new XElement("BitmapCmd", imageBase64));
        shape.Add(new XElement("FixedAspectRatio", false));
        shape.Add(new XElement("LoadToDevice", false));
        shape.Add(new XElement("FileName", fileName));
        shape.Add(new XElement("Identifier"));
        shape.Add(new XElement("DitherType", "Default"));
        shape.Add(new XElement("RotationFlip", "RotateNoneFlipNone"));
        shape.Add(new XElement("Angle", 0));
        shape.Add(new XElement("Binverse", false));
        return shape;
    }
}
