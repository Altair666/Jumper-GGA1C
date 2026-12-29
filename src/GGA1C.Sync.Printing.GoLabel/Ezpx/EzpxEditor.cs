// Правка .ezpx с сохранением. Читаем и пишем один XDocument: у каждой фигуры EzpxReader
// оставляет исходный элемент (EzpxShape.Element), правки вносятся прямо в него, а в модели
// дублируются для превью. Неизвестные порту поля (а их у объектов больше, чем перенесено)
// так никуда не деваются — сохранённый файл остаётся шаблоном GoLabel.
using System.Xml;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>
/// Правка настроек страницы (Setup): размер наклейки и зазор в мм, отступы в точках,
/// скорость, плотность, копии, способ печати (PrintMode 0 = ^AT термоперенос, 1 = ^AD
/// прямая). null — не менять.
/// </summary>
public sealed record EzpxSetupEdit(
    float? WidthMm = null,
    float? HeightMm = null,
    float? GapMm = null,
    int? LeftMarginDots = null,
    int? RightMarginDots = null,
    int? TopMarginDots = null,
    int? BottomMarginDots = null,
    int? HorAcross = null,
    int? VerAcross = null,
    float? HorGapMm = null,
    float? VerGapMm = null,
    int? AcrossType = null,
    int? Shape = null,
    int? LabelType = null,
    float? FeedMm = null,
    float? BlackMarkMm = null,
    bool? BlackMarkAfter = null,
    int? Speed = null,
    int? Darkness = null,
    int? Copies = null,
    bool? DirectThermal = null,
    float? BlackMarkPositionMm = null,
    int? LabelMode = null);

/// <summary>Правка одного объекта по его номеру в списке Shapes. null — не менять.
/// Remove = true удаляет объект; другие поля при этом игнорируются.</summary>
public sealed record EzpxShapeEdit(
    int Index,
    float? X = null,
    float? Y = null,
    float? Width = null,
    float? Height = null,
    string? Data = null,
    bool Remove = false,
    float? FontScale = null,
    string? TextAlign = null,
    bool? Bold = null,
    bool? Italic = null,
    bool? Underline = null,
    string? FontFamily = null,
    float? FontHeightPoints = null,
    string? ItemLabel = null,
    bool? Locked = null,
    bool? IsPrint = null,
    IReadOnlyDictionary<string, string>? FigureProperties = null,
    IReadOnlyDictionary<string, string>? ImageProperties = null,
    IReadOnlyDictionary<string, string>? TextProperties = null,
    float? BarcodeNarrowDots = null,
    EzpxBarcodeSettings? BarcodeSettings = null,
    IReadOnlyDictionary<string, string>? TwoDProperties = null);

public sealed partial class EzpxEditor
{
    private readonly XDocument _doc;
    private readonly XElement _root;

    private EzpxEditor(XDocument doc, EzpxTemplate template)
    {
        _doc = doc;
        _root = doc.Root!;
        Template = template;
        _doc.Changed += (_, _) => HasXmlChanges = true;
    }

    public EzpxTemplate Template { get; }
    public bool HasXmlChanges { get; private set; }

    public static EzpxEditor Load(Stream stream)
    {
        // Те же настройки, что у EzpxReader.Load: в настоящих шаблонах есть ссылка на символ 0.
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { CheckCharacters = false });
        var doc = XDocument.Load(reader, LoadOptions.PreserveWhitespace);
        var root = doc.Root ?? throw new FormatException("Пустой .ezpx");
        if (root.Name.LocalName != "PrintJob")
        {
            throw new FormatException($"Корневой элемент .ezpx — {root.Name.LocalName}, ожидался PrintJob");
        }
        return new EzpxEditor(doc, EzpxReader.ReadForEditing(root));
    }

    /// <summary>
    /// Применить правки. Для объектов с BoundRect положение меняется и в атрибутах X/Y, и в
    /// самом BoundRect — GoLabel читает его оттуда (см. EzpxReader.ReadShape), рассинхрон
    /// означал бы, что GoLabel и хаб видят разные места. Ширина/высота у «Текста» принтера
    /// отсутствует — такая правка игнорируется.
    /// </summary>
    public void Apply(IReadOnlyList<EzpxShapeEdit> edits, bool previewData = false, bool validatePanelPosition = false)
    {
        // Удаления применяются первыми, по убыванию индекса — чтобы сдвиг индексов после
        // удаления не направил остальные правки в чужие объекты. Смешивать удаление и правку
        // в одном запросе нельзя: правки с индексами после удалённого игнорируются.
        var removals = edits.Where(e => e.Remove).Select(e => e.Index).OrderDescending().ToList();

        if (removals.Count > 0)
        {
            foreach (var index in removals)
            {
                RemoveShape(index);
            }

            return;
        }

        ApplyItemLabels(edits);

        foreach (var requested in edits)
        {
            if (requested.Index < 0 || requested.Index >= Template.Label.Shapes.Count)
            {
                continue;
            }

            var shape = Template.Label.Shapes[requested.Index];
            var e = shape.Element!;
            var oldX = shape.X; var oldY = shape.Y;
            var edit = requested with
            {
                X = requested.X == shape.X ? null : requested.X,
                Y = requested.Y == shape.Y ? null : requested.Y,
            };
            if (shape.Locked && edit.Locked != false && (edit.X is not null || edit.Y is not null))
                throw new InvalidOperationException("Координаты заблокированного объекта нельзя менять.");
            if (validatePanelPosition)
            {
                if (edit.X is { } newX) EzpxObjectProperties.CheckPosition(Template.Setup, shape, newX, horizontal: true);
                if (edit.Y is { } newY) EzpxObjectProperties.CheckPosition(Template.Setup, shape, newY, horizontal: false);
            }
            if (edit.Locked is { } locked && locked != shape.Locked)
                SetAttr(e, "Locked", XmlConvert.ToString(shape.Locked = locked));
            if (edit.IsPrint is { } isPrint && isPrint != shape.IsPrint)
                SetAttr(e, "IsPrint", XmlConvert.ToString(shape.IsPrint = isPrint));

            if (edit.Data is { } data && shape is EzpxGraphic graphic && data != graphic.Data
                && EzpxObjectProperties.CanHaveTextData(shape))
            {
                if (!previewData && EzpxObjectProperties.HasLinkedData(graphic))
                    throw new InvalidOperationException("Нельзя заменить связанное содержимое объекта обычным текстом.");
                graphic.Data = data;
                SetChild(e, "Data", data);
                if (graphic is EzpxBarCode && e.Element("ItemInfoList")?.Elements("Item").ToArray() is [var item]
                    && (string?)item.Element("ItemSymbol") == "1")
                {
                    SetChild(item, "ItemData", data);
                    SetChild(e, "DispData", data);
                }
            }

            // П17.4 (верхняя панель редактора): свойства текстового блока — выравнивание,
            // стиль, семейство и кегль. Стиль и семейство живут в FontCmd («семейство,размер,
            // стиль») — переписываем его целиком, кегль и выравнивание — отдельные атрибуты.
            if (shape is EzpxText textStyle
                && (edit.TextAlign is not null || edit.Bold is not null || edit.Italic is not null
                    || edit.Underline is not null || edit.FontFamily is not null || edit.FontHeightPoints is not null))
            {
                ApplyTextProperties(textStyle, e, edit);
            }

            if (shape is EzpxGraphic graphicShape && e.Element("BoundRect") != null)
            {
                var rect = graphicShape.BoundRect;
                if (shape.TypeName == "WindowText")
                {
                    // У повёрнутого Windows-текста точка отрисовки рассчитывается из BoundRect.
                    // Сохраняем его смещение от X/Y при перемещении и масштабируем при resize.
                    float k = edit.FontScale ?? 1f;
                    if (edit.X is { } textX) rect.X = textX + (rect.X - shape.X) * k;
                    if (edit.Y is { } textY) rect.Y = textY + (rect.Y - shape.Y) * k;
                }
                else
                {
                    if (edit.X is { } rectX) rect.X = rectX;
                    if (edit.Y is { } rectY) rect.Y = rectY;
                }
                graphicShape.BoundRect = rect;
                if (edit.X.HasValue) SetBoundRectField(e, "X", rect.X);
                if (edit.Y.HasValue) SetBoundRectField(e, "Y", rect.Y);
            }
            if (edit.X is { } x)
            {
                shape.X = x;
                ShapePositionXml.SetAnchorX(e, x);
            }
            if (edit.Y is { } y)
            {
                shape.Y = y;
                ShapePositionXml.SetAnchorY(e, y);
            }
            if (EzpxFigureProperties.Fields(shape.TypeName).Count != 0)
            {
                var (width, height) = shape switch
                {
                    EzpxRectangle r => (r.Width, r.Height),
                    EzpxLine l => (l.Width, l.Height),
                    EzpxRasterShape r => (r.Width, r.Height),
                    _ => throw new InvalidOperationException("Неизвестный тип фигуры."),
                };
                edit = edit with { Width = edit.Width == width ? null : edit.Width, Height = edit.Height == height ? null : edit.Height };
                if (validatePanelPosition)
                {
                    CheckFigureSize(edit.Width, horizontal: true);
                    CheckFigureSize(edit.Height, horizontal: false);
                }
                if (edit.FigureProperties is { Count: > 0 } patch)
                    EzpxFigureProperties.Apply(shape, patch, edit.Width ?? width, edit.Height ?? height);
            }
            else if (edit.FigureProperties is { Count: > 0 })
            {
                throw new InvalidOperationException("У выбранного объекта нет свойств фигуры.");
            }

            if (EzpxImageProperties.IsDeviceImage(shape) && shape.TypeName == "Image"
                && (edit.Width.HasValue || edit.Height.HasValue))
                throw new InvalidOperationException("Размер картинки из памяти принтера не редактируется.");
            if (edit.ImageProperties is { Count: > 0 } imagePatch)
                EzpxImageProperties.Apply(shape, imagePatch);
            if (edit.TextProperties is { Count: > 0 } textPatch)
                EzpxTextProperties.Apply(shape, textPatch);
            if (edit.TwoDProperties is { Count: > 0 } twoDPatch)
                TwoDProperties.Apply(shape, twoDPatch);

            bool barcodeSizesEditable = shape is EzpxBarCode priorBarcode && EzpxBarcodeDimensions.CanEdit(priorBarcode);
            if (edit.BarcodeSettings is { } barcodeSettings)
                EzpxBarcodeProperties.Apply(shape, e, barcodeSettings);
            if (edit.BarcodeNarrowDots.HasValue && shape is not EzpxBarCode)
                throw new InvalidOperationException("Узкая линия относится только к штрихкоду.");

            switch (shape)
            {
                case EzpxRasterShape raster:
                    ApplySizeToRaster(raster, e, edit, Template.Setup.Dpi);
                    if (raster.TypeName == "TableForm" && (edit.X != null || edit.Y != null || edit.Width != null
                        || edit.Height != null || edit.FigureProperties is { Count: > 0 }))
                        EzpxTable.Sync(e, shape.X - oldX, shape.Y - oldY);
                    if (raster.TypeName == "WindowText" && edit.FontScale is { } rasterScale)
                        ScaleWindowTextFont(e, rasterScale);
                    break;
                case EzpxBarCode barcode:
                    ApplySizeToBarCode(barcode, e, edit, barcodeSizesEditable);
                    break;
                case EzpxText text when edit.FontScale is { } scale:
                    // У «Текста» нет отдельного размера. Если панель уже передала итоговый
                    // кегль, применяем накопленный масштаб только к ширине знака.
                    if (edit.FontHeightPoints is null)
                        text.FontHeight = Math.Clamp(text.FontHeight * scale, 0.5f, 500f);
                    if (edit.TextProperties?.ContainsKey("FontWidth") != true)
                        text.FontWidth = Math.Clamp(text.FontWidth * scale, 0.5f, 500f);
                    SetAttr(e, "FontHeight", text.FontHeight);
                    SetAttr(e, "FontWidth", text.FontWidth);
                    break;
                case EzpxRectangle rect:
                    if (edit.Width is { } rw)
                    {
                        rect.Width = rw;
                        SetChild(e, "Width", rw);
                    }
                    if (edit.Height is { } rh)
                    {
                        rect.Height = rh;
                        SetChild(e, "Height", rh);
                    }
                    break;
                case EzpxLine line:
                    if (edit.Width is { } lw)
                    {
                        line.Width = lw;
                        SetChild(e, "Width", lw);
                    }
                    if (edit.Height is { } lh)
                    {
                        line.Height = lh;
                        SetChild(e, "Height", lh);
                    }
                    break;
            }

            if (shape is EzpxText anchorText && OperatingSystem.IsWindows()
                && (edit.X != null || edit.Y != null || edit.TextAlign != null || edit.FontHeightPoints != null
                    || edit.FontScale != null || edit.Data != null
                    || edit.TextProperties?.ContainsKey("FontWidth") == true
                    || edit.TextProperties?.ContainsKey("FontHeight") == true || edit.TextProperties?.ContainsKey("Direction") == true))
            {
                // После EzpxTextProperties.Apply и FontScale: BoundRect по итоговым FontWidth/FontHeight,
                // а не по старой ширине знака до применения патча.
                Fonts.TextCanvasLayout.SyncBoundRect(anchorText, Template.Setup.Dpi);
            }
        }
    }

    private void CheckFigureSize(float? dots, bool horizontal)
    {
        if (dots is not { } value) return;
        var maximum = EzpxFigureProperties.SizeMaximum(Template.Setup, horizontal);
        if (EzpxFigureProperties.CheckSize(value, maximum) is { } problem)
            throw new InvalidOperationException($"{EzpxFigureProperties.SizeCaption(null, horizontal)}: {problem}");
    }

    private static void ApplySizeToRaster(EzpxRasterShape raster, XElement e, EzpxShapeEdit edit, float dpi)
    {
        if (Raster.TwoDBarcode.IsTwoD(raster.TypeName))
        {
            // 2D масштабируются размером модуля в родном атрибуте (Multiple/Narrow/Width+Height),
            // а не растягиванием картинки — тогда команда EZPL и растр канвы совпадают.
            if (edit.Width.HasValue || edit.Height.HasValue)
            {
                var (w2d, h2d) = Raster.TwoDBarcode.ScaleToDots(raster, raster.Data, edit.Width, edit.Height, dpi)
                    ?? ((int)Math.Round(edit.Width ?? raster.BoundRect.Width), (int)Math.Round(edit.Height ?? raster.BoundRect.Height));
                w2d = Math.Max(1, w2d);
                h2d = Math.Max(1, h2d);
                var rect2d = raster.BoundRect;
                rect2d.Width = w2d;
                rect2d.Height = h2d;
                raster.BoundRect = rect2d;
                SetChild(e, "BoundRectWidth", (float)w2d);
                SetChild(e, "BoundRectHeight", (float)h2d);
                SetBoundRectField(e, "Width", w2d);
                SetBoundRectField(e, "Height", h2d);
            }
            if (!(edit.Width.HasValue || edit.Height.HasValue)
                && (edit.TwoDProperties is { Count: > 0 } || edit.Data != null
                    || edit.TextProperties?.ContainsKey("Direction") == true))
                TwoDProperties.RefreshBounds(raster, dpi);
            return;
        }

        if (raster.TypeName is "Image" or "Ellipse" or "RoundRect" or "VarShape")
        {
            var currentW = raster.IsGraphic ? raster.BoundRect.Width : raster.Width;
            var currentH = raster.IsGraphic ? raster.BoundRect.Height : raster.Height;
            var nextW = edit.Width ?? currentW;
            var nextH = edit.Height ?? currentH;
            if ((nextW != currentW || nextH != currentH) && EzpxImageProperties.CheckRasterSize(nextW, nextH) is { } problem)
                throw new InvalidOperationException(problem);
        }

        if (!raster.IsGraphic)
        {
            if (edit.Width is { } wDots)
            {
                raster.Width = wDots;
                SetChild(e, "Width", wDots);
            }
            if (edit.Height is { } hDots)
            {
                raster.Height = hDots;
                SetChild(e, "Height", hDots);
            }
            return;
        }

        var rect = raster.BoundRect;
        if (edit.Width is { } w)
        {
            rect.Width = w;
        }
        if (edit.Height is { } h)
        {
            rect.Height = h;
        }
        raster.BoundRect = rect;

        // Порядок у GoLabel: BoundRectWidth/Height — sibling-элементы, затем BoundRect, чьи
        // значения побеждают. Пишем во все места, чтобы GoLabel и хаб видели одно.
        if (edit.Width is { } width)
        {
            SetChild(e, "BoundRectWidth", width);
            SetBoundRectField(e, "Width", width);
        }
        if (edit.Height is { } height)
        {
            SetChild(e, "BoundRectHeight", height);
            SetBoundRectField(e, "Height", height);
        }
    }

    private static void ScaleWindowTextFont(XElement element, float scale)
    {
        var cmd = (string?)element.Attribute("FontCmd") ?? "Microsoft Sans Serif,24";
        var head = cmd.TrimEnd('\r', '\n');
        var fields = head.Split(',');
        if (fields.Length < 2) return;
        var points = XmlConvert.ToSingle(fields[1].Trim());
        fields[1] = EzpxXml.Num(Math.Clamp(points * scale, 0.5f, 500f));
        element.SetAttributeValue("FontCmd", string.Join(',', fields) + cmd[head.Length..]);
    }

    private static void ApplySizeToBarCode(EzpxBarCode barcode, XElement e, EzpxShapeEdit edit, bool initiallyEditable)
    {
        var wide = edit.Width != barcode.Width ? edit.Width : null;
        var height = edit.Height != barcode.Height ? edit.Height : null;
        var narrow = edit.BarcodeNarrowDots != barcode.Narrow ? edit.BarcodeNarrowDots : null;
        if (wide is null && height is null && narrow is null) return;
        if (!initiallyEditable)
            throw new InvalidOperationException("Редактирование размеров этого штрихкода не поддерживается.");

        Check(wide, BarcodeDimension.Wide);
        Check(height, BarcodeDimension.Height);
        Check(narrow, BarcodeDimension.Narrow);
        // Нативный GoLabel читает размеры полос только из атрибутов. Старые дочерние
        // элементы, если они уже есть, не переписываем и не используем как источник.
        if (wide is { } w) SetAttr(e, "Width", barcode.Width = w);
        if (height is { } h) SetAttr(e, "Height", barcode.Height = h);
        if (narrow is { } n) SetAttr(e, "Narrow", barcode.Narrow = n);

        static void Check(float? value, BarcodeDimension dimension)
        {
            if (value is not { } dots) return;
            var (min, max, caption) = EzpxBarcodeDimensions.Get(dimension);
            if (!float.IsFinite(dots) || dots < min || dots > max)
                throw new InvalidOperationException($"{caption}: допустимо от {min} до {max} точек.");
        }
    }

    /// <summary>
    /// Свойства текстового блока (П17.4, верхняя панель): TextAlign — атрибут; стиль и
    /// семейство — части FontCmd («семейство,размер,стиль» с буквами B/I/U/S); кегль —
    /// атрибут FontHeight (и размер в FontCmd, по нему GoLabel меряет строки). Модель
    /// правится теми же полями, что читает EzpxReader — GoLabel видит то же.
    /// </summary>
    private static void ApplyTextProperties(EzpxText text, XElement e, EzpxShapeEdit edit)
    {
        bool fontCmdDirty = false;
        if (edit.TextAlign is { } align && align is "Left" or "Center" or "Right" or "Distributed")
        {
            text.TextAlign = System.Enum.Parse<TextAlignment>(align);
            SetAttr(e, "TextAlign", align);
        }
        if (edit.FontHeightPoints is { } height && height is > 0.5f and <= 500f)
        {
            text.FontHeight = height;
            SetAttr(e, "FontHeight", height);
            fontCmdDirty = true;
        }
        if (edit.Bold is { } bold)
        {
            text.Bold = bold;
            fontCmdDirty = true;
        }
        if (edit.Italic is { } italic)
        {
            text.Italic = italic;
            fontCmdDirty = true;
        }
        if (edit.Underline is { } underline)
        {
            text.Underline = underline;
            fontCmdDirty = true;
        }
        if (edit.FontFamily is { } family && family.Trim().Length > 0)
        {
            text.FontFamily = family.Trim();
            fontCmdDirty = true;
        }

        if (!fontCmdDirty)
        {
            return;
        }

        // Размер в FontCmd: прежний (второй элемент), нет — текущий кегль. У GoLabel строка
        // замера и командапечати согласованы по этой строке.
        string sizeText = "18";
        if ((string?)e.Attribute("FontCmd") is { } existing)
        {
            string[] parts = existing.Split(',');
            if (parts.Length > 1 && float.TryParse(parts[1].Trim(), System.Globalization.CultureInfo.InvariantCulture, out var parsed) && parsed > 0)
            {
                sizeText = parts[1].Trim();
            }
        }
        else if (text.FontType == FontSource.TrueType_Font)
        {
            sizeText = EzpxXml.Num(text.FontHeight);
        }

        string style = (text.Bold ? "B" : "") + (text.Italic ? "I" : "") + (text.Underline ? "U" : "") + (text.Strikeout ? "S" : "");
        string fontCmd = $"{text.FontFamily},{sizeText}" + (style.Length > 0 ? "," + style : "");
        SetAttr(e, "FontCmd", fontCmd);
    }

    private void ApplyItemLabels(IReadOnlyList<EzpxShapeEdit> edits)
    {
        var shapes = Template.Label.Shapes;
        var names = edits.Where(e => e.Index >= 0 && e.Index < shapes.Count
            && e.ItemLabel != null && e.ItemLabel != shapes[e.Index].ItemLabel)
            .ToDictionary(e => e.Index, e => e.ItemLabel!);
        if (names.Count == 0) return;

        var references = _root.Descendants("ItemInfoList").Elements("Item").Elements("LinkItemLabel").ToLookup(e => e.Value);
        var finalLabels = shapes.Select((shape, index) => names.GetValueOrDefault(index, shape.ItemLabel)).ToLookup(v => v);
        var oldLabels = shapes.ToLookup(shape => shape.ItemLabel);
        foreach (var (index, label) in names)
        {
            if (string.IsNullOrWhiteSpace(label) || finalLabels[label].Count() > 1)
                throw new InvalidOperationException("Имя объекта не должно быть пустым или совпадать с именем другого объекта.");
            XmlConvert.VerifyXmlChars(label);
            string previous = shapes[index].ItemLabel;
            if (previous.Length > 0 && references.Contains(previous) && oldLabels[previous].Count() > 1)
                throw new InvalidOperationException($"На имя «{previous}» ссылаются другие объекты, но оно не уникально. Связь неоднозначна.");
        }
        foreach (var (index, label) in names)
        {
            var shape = shapes[index];
            if (shape.ItemLabel.Length > 0)
                foreach (var reference in references[shape.ItemLabel]) reference.Value = label;
            SetChild(shape.Element!, "ItemLabel", shape.ItemLabel = label);
        }
    }

    private static void SetBoundRectField(XElement e, string field, float value)
    {
        // Плоские X/Y/Width/Height и вложенные Location/Size держим одинаковыми: GoLabel читает и те, и другие.
        ShapePositionXml.SetBoundRectField(e, field, value);
    }

    /// <summary>
    /// Атрибут с плавающим значением. Формат — инвариантная культура, как пишет XmlSerializer.
    /// </summary>
    private static void SetAttr(XElement e, string name, float value)
    {
        e.SetAttributeValue(name, value.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
    }

    /// <summary>Строковый атрибут (TextAlign, FontCmd).</summary>
    private static void SetAttr(XElement e, string name, string value)
    {
        e.SetAttributeValue(name, value);
    }

    private static void SetChild(XElement parent, string name, float value)
    {
        SetChild(parent, name, value.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
    }

    private static void SetChild(XElement parent, string name, string value)
    {
        if (parent.Element(name) is { } existing)
        {
            existing.Value = value;
            return;
        }

        // Элемента не было — XmlSerializer не пишет значения по умолчанию. Создаём в конце:
        // порядок элементов для XmlSerializer (а им читает и GoLabel) не важен.
        parent.SetElementValue(name, value);
    }

    /// <summary>
    /// Применить правки настроек страницы к Setup-элементу. Поля Setup — атрибуты
    /// элемента (см. EzpxReader.ReadSetup), пишем тем же способом.
    /// </summary>
    public void ApplySetup(EzpxSetupEdit edit)
    {
        var setup = _root.Element("Setup") ?? throw new InvalidOperationException("В шаблоне нет Setup.");

        void Set(string name, float value) => setup.SetAttributeValue(name, value);

        void SetInt(string name, int value) => setup.SetAttributeValue(name, value);

        if (edit.WidthMm is { } w)
        {
            Template.Setup.LabelWidth = w;
            Set("LabelWidth", w);
        }
        if (edit.HeightMm is { } h)
        {
            Template.Setup.LabelLength = Template.Setup.MediaLengthFromMm(h);
            Set("LabelLength", Template.Setup.LabelLength);
        }
        if (edit.GapMm is { } gap)
        {
            Template.Setup.GapLength = Template.Setup.MediaLengthFromMm(gap);
            Set("GapLength", Template.Setup.GapLength);
        }
        if (edit.LeftMarginDots is { } lm)
        {
            Template.Setup.LeftMargin = lm;
            SetInt("LeftMargin", lm);
        }
        if (edit.TopMarginDots is { } tm)
        {
            Template.Setup.TopMargin = tm;
            SetInt("TopMargin", tm);
        }
        if (edit.Speed is { } speed)
        {
            Template.Setup.Speed = speed;
            SetInt("Speed", speed);
        }
        if (edit.Darkness is { } darkness)
        {
            Template.Setup.Darkness = darkness;
            SetInt("Darkness", darkness);
        }
        if (edit.Copies is { } copies)
        {
            Template.Setup.Copy = copies;
            SetInt("Copy", copies);
        }
        if (edit.DirectThermal is { } direct)
        {
            // DirectThermal=true: 0 = ^AT термоперенос; false: 1 = ^AD прямая печать.
            Template.Setup.PrintMode = direct ? 0 : 1;
            SetInt("PrintMode", Template.Setup.PrintMode);
        }

        // Вкладка «Размещение»: Layout — дочерний элемент Setup с атрибутами
        var layout = setup.Element("Layout") ?? new XElement("Layout");

        var settings = Template.Setup.Layout;
        var mode = edit.LabelMode ?? settings.LabelMode;
        var changedMode = mode != settings.LabelMode;
        var hor = edit.HorAcross ?? (changedMode ? settings.PageHorAcross : (int?)null);
        var ver = edit.VerAcross ?? (changedMode ? settings.PageVerAcross : (int?)null);
        var horGap = edit.HorGapMm ?? (changedMode ? settings.PageHorGap : (float?)null);
        var verGap = edit.VerGapMm ?? (changedMode ? settings.PageVerGap : (float?)null);

        if (edit.LabelMode is not null)
        {
            settings.LabelMode = mode;
            layout.SetAttributeValue("LabelMode", mode);
        }

        // Mode 1 keeps a visual sub-label grid, but the printer sees a single
        // full label. The four *Mode1 attributes are metadata for that grid.
        if (mode == 1)
        {
            if (hor.HasValue) layout.SetAttributeValue("HorAcrossMode1", settings.HorAcrossMode1 = hor.Value);
            if (ver.HasValue) layout.SetAttributeValue("VerAcrossMode1", settings.VerAcrossMode1 = ver.Value);
            if (horGap.HasValue) layout.SetAttributeValue("HorGapMode1", settings.HorGapMode1 = horGap.Value);
            if (verGap.HasValue) layout.SetAttributeValue("VerGapMode1", settings.VerGapMode1 = verGap.Value);

            if (edit.LabelMode.HasValue || hor.HasValue || ver.HasValue || horGap.HasValue || verGap.HasValue)
            {
                layout.SetAttributeValue("HorAcross", settings.HorAcross = 1);
                layout.SetAttributeValue("VerAcross", settings.VerAcross = 1);
                layout.SetAttributeValue("HorGap", settings.HorGap = 0f);
                layout.SetAttributeValue("VerGap", settings.VerGap = 0f);
            }
        }
        else
        {
            if (hor.HasValue) layout.SetAttributeValue("HorAcross", settings.HorAcross = hor.Value);
            if (ver.HasValue) layout.SetAttributeValue("VerAcross", settings.VerAcross = ver.Value);
            if (horGap.HasValue) layout.SetAttributeValue("HorGap", settings.HorGap = horGap.Value);
            if (verGap.HasValue) layout.SetAttributeValue("VerGap", settings.VerGap = verGap.Value);
        }
        if (edit.AcrossType is { } across)
        {
            settings.AcrossType = (AcrossType)across;
            // GoLabel's XmlSerializer expects an enum member name, not its integer value.
            layout.SetAttributeValue("AcrossType", settings.AcrossType.ToString());
        }
        if (edit.Shape is { } shape)
        {
            Template.Setup.Layout.Shape = shape;
            layout.SetAttributeValue("Shape", shape);
        }
        if (edit.RightMarginDots is { } right)
        {
            Template.Setup.Layout.RightMargin = right;
            layout.SetAttributeValue("RightMargin", right);
        }
        if (edit.BottomMarginDots is { } bottom)
        {
            Template.Setup.Layout.BottomMargin = bottom;
            layout.SetAttributeValue("BottomMargin", bottom);
        }

        if (layout.Parent == null && layout.HasAttributes)
        {
            setup.Add(layout);
        }

        // Вкладка «Тип бумаги»
        if (edit.LabelType is { } labelType)
        {
            // 0 — этикетка с зазором, 1 — непрерывный носитель, 2 — черная отметка
            Template.Setup.LabelType = labelType;
            SetInt("LabelType", labelType);
        }
        if (edit.FeedMm is { } feed)
        {
            Template.Setup.FeedLength = Template.Setup.MediaLengthFromMm(feed);
            Set("FeedLength", Template.Setup.FeedLength);
        }
        if (edit.BlackMarkMm is { } mark)
        {
            Template.Setup.BlackMark = Template.Setup.MediaLengthFromMm(mark);
            Set("BlackMark", Template.Setup.BlackMark);
        }
        if (edit.BlackMarkPositionMm is { } position)
        {
            Template.Setup.Position = Template.Setup.MediaLengthFromMm(position);
            Set("Position", Template.Setup.Position);
        }
        if (edit.BlackMarkAfter is { } after)
        {
            // Черная отметка за этикеткой — «+», внутри этикетки — «−» (ZSign)
            Template.Setup.ZSign = after ? '+' : '-';
            // XmlSerializer writes char attributes as their numeric UTF-16 code.
            // EzpxReader follows that format (ZSign=43/45), so a literal '-' would
            // make the edited template unreadable on the next open.
            setup.SetAttributeValue("ZSign", (int)Template.Setup.ZSign);
        }
    }

    /// <summary>Удалить объект: из модели и из XML-дерева. Индексы после него сдвигаются.</summary>
    public void RemoveShape(int index)
    {
        if (index < 0 || index >= Template.Label.Shapes.Count)
        {
            return;
        }

        Template.Label.Shapes[index].Element!.Remove();
        Template.Label.Shapes.RemoveAt(index);
    }

    /// <summary>
    /// Добавить объект (П17.4): готовый элемент EzpxShapeFactory ставится в НАЧАЛО списка
    /// qlabel — как QLabel.Add у GoLabel (qlabel.Insert(0, obj)): в задании объекты печатаются
    /// с конца списка, поэтому новый объект печатает последним и лежит верхним слоем, как
    /// только что вставленный в GoLabel. В модель — тем же читателем, что читает файлы GoLabel.
    /// Возвращает индекс нового объекта (всегда 0), индексы остальных сдвигаются на +1.
    /// </summary>
    public int AddShape(XElement element)
    {
        var qlabel = _root.Element("Label")?.Element("qlabel")
            ?? throw new InvalidOperationException("В шаблоне нет Label/qlabel.");
        // XElement.Add/Insert молча КЛОНИРУЮТ элемент, у которого уже есть родитель
        // (LINQ to XML): тогда правки через Element уйдут мимо дерева. Отвязываем —
        // если элемент свежий из фабрики, это no-op.
        if (element.Parent != null)
        {
            element.Remove();
        }
        qlabel.AddFirst(element);
        var shape = EzpxReader.ReadShape(element);
        Template.Label.Shapes.Insert(0, shape);
        return 0;
    }

    /// <summary>
    /// Следующий номер объекта: Id в файлах GoLabel не обязан быть уникальным (статический
    /// счётчик QLabelSDK на сеанс), но новый сдвигаем за максимальный, чтобы ItemLabel
    /// нового объекта не повторял существующие.
    /// </summary>
    public int NextShapeId()
    {
        int max = 0;
        foreach (var shape in Template.Label.Shapes)
        {
            if (shape.Element?.Element("Id") is { } id && int.TryParse(id.Value, out var value))
            {
                max = Math.Max(max, value);
            }
        }
        return max + 1;
    }

    /// <summary>
    /// Рамку нового растрового объекта (WindowText, Image, BarCode) поставить по натуральному
    /// размеру растра — так делает GoLabel при вставке (рамка = замер рисунка). Пишется во все
    /// места, как при правке размера: sibling-элементы Width/Height и сам BoundRect.
    /// Не получилось отрисовать (не тот вид, не Windows) — рамка остаётся оценочной.
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    public void AdjustNewShapeBounds(int index)
    {
        if (index < 0 || index >= Template.Label.Shapes.Count)
        {
            return;
        }
        var shape = Template.Label.Shapes[index];
        (int Width, int Height)? size = shape switch
        {
            EzpxRasterShape raster when shape.TypeName is "WindowText" or "Image"
                => LabelPreview.RenderShapePng(raster, Template.Setup.Dpi) is { } png ? (png.WidthDots, png.HeightDots) : null,
            EzpxBarCode barcode
                => LabelPreview.RenderShapePng(barcode, Template.Setup.Dpi, Template) is { } png ? (png.WidthDots, png.HeightDots) : null,
            EzpxRasterShape r2d when Raster.TwoDBarcode.IsTwoD(r2d.TypeName)
                => LabelPreview.RenderShapePng(r2d, Template.Setup.Dpi, Template) is { } png
                    ? (png.WidthDots, png.HeightDots)
                    : r2d.TypeName == "CodaBlockF"
                        ? Raster.TwoDBarcode.CodaBlockFrameDots(r2d.Element)
                        : (Math.Max(1, (int)r2d.BoundRect.Width), Math.Max(1, (int)r2d.BoundRect.Height)),
            _ => null,
        };
        if (size is not { } bounds)
        {
            return;
        }

        var e = shape.Element!;
        SetChild(e, "BoundRectWidth", (float)bounds.Width);
        SetChild(e, "BoundRectHeight", (float)bounds.Height);
        if (shape is EzpxGraphic graphic)
        {
            var rect = graphic.BoundRect;
            rect.Width = bounds.Width;
            rect.Height = bounds.Height;
            graphic.BoundRect = rect;
            SetBoundRectField(e, "Width", bounds.Width);
            SetBoundRectField(e, "Height", bounds.Height);
        }
    }

    /// <summary>
    /// Сохранить. Форматирование файла — как прочитано; GoLabel читает XmlSerializer'ом,
    /// поэтому отличия в отступах не мешают.
    ///
    /// Символ U+0000 (в настоящих шаблонах он записан как &amp;#x0;) LINQ to XML записывать
    /// не умеет ни символом, ни сущностью. На время записи он заменяется маркером, который
    /// после сериализации возвращается в точный текст GoLabel — &amp;#x0;.
    /// </summary>
    public void Save(Stream stream)
    {
        const string marker = "GGA1C-NULL";
        var restored = new List<(XText Node, string Original)>();

        foreach (var text in _doc.DescendantNodes().OfType<XText>())
        {
            if (text.Value.Contains('\0'))
            {
                restored.Add((text, text.Value));
                text.Value = text.Value.Replace("\0", marker);
            }
        }

        try
        {
            using var buffer = new MemoryStream();
            _doc.Save(buffer);
            ReplaceBytes(buffer, System.Text.Encoding.UTF8.GetBytes(marker), System.Text.Encoding.UTF8.GetBytes("&#x0;"));
            var output = buffer.ToArray();
            stream.Write(output, 0, output.Length);
        }
        finally
        {
            foreach (var (node, original) in restored)
            {
                node.Value = original;
            }
        }
    }

    private static void ReplaceBytes(MemoryStream buffer, byte[] from, byte[] to)
    {
        var data = buffer.ToArray();
        using var output = new MemoryStream(data.Length);
        int start = 0;
        while (true)
        {
            int at = IndexOf(data, from, start);
            if (at < 0)
            {
                output.Write(data, start, data.Length - start);
                break;
            }
            output.Write(data, start, at - start);
            output.Write(to, 0, to.Length);
            start = at + from.Length;
        }
        buffer.SetLength(0);
        buffer.Write(output.ToArray(), 0, (int)output.Length);
        buffer.Position = 0;
    }

    private static int IndexOf(byte[] data, byte[] pattern, int start)
    {
        for (int i = start; i <= data.Length - pattern.Length; i++)
        {
            bool match = true;
            for (int j = 0; j < pattern.Length && match; j++)
            {
                match = data[i + j] == pattern[j];
            }
            if (match)
            {
                return i;
            }
        }
        return -1;
    }
}
