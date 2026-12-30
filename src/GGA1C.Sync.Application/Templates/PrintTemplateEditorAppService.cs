// Веб-редактор наклеек (П12). Рабочая область — по модели GoLabel: канва в мм от физического
// размера, зум слайдером, линейки мм/см/дюймы/пиксели, отрисовка вектором в браузере. Сервер
// отдаёт геометрию и растры объектов тем же кодом, что печать (LabelPreview.RenderShapePng
// поверх RasterShapeBitmaps), поэтому растровые объекты на канве — ровно то, что уйдёт на
// принтер; текст шрифтом принтера и рамки рисует браузер, как предпросмотр самого GoLabel.
//
// Сохранение — новой версией файла: прежний файл в хранилище остаётся, запись шаблона
// переключается на новую ссылку. Так правку можно откатить вручную без механизма версий.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using GGA1C.Sync.Permissions;
using GGA1C.Sync.Fonts;
using GGA1C.Sync.Printing;
using GGA1C.Sync.Printing.GoLabel;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Fonts;
using GGA1C.Sync.Printing.GoLabel.Preview;
using GGA1C.Sync.Printing.GoLabel.Raster;
using GGA1C.Sync.Printing.Profiles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace GGA1C.Sync.Templates;

[RemoteService(IsEnabled = false)]
[Authorize(SyncPermissions.Admin)]
public partial class PrintTemplateEditorAppService : SyncAppService, IPrintTemplateEditorAppService
{
    private readonly IRepository<PrintTemplate, int> _templates;
    private readonly ITemplateFileStore _files;
    private readonly PrinterProfiles _profiles;
    private readonly IFontStore _fonts;
    private readonly FontFamilyCache _familyCache;

    public PrintTemplateEditorAppService(
        IRepository<PrintTemplate, int> templates,
        ITemplateFileStore files, PrinterProfiles profiles, IFontStore fonts, FontFamilyCache familyCache)
    {
        _templates = templates;
        _files = files;
        _profiles = profiles;
        _fonts = fonts;
        _familyCache = familyCache;
    }

    public async Task<TemplateEditorDto> OpenAsync(int templateId)
    {
        var template = await GetLabelTemplateAsync(templateId);
        var file = await ReadFileAsync(template);
        var editor = EzpxEditor.Load(new MemoryStream(file));

        var dto = ToDto(template, editor, file);
        dto.Fonts = await ListEditorFontsAsync();
        return dto;
    }

    public async Task<TemplatePreviewDto> RenderPreviewAsync(TemplateEditorChangesDto input)
    {
        var template = await GetLabelTemplateAsync(input.TemplateId);
        if (input.ExpectedFileHash is { } expected && !string.Equals(expected, template.Sha256, StringComparison.Ordinal))
            throw new UserFriendlyException("Файл шаблона изменился. Откройте редактор заново.");
        var file = await ReadFileAsync(template);
        var editor = EzpxEditor.Load(new MemoryStream(file));
        var rotationSnapshots = CaptureRotationSnapshots(editor, input.Changes, input.PreviewRecord);
        editor.Apply(ToEdits(input.Changes), previewData: true);
        ApplyRotationSnapshots(editor, rotationSnapshots, input.PreviewRecord);

        // Для картинки размер и нативные настройки влияют на пиксели даже без изменений Data.
        var changes = input.Changes.ToLookup(c => c.Index);
        var rasters = new Dictionary<int, string>();
        var vectorPaths = new Dictionary<int, string>();
        var sizes = new Dictionary<int, int[]>();
        var offsets = new Dictionary<int, double[]>();
        var positions = new Dictionary<int, float[]>();
        var textMetrics = new Dictionary<int, float[]>();

        var frames = new Dictionary<int, float>();
        foreach (var (shape, index) in editor.Template.Label.Shapes.Select((s, i) => (s, i)))
        {
            var edited = changes[index].Any(c => shape.TypeName == "BarCode" || c.Data != null || c.TextProperties is { Count: > 0 }
                || c.BarcodeSettings != null || c.BarcodeNarrowDots != null || c.FontScale != null || c.FontHeightPoints != null
                || c.Width != null || c.Height != null || c.TwoDProperties is { Count: > 0 }
                || shape.TypeName == "Image" && c.ImageProperties is { Count: > 0 });
            if (!edited)
            {
                continue;
            }
            positions[index] = [shape.X, shape.Y];

            // П17.10: у «Текста» принтера после правок пересчитывается ширина рамки — тем же
            // замером, что при открытии; растра у векторного текста нет.
            if (shape is EzpxText text && MeasureTextFrameWidthDots(text, editor.Template.Setup.Dpi) is { } dots)
            {
                frames[index] = dots;
            }
            if (shape is EzpxText tmText && OperatingSystem.IsWindows()
                && Printing.GoLabel.Fonts.TextCanvasLayout.Measure(tmText, editor.Template.Setup.Dpi) is { } tm)
            {
                textMetrics[index] = Printing.GoLabel.Fonts.TextCanvasLayout.ToPreviewArray(tm);
            }

            if (LabelPreview.RenderShapePng(shape, editor.Template.Setup.Dpi, editor.Template, input.PreviewRecord) is { } raster)
            {
                // У 1D с подписью текст сглажен: трассировка точечного растра даёт «пиксельные» буквы на канве.
                // Отдаём PNG с супермасштабом в прежних логических размерах/смещениях (мм-геометрия канвы не меняется).
                bool canvasCaption = shape is EzpxBarCode cb && HasCanvasCaption(cb);
                byte[] canvasPng = raster.Png;
                if (canvasCaption && LabelPreview.RenderShapePng(shape, editor.Template.Setup.Dpi, editor.Template,
                        input.PreviewRecord, barcodeRenderScale: -1f, transparentWhite: true) is { } hi)
                    canvasPng = hi.Png;
                var vectorPath = !canvasCaption && IsVectorBarcode(shape) ? VectorPathTrace.FromPng(raster.Png) : null;
                if (vectorPath != null) vectorPaths[index] = vectorPath;
                else rasters[index] = Convert.ToBase64String(canvasPng);
                sizes[index] = [raster.WidthDots, raster.HeightDots];
                offsets[index] = [raster.OffsetXDots, raster.OffsetYDots];
            }
            else if (shape is EzpxBarCode barcode)
            {
                sizes[index] = [Math.Max(1, (int)Math.Ceiling(barcode.BoundRect.Width)),
                    Math.Max(1, (int)Math.Ceiling(barcode.BoundRect.Height))];
            }
            else if (shape is EzpxRasterShape r2dSize && TwoDBarcode.IsTwoD(r2dSize.TypeName))
            {
                sizes[index] = [Math.Max(1, (int)Math.Ceiling(r2dSize.BoundRect.Width)),
                    Math.Max(1, (int)Math.Ceiling(r2dSize.BoundRect.Height))];
            }
        }

        return new TemplatePreviewDto { Rasters = rasters, VectorPaths = vectorPaths, RasterSizes = sizes, RasterOffsets = offsets, TextFrames = frames, Positions = positions, TextMetrics = textMetrics };
    }

    private static Dictionary<int, RotationSnapshot> CaptureRotationSnapshots(EzpxEditor editor,
        IEnumerable<TemplateEditorShapeChangeDto> changes, string?[]? record)
    {
        var result = new Dictionary<int, RotationSnapshot>();
        var indexes = changes.Where(IsRotationEdit).Select(c => c.Index).Distinct();
        foreach (int index in indexes)
        {
            if (index >= 0 && index < editor.Template.Label.Shapes.Count
                && RotationSnapshot.Capture(editor.Template.Label.Shapes[index], editor.Template, record) is { } snap)
            {
                result[index] = snap;
            }
        }
        return result;
    }

    private static void ApplyRotationSnapshots(EzpxEditor editor, Dictionary<int, RotationSnapshot> snapshots, string?[]? record)
    {
        foreach (var (index, snap) in snapshots)
        {
            if (index >= 0 && index < editor.Template.Label.Shapes.Count)
            {
                snap.ApplyIfRotated(editor.Template.Label.Shapes[index], editor.Template, record);
            }
        }
    }

    private static bool IsRotationEdit(TemplateEditorShapeChangeDto c) =>
        c.BarcodeSettings != null
        || c.TextProperties?.ContainsKey("Direction") == true
        || c.TextProperties?.ContainsKey("WindowsDirection") == true;

    public async Task<TemplateEditorDto> SaveAsync(TemplateEditorChangesDto input)
    {
        var template = await GetLabelTemplateAsync(input.TemplateId);
        var file = await ReadFileAsync(template);
        var editor = EzpxEditor.Load(new MemoryStream(file));
        if (input.ExpectedFileHash is { } expected && !string.Equals(expected, template.Sha256, StringComparison.Ordinal))
            throw new UserFriendlyException("Файл шаблона изменился. Откройте редактор заново, чтобы не перезаписать чужие правки.");
        if (input.Setup?.WidthMm > PrintTemplateConsts.MaxPageWidthMm)
        {
            throw new UserFriendlyException($"Ширина страницы не может превышать {PrintTemplateConsts.MaxPageWidthMm} мм.");
        }
        if (input.PageOnly && (input.Changes.Count != 0 || input.ShapeOrder is not null || input.GroupSelection is not null))
            throw new UserFriendlyException("Сохранение страницы не принимает правки объектов.");
        if ((input.ShapeOrder is not null || input.GroupSelection is not null) && input.Changes.Any(c => c.Remove))
            throw new UserFriendlyException("Сохраните слои или группы отдельно от удаления объектов.");
        if (input.Changes.Count == 0 && input.ShapeOrder is null && input.GroupSelection is null && input.Setup is null
            && input.PrinterChanges.Count == 0 && input.BindPrinterModelId is null)
        {
            var unchanged = ToDto(template, editor, file);
            unchanged.Fonts = await ListEditorFontsAsync();
            return unchanged;
        }
        try
        {
            var rotationSnapshots = CaptureRotationSnapshots(editor, input.Changes, input.PreviewRecord);
            editor.Apply(ToEdits(input.Changes), validatePanelPosition: true);
            ApplyRotationSnapshots(editor, rotationSnapshots, input.PreviewRecord);
            if (input.GroupSelection is { } members) editor.ArrangeGroups(members, input.Ungroup);
            if (input.ShapeOrder is { } order) editor.ReorderShapes(order);
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.Xml.XmlException)
        {
            throw new UserFriendlyException(ex.Message);
        }

        // Настройки страницы — до сохранения: размер канвы в ответе пересчитается сам.
        if (input.Setup != null)
        {
            editor.ApplySetup(new EzpxSetupEdit(
                input.Setup.WidthMm,
                input.Setup.HeightMm,
                input.Setup.GapMm,
                input.Setup.LeftMarginDots,
                input.Setup.RightMarginDots,
                input.Setup.TopMarginDots,
                input.Setup.BottomMarginDots,
                input.Setup.HorAcross,
                input.Setup.VerAcross,
                input.Setup.HorGapMm,
                input.Setup.VerGapMm,
                input.Setup.AcrossType,
                input.Setup.Shape,
                input.Setup.LabelType,
                input.Setup.FeedMm,
                input.Setup.BlackMarkMm,
                input.Setup.BlackMarkAfter,
                Copies: input.Setup.Copies,
                BlackMarkPositionMm: input.Setup.BlackMarkPositionMm,
                LabelMode: input.Setup.LabelMode));
        }

        if (input.BindPrinterModelId is { } selection)
            editor.BindMissingPrinterModel(selection);
        var printer = PrinterCatalog.FromTemplateModel(editor.Template.PrinterModel);
        if (input.PrinterChanges.Count != 0)
        {
            if (printer != PrinterCatalog.Zx430i) throw new UserFriendlyException("Настройки пока не реализованы.");
            editor.ApplyPrinterSettings(input.PrinterChanges);
        }
        if (!editor.HasXmlChanges)
        {
            var unchanged = ToDto(template, editor, file);
            unchanged.Fonts = await ListEditorFontsAsync();
            return unchanged;
        }
        if (printer == PrinterCatalog.Zx430i && (input.PageOnly || input.Setup != null
            || input.PrinterChanges.Count != 0 || input.BindPrinterModelId != null))
        {
            var profile = await _profiles.ReadAsync(CurrentTenant.Id, printer);
            editor.ApplyPrinterConnection(profile.Connection);
        }

        var savedDto = await SaveNewVersionAsync(template, editor);
        return savedDto;
    }

    /// <summary>Записать документ редактора новой версией файла шаблона: прежний файл в
    /// хранилище остаётся, запись шаблона переключается на новую ссылку. Общий хвост
    /// правки (SaveAsync) и добавления объекта (AddShapeAsync).</summary>
    private async Task<TemplateEditorDto> SaveNewVersionAsync(PrintTemplate template, EzpxEditor editor)
    {
        using var saved = new MemoryStream();
        editor.Save(saved);
        var content = PrintTemplatesAppService.StripDatabaseCredentials(saved.ToArray());

        string fileRef;
        using (var stream = new MemoryStream(content, writable: false))
        {
            fileRef = await _files.SaveAsync(stream, template.FileName);
        }

        template.FileRef = fileRef;
        template.Size = content.Length;
        template.Sha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(content))
            .ToLowerInvariant();
        await _templates.UpdateAsync(template, autoSave: true);

        // Прежний файл остаётся в хранилище: правку можно откатить вручную, а механизма
        // версий нет (ФАЙЛ отдаст версионирование позже).

        Logger.LogInformation(
            "Шаблон отредактирован: {User} — {TemplateId} «{Name}», новая версия {File}, {Size} байт",
            CurrentUser.UserName, template.Id, template.Name, template.FileName, template.Size);

        var savedDto = ToDto(template, editor, content);
        savedDto.Fonts = await ListEditorFontsAsync();
        return savedDto;
    }

    public async Task<PrintTemplateFileDto> DownloadAsync(int templateId)
    {
        var template = await GetLabelTemplateAsync(templateId);
        var file = await ReadFileAsync(template);
        return new PrintTemplateFileDto
        {
            FileName = template.FileName,
            Content = PrintTemplatesAppService.StripDatabaseCredentials(file),
        };
    }

    /// <summary>
    /// Новый объект кнопкой панели инструментов (П17.4): место — точки от начала подачи,
    /// картинка — с файлом. Рамку растровых (WindowText, Image, BarCode) ставим по
    /// натуральному размеру растра, как GoLabel при вставке. Сохраняем новой версией файла.
    /// </summary>
    public async Task<TemplateEditorDto> AddShapeAsync(TemplateEditorAddShapeDto input)
    {
        var template = await GetLabelTemplateAsync(input.TemplateId);
        if (input.ExpectedFileHash is { } expected && !string.Equals(expected, template.Sha256, StringComparison.Ordinal))
            throw new UserFriendlyException("Файл шаблона изменился. Откройте редактор заново, чтобы не перезаписать чужие правки.");
        var file = await ReadFileAsync(template);
        var editor = EzpxEditor.Load(new MemoryStream(file));
        var (kind, index) = PlaceNewShape(editor, input);
        if (kind is EzpxShapeKind.WindowText or EzpxShapeKind.Image or EzpxShapeKind.BarCode || EzpxShapeKinds.IsTwoDKind(kind))
            AdjustNewShapeBounds(editor, index);

        var dto = await SaveNewVersionAsync(template, editor);
        Logger.LogInformation(
            "Объект добавлен: {User} — шаблон {TemplateId} «{Name}», вид {Kind}, № {Index} @ ({X:0.#}, {Y:0.#}) мм",
            CurrentUser.UserName, template.Id, template.Name, input.Kind, index, input.XMm, input.YMm);
        return dto;
    }

    public async Task<TemplateBarcodePreviewDto> PreviewNewBarcodeAsync(TemplateEditorAddShapeDto input)
    {
        if (input.Kind != "barcode" || input.BarcodeDraft is null)
            throw new UserFriendlyException("Для предпросмотра нужны настройки линейного штрихкода.");
        var template = await GetLabelTemplateAsync(input.TemplateId);
        if (input.ExpectedFileHash is { } expected && !string.Equals(expected, template.Sha256, StringComparison.Ordinal))
            throw new UserFriendlyException("Файл шаблона изменился. Откройте редактор заново.");
        var file = await ReadFileAsync(template);
        var editor = EzpxEditor.Load(new MemoryStream(file));
        var (_, index) = PlaceNewShape(editor, input);
        return PreviewBarcode(editor, (EzpxBarCode)editor.Template.Label.Shapes[index], input.PreviewRecord);
    }

    private static TemplateBarcodePreviewDto PreviewBarcode(EzpxEditor editor, EzpxBarCode barcode, string?[]? record)
    {
        var template = editor.Template;
        var parts = new EzplJob(template, new PrintValues()).PreviewPartValues(barcode, record);
        // Только предпросмотр в окне настроек 1D: целочисленный апскейл растра (-1 = авто), белый фон.
        // Холст и печать используют RenderShapePng со значениями по умолчанию и не меняются.
        var raster = LabelPreview.RenderShapePng(barcode, template.Setup.Dpi, template, record,
            barcodeRenderScale: -1f, transparentWhite: false);
        return new(raster == null ? null : Convert.ToBase64String(raster.Value.Png), parts);
    }

    private static (EzpxShapeKind Kind, int Index) PlaceNewShape(EzpxEditor editor, TemplateEditorAddShapeDto input)
    {
        if (!EzpxShapeKinds.TryParse(input.Kind, out var kind))
            throw new UserFriendlyException("Неизвестный вид объекта: " + input.Kind);
        if (input.BarcodeDraft != null && kind != EzpxShapeKind.BarCode)
            throw new UserFriendlyException("Настройки применяются только к линейному штрихкоду.");
        var barcodeType = BarCodeType.Code39;
        if ((input.BarcodeDraft?.Settings.Symbology ?? input.BarcodeSymbology) is { } symbol && (kind != EzpxShapeKind.BarCode
            || !EzpxBarcodeSymbologies.TryParse(symbol, out barcodeType)))
            throw new UserFriendlyException("Неизвестная символика линейного штрихкода.");

        string? imageBase64 = null;
        if (kind == EzpxShapeKind.Image)
        {
            imageBase64 = ValidateImage(input.FileContentBase64);
        }

        float dpm = editor.Template.Setup.DotsPerMm;
        float x = input.XMm * dpm, y = input.YMm * dpm;
        if (!float.IsFinite(x) || !float.IsFinite(y))
            throw new UserFriendlyException("Некорректная позиция фигуры.");
        var element = EzpxShapeFactory.Create(kind, x, y, editor.NextShapeId(), dpm, imageBase64, input.FileName, barcodeType);
        if (input.WidthMm.HasValue || input.HeightMm.HasValue)
        {
            if (input.WidthMm is not { } width || input.HeightMm is not { } height)
                throw new UserFriendlyException("Для протяжки нужны оба размера фигуры.");
            try
            {
                EzpxShapeFactory.SetDrawnSize(element, kind, width * dpm, height * dpm, input.VerticalLine);
            }
            catch (ArgumentException ex)
            {
                throw new UserFriendlyException(ex.Message);
            }
        }
        int index = editor.AddShape(element);
        if (input.BarcodeDraft is { } draft)
        {
            try
            {
                ApplyBarcodeDraft(editor, index, draft, barcodeType);
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Xml.XmlException)
            {
                throw new UserFriendlyException(ex.Message);
            }
        }
        return (kind, index);
    }

    private static void ApplyBarcodeDraft(EzpxEditor editor, int index, TemplateEditorNewBarcodeDto draft, BarCodeType type,
        TemplateEditorNewBarcodeDto? before = null)
    {
        var barcode = (EzpxBarCode)editor.Template.Label.Shapes[index];
        var element = barcode.Element!;
        var label = editor.Template.Label;
        var parts = draft.Parts?.ToArray();
        bool dataChanged = before == null || (parts != null
            ? !parts.SequenceEqual(before.Parts!) : draft.Data != before.Data);
        if ((dataChanged && parts is { Length: > 64 }) || draft.ItemLabel?.Length > 128 && draft.ItemLabel != before?.ItemLabel)
            throw new InvalidOperationException("Не более 64 частей данных и 128 знаков в имени объекта.");
        if (dataChanged && parts != null)
        {
            for (int i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                if (part?.Value == null || part.Value.Length > 4096 || part.Value.Any(char.IsControl)
                    || part.Kind != 4 && !string.IsNullOrEmpty(part.LinkItemLabel))
                    throw new InvalidOperationException("Недопустимая часть данных штрихкода.");
                bool valid = part.Kind switch
                {
                    1 => true,
                    2 => IsIndex(part.Value, 'C', label.SerialFormat),
                    3 => IsIndex(part.Value, 'V', label.VariableFormat),
                    4 => false,
                    5 => Index(part.Value, 'F') is var field && field >= 0 && (label.DataBaseFormat != "None"
                        ? field <= EzpxLabel.MaxField : field < TestPrintRowDto.Columns.Count),
                    6 => Regex.IsMatch(part.Value, @"\A\^D(?:%[ymd])?(?:[+-](?:[0-9]{4}\.[0-9]{2}|[YMH][0-9]{4}))?\z"),
                    7 => Regex.IsMatch(part.Value, @"\A\^T(?:%[HMS])?(?:[+-][0-9]{3}\.[0-5][0-9])?\z"),
                    _ => false,
                };
                if (part.Kind == 4 && !string.IsNullOrEmpty(part.LinkItemLabel))
                {
                    var sources = label.Shapes.OfType<EzpxGraphic>().Where(g => g != barcode
                        && g.ItemLabel == part.LinkItemLabel && EzpxObjectProperties.CanHaveTextData(g)).Take(2).ToArray();
                    if (sources.Length == 1)
                    {
                        parts[i] = part with { Value = sources[0].Data };
                        valid = true;
                    }
                }
                if (!valid) throw new InvalidOperationException("Некорректный источник данных штрихкода.");
            }
        }
        var data = parts == null ? draft.Data : string.Concat(parts.Select(p => p.Value));
        if (dataChanged)
        {
            if (string.IsNullOrWhiteSpace(data) || data.Length > 4096 || data.Any(char.IsControl))
                throw new InvalidOperationException("Введите от 1 до 4096 допустимых знаков штрихкода.");
            XmlConvert.VerifyXmlChars(data);
        }
        var settings = draft.Settings;
        bool typeChanged = before == null || before.Settings.Symbology != settings.Symbology;
        if ((typeChanged || before!.Settings.Alignment != settings.Alignment)
                && (!Enum.TryParse<CaptionType>(settings.Alignment, out var caption) || !EzpxBarcodeProperties.AllowsCaption(caption, type))
            || (typeChanged || before!.Settings.BuiltinFont != settings.BuiltinFont)
                && !settings.BuiltinFont && !EzpxBarcodeProperties.HasFontMode(type))
            throw new InvalidOperationException("Выравнивание или шрифт недоступны для выбранной символики.");
        var (height, narrow, wide) = (draft.HeightDots, draft.NarrowDots, draft.WideDots);
        if (EzpxBarcodeDimensions.IsPostal(type) && typeChanged)
        {
            (height, narrow) = EzpxBarcodeDimensions.PostalSize(editor.Template.Setup.Dpi);
            wide = narrow;
        }
        bool nameChanged = draft.ItemLabel != before?.ItemLabel;
        if (before != null && nameChanged && string.IsNullOrWhiteSpace(draft.ItemLabel))
            throw new InvalidOperationException("Имя объекта не должно быть пустым.");
        bool rename = nameChanged && !string.IsNullOrWhiteSpace(draft.ItemLabel);
        editor.Apply([new EzpxShapeEdit(index, Width: wide, Height: height, Locked: draft.Locked, IsPrint: draft.IsPrint,
            ItemLabel: rename ? draft.ItemLabel!.Trim() : null,
            BarcodeNarrowDots: narrow, BarcodeSettings: ToBarcodeSettings(settings))]);

        if (draft.DateFormat != before?.DateFormat)
        {
            if (draft.DateFormat is { } date && !Regex.IsMatch(date, @"\Ay[24][ ./-]m[en12][ ./-]dd\z"))
                throw new InvalidOperationException("Некорректный формат даты.");
            element.SetElementValue("DateFormat", barcode.DateFormat = draft.DateFormat);
        }
        if (draft.TimeFormat != before?.TimeFormat)
        {
            if (draft.TimeFormat is { } time && !Regex.IsMatch(time, @"\A(?:\+h|h)[.:]m[.:]s\+?\z"))
                throw new InvalidOperationException("Некорректный формат времени.");
            element.SetElementValue("TimeFormat", barcode.TimeFormat = draft.TimeFormat);
        }
        if (dataChanged)
        {
            element.SetElementValue("Data", barcode.Data = data);
            element.SetElementValue("DispData", data);
            if (parts != null)
            {
                var items = element.Element("ItemInfoList");
                if (items == null) element.Add(items = new XElement("ItemInfoList"));
                barcode.ItemInfoCount = parts.Length;
                items.ReplaceNodes(parts.Select(p => new XElement("Item",
                    new XElement("ItemSymbol", p.Kind), new XElement("ItemData", p.Value),
                    p.LinkItemLabel == null ? null : new XElement("LinkItemLabel", p.LinkItemLabel))));
            }
        }
        if (parts != null && (dataChanged || draft.UseDisplayedObjectValue != before?.UseDisplayedObjectValue))
        {
            var linkMode = draft.UseDisplayedObjectValue && parts.Any(p => p.Kind == 4) ? "DisplayData" : "OriginalData";
            if (barcode.LinkMode != linkMode)
                element.SetElementValue("LinkMode", barcode.LinkMode = linkMode);
        }

        static int Index(string value, char kind) => value.Length == 4 && value[0] == '^' && value[1] == kind
            && char.IsAsciiDigit(value[2]) && char.IsAsciiDigit(value[3]) ? (value[2] - '0') * 10 + value[3] - '0' : -1;
        static bool IsIndex(string value, char kind, string?[] formats) => Index(value, kind) is var i
            && i >= 0 && i < formats.Length && !string.IsNullOrWhiteSpace(formats[i]);
    }

    [SupportedOSPlatform("windows")]
    private static void AdjustNewShapeBounds(EzpxEditor editor, int index) => editor.AdjustNewShapeBounds(index);

    /// <summary>Картинка объекта: base64, до 3 МБ, читается GDI+ (PNG/JPG/BMP). В base64
    /// шаблона попадает содержимое файла, как хранит GoLabel (BitmapCmd).</summary>
    private static string ValidateImage(string? base64)
    {
        if (string.IsNullOrWhiteSpace(base64))
        {
            throw new UserFriendlyException("Не выбран файл картинки.");
        }
        const int maxBytes = 3 * 1024 * 1024;
        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(base64);
        }
        catch (FormatException)
        {
            throw new UserFriendlyException("Картинка передана не в base64.");
        }
        if (bytes.Length == 0 || bytes.Length > maxBytes)
        {
            throw new UserFriendlyException($"Картинка пустая или больше {maxBytes / 1024 / 1024} МБ.");
        }
        try
        {
            using var stream = new MemoryStream(bytes, writable: false);
            using var bitmap = new System.Drawing.Bitmap(stream);
            if (bitmap.Width < 1 || bitmap.Height < 1)
            {
                throw new UserFriendlyException("Картинка нулевого размера.");
            }
        }
        catch (ArgumentException ex)
        {
            throw new UserFriendlyException("Файл не читается как картинка (PNG/JPG/BMP): " + ex.Message);
        }
        catch (System.Runtime.InteropServices.ExternalException ex)
        {
            throw new UserFriendlyException("Файл не читается как картинка (PNG/JPG/BMP): " + ex.Message);
        }
        return base64;
    }

    // ── Внутреннее ────────────────────────────────────────────────────────────

    private async Task<PrintTemplate> GetLabelTemplateAsync(int id)
    {
        var template = await _templates.GetAsync(id);

        if (template.Kind == PrintTemplateKind.Pdf)
        {
            throw new UserFriendlyException("PDF в редакторе наклеек не открывается.");
        }

        return template;
    }

    private async Task<byte[]> ReadFileAsync(PrintTemplate template)
    {
        await using var stream = await _files.OpenAsync(template.FileRef);
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory);
        return memory.ToArray();
    }

    private async Task<(EzpxEditor Editor, byte[] File)> LoadEditableAsync(int templateId)
    {
        var template = await GetLabelTemplateAsync(templateId);
        var file = await ReadFileAsync(template);
        return (EzpxEditor.Load(new MemoryStream(file)), file);
    }

    /// <summary>
    /// Шрифты хранилища для @font-face канвы (П17). Одно семейство — один файл: у системных
    /// шрифтов полужирное и курсивное начертания лежат отдельными файлами с тем же семейством,
    /// для @font-face хватает основного (кратчайшего) имени — недостающее начертание браузер
    /// сымитирует.
    /// </summary>
    private async Task<List<EditorFontDto>> ListEditorFontsAsync()
    {
        var chosen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in await _fonts.ListAsync())
        {
            var family = await _familyCache.GetFamilyAsync(_fonts, entry);
            if (family == null)
            {
                continue;
            }
            if (!chosen.TryGetValue(family, out var current) || entry.FileName.Length < current.Length)
            {
                chosen[family] = entry.FileName;
            }
        }
        return chosen.OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
            .Select(kv => new EditorFontDto(kv.Key, kv.Value))
            .ToList();
    }

    /// <summary>
    /// Ширина самой длинной строки текста в точках — тем же замером, что печать (БАГ-3):
    /// TrueType — шрифт из FontCmd, встроенный — экранный образ IBfonts. Не замерили
    /// (шрифта нет в Windows и т.п.) — null, канва рисует рамку по грубой оценке.
    /// </summary>
    [SupportedOSPlatform("windows")]
    private static float? MeasureTextFrameWidthDots(EzpxText text, float dpi)
    {
        try
        {
            var lines = (text.Data ?? "").Replace("\r\n", "\n").Split('\n');
            float widest = 0;
            if (text.FontType == FontSource.TrueType_Font)
            {
                float em = (float)Math.Round(dpi / 72f * text.FontHeight, 0);
                float emWidth = (float)Math.Round(dpi / 72f * text.FontWidth, 0);
                var style = (text.Bold ? System.Drawing.FontStyle.Bold : 0)
                    | (text.Italic ? System.Drawing.FontStyle.Italic : 0);
                foreach (var line in lines)
                {
                    widest = Math.Max(widest, Printing.GoLabel.Fonts.PrinterTextWidth.Measure(
                        text.FontFamily, style, em, em > 0 ? emWidth / em : 1f, text.TextSpace, line));
                }
            }
            else if (text.FontType == FontSource.BuiltIn_Bitmap_Font)
            {
                var (family, pixels) = BuiltInScreenFonts.ScreenFont(text.FontId, dpi);
                foreach (var line in lines)
                {
                    widest = Math.Max(widest, Printing.GoLabel.Fonts.PrinterTextWidth.Measure(
                        family, System.Drawing.FontStyle.Regular, pixels, (int)text.FontWidth, text.TextSpace, line));
                }
            }
            else
            {
                return null;
            }
            return widest > 0 ? widest : null;
        }
        catch (NotSupportedException)
        {
            return null;
        }
    }

    private TemplateEditorDto ToDto(PrintTemplate template, EzpxEditor editor, byte[] file)
    {
        var parsed = editor.Template;
        var dpi = parsed.Setup.Dpi;

        var roots = editor.RootGroupIds();
        var shapes = parsed.Label.Shapes.Select((s, index) =>
        {
            var dto = new TemplateEditorShapeDto
            {
                Index = index,
                RootGroupId = roots[index],
                TypeName = s.TypeName,
                KindCaption = KindCaption(s),
                ItemLabel = s.ItemLabel,
                Locked = s.Locked,
                AllowsNegativePosition = EzpxObjectProperties.AllowsNegativePosition(s),
                ShowsData = EzpxObjectProperties.CanHaveTextData(s),
                HasLinkedData = s is EzpxGraphic source && EzpxObjectProperties.HasLinkedData(source),
                LinkedDisplayData = (string?)s.Element?.Element("DispData"),
                X = s.X,
                Y = s.Y,
                Width = SizeOf(s).Width,
                Height = SizeOf(s).Height,
                BarcodeSymbology = (s as EzpxBarCode)?.Symbology.ToString(),
                BarcodeNarrowDots = (s as EzpxBarCode)?.Narrow,
                BarcodeDimensionsEditable = s is EzpxBarCode code && EzpxBarcodeDimensions.CanEdit(code),
                ResizeMode = ResizeModeOf(s),
                Data = s is EzpxGraphic g ? g.Data : "",
                IsPrint = s.IsPrint,
                FontHeightPoints = s is EzpxText text ? text.FontHeight
                    : EzpxTextProperties.IsWindowsText(s.TypeName) ? EzpxTextProperties.WindowsFontSizePoints(s) : 1f,
                FontFamily = s switch
                {
                    EzpxText { FontType: FontSource.TrueType_Font } ttf => ttf.FontFamily,
                    _ when EzpxTextProperties.IsWindowsText(s.TypeName) => EzpxTextProperties.WindowsFontFamily(s),
                    _ => "",
                },
                PrinterFontType = s is EzpxText font ? EzpxTextProperties.PrinterFontType(font) : null,
                FontIsTrueType = s is EzpxText tt && tt.FontType == FontSource.TrueType_Font,
                FontIsBuiltIn = s is EzpxText bi && bi.FontType == FontSource.BuiltIn_Bitmap_Font,
                TextAlign = s is EzpxText ta ? ta.TextAlign.ToString()
                    : EzpxTextProperties.IsWindowsText(s.TypeName) && s.Alignment is TextAlignment.Center or TextAlignment.Right
                        ? s.Alignment.ToString() : s is EzpxText || EzpxTextProperties.IsWindowsText(s.TypeName) ? "Left" : "",
                Bold = s is EzpxText tb ? tb.Bold : EzpxTextProperties.IsWindowsText(s.TypeName) && EzpxTextProperties.WindowsFontStyleFlags(s).Bold,
                Italic = s is EzpxText ti ? ti.Italic : EzpxTextProperties.IsWindowsText(s.TypeName) && EzpxTextProperties.WindowsFontStyleFlags(s).Italic,
                Underline = s is EzpxText tu ? tu.Underline : EzpxTextProperties.IsWindowsText(s.TypeName) && EzpxTextProperties.WindowsFontStyleFlags(s).Underline,
                RotationDegrees = s.Direction switch
                {
                    Orientation.Angle90 or Orientation.Angle90_Vertical => 90,
                    Orientation.Angle180 or Orientation.Angle180_Vertical => 180,
                    Orientation.Angle270 or Orientation.Angle270_Vertical => 270,
                    _ => 0,
                },
                FontWidth = s is EzpxText fw ? fw.FontWidth : 1f,
                FontWidthRatio = s.TypeName == "WindowText"
                    ? Attr(s, "FontWidth", 1000f) / Math.Max(1f, Attr(s, "FontHeight", 1000f))
                    : null,
                DirectionEditable = EzpxTextProperties.SupportsRotation(s),
                WindowsDirection = EzpxTextProperties.IsWindowsText(s.TypeName) ? s.Direction.ToString() : null,
                WindowsAngle = s.TypeName == "WindowText"
                    ? float.TryParse((string?)s.Element?.Element("Angle"), CultureInfo.InvariantCulture, out var angle)
                      && float.IsFinite(angle) ? angle : 0f
                    : null,
                BoxAlignment = EzpxTextProperties.IsTextBox(s) ? s.Alignment.ToString() : null,
                WindowsSpaceCropping = s.TypeName is "WindowText" or "GdiWindowTextBox"
                    ? EzpxTextProperties.ReadBool(s, "bSpaceCropping") : null,
                BoundingAlignment = s.TypeName == "GdiWindowTextBox"
                    ? (string?)s.Element?.Attribute("BoundingAlignment") ?? "Top" : "",
                AutoFontResize = s.TypeName == "GdiWindowTextBox"
                    ? EzpxTextProperties.ReadBool(s, "AutoFontResize")
                    : null,
                IsCheckDigit = s is EzpxText cd && cd.IsCheckDigit,
                IsInverse = EzpxTextProperties.IsInverse(s),
                IsUTF8 = s is EzpxText utf && utf.IsUTF8,
                UsePrinterClock = s is EzpxText clk && clk.UsePrinterClock,
                RemoveEmpty = s is EzpxGraphic g0 && g0.RemovePreZeroAndEmpty,
            };

            if (EzpxTextProperties.IsWindowsText(s.TypeName) && s is EzpxGraphic windowsText)
            {
                var format = EzpxWindowsTextFormat.Read(windowsText);
                dto.WindowsFormat = new(format.Type, format.P1, format.P2, format.P3, format.P4);
            }

            // П17: у встроенного шрифта принтера FontHeight — множитель экранного растра
            // (IBfonts), поэтому канве отдаём высоту растра слота и её семейство.
            if (dto.FontIsBuiltIn && s is EzpxText builtIn)
            {
                var (family, pixels) = BuiltInScreenFonts.ScreenFont(builtIn.FontId, dpi);
                dto.BuiltInFontPixels = pixels;
                dto.FontFamily = family;
            }

            // П17: рамка текста по фактической ширине строки — тем же замером, что печать.
            if (s is EzpxText measureText)
            {
                dto.TextFrameWidthDots = MeasureTextFrameWidthDots(measureText, dpi);
                // П17.6: межстрочный шаг блока на единицу кегля — тем же замером, что печать
                // (LineAdvance); канва рисует шаг строк и ступени масштаба по нему.
                dto.LineAdvancePerFontUnitDots = PrinterTextMetrics.LineAdvancePerFontUnitDots(measureText, dpi);
                if (OperatingSystem.IsWindows()
                    && Printing.GoLabel.Fonts.TextCanvasLayout.Measure(measureText, dpi) is { } cm)
                {
                    dto.TextEmDots = cm.Em;
                    dto.TextBaselineDots = cm.Baseline0;
                    dto.TextLineStepDots = cm.LineStep;
                    dto.TextScaleX = cm.ScaleX;
                    dto.TextScaleY = cm.ScaleY;
                }
            }

            dto.FigureProperties = EzpxFigureProperties.Read(s);
            if (s is EzpxRasterShape { TypeName: "TableForm", Element: { } table })
            {
                dto.TableManualRows = EzpxTable.ManualOffsets(table, true);
                dto.TableManualColumns = EzpxTable.ManualOffsets(table, false);
            }
            dto.ImageProperties = EzpxImageProperties.Read(s);
            if (s is EzpxRasterShape r2dProps && TwoDBarcode.IsTwoD(r2dProps.TypeName))
            {
                dto.TwoDProperties = TwoDProperties.Read(r2dProps);
                dto.RasterWidthDots = Math.Max(1, (int)Math.Ceiling(r2dProps.BoundRect.Width));
                dto.RasterHeightDots = Math.Max(1, (int)Math.Ceiling(r2dProps.BoundRect.Height));
            }
            if (dto.ImageProperties.Count != 0) dto.ImageFromDevice = EzpxImageProperties.IsDeviceImage(s);
            if (s is EzpxLine line) dto.LineOrientation = line.LineShape.ToString();
            if (s is EzpxRectangle rect)
            {
                dto.RectangleHStrokeDots = rect.HStroke;
                dto.RectangleVStrokeDots = rect.VStroke;
            }
            else if (s is EzpxRasterShape { TypeName: "Ellipse" } ellipse)
            {
                var paint = LabelPreview.ReadEllipsePaint(ellipse);
                dto.EllipsePaint = new TemplateEditorEllipsePaintDto
                {
                    StrokeDots = paint.StrokeDots,
                    DrawStroke = paint.DrawStroke,
                    DashPattern = paint.Dashes,
                    HatchPngBase64 = paint.HatchPng is { } tile ? Convert.ToBase64String(tile) : null,
                };
            }

            // Для пустых или неподдержанных кодов используем рамку из EZPX, не Width полосы.
            if (s is EzpxBarCode barcode)
            {
                dto.BarcodeSettings = ReadBarcodeSettings(barcode);
                dto.RasterWidthDots = Math.Max(1, (int)Math.Ceiling(barcode.BoundRect.Width));
                dto.RasterHeightDots = Math.Max(1, (int)Math.Ceiling(barcode.BoundRect.Height));
            }
            if (LabelPreview.RenderShapePng(s, dpi, parsed) is { } raster)
            {
                bool canvasCaption = s is EzpxBarCode cb && HasCanvasCaption(cb);
                byte[] canvasPng = raster.Png;
                if (canvasCaption && LabelPreview.RenderShapePng(s, dpi, parsed,
                        barcodeRenderScale: -1f, transparentWhite: true) is { } hi)
                    canvasPng = hi.Png;
                var vectorPath = !canvasCaption && IsVectorBarcode(s) ? VectorPathTrace.FromPng(raster.Png) : null;
                dto.VectorPath = vectorPath;
                dto.IsRaster = vectorPath == null;
                dto.RasterPngBase64 = vectorPath == null ? Convert.ToBase64String(canvasPng) : null;
                dto.RasterWidthDots = raster.WidthDots;
                dto.RasterHeightDots = raster.HeightDots;
                dto.RasterOffsetXDots = raster.OffsetXDots;
                dto.RasterOffsetYDots = raster.OffsetYDots;
                dto.ImageSourceWidth = raster.SourceSize.Width;
                dto.ImageSourceHeight = raster.SourceSize.Height;
            }

            return dto;
        }).ToList();

        string ezplText;
        bool ezplOk;
        try
        {
            using var stream = new MemoryStream(file, writable: false);
            byte[] bytes = new GoLabelDriver(new MarkerRasterRenderer()).Build(
                stream, new PrintValues { SerialDefaultsFromTemplate = true });
            ezplText = Encoding.UTF8.GetString(bytes);
            ezplOk = true;
        }
        catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException
            or FormatException or ArgumentException or UserFriendlyException)
        {
            ezplText = "Задание не собралось — это и есть отладка П5:\n" + ex.Message;
            ezplOk = false;
        }

        return new TemplateEditorDto
        {
            TemplateId = template.Id,
            Name = template.Name,
            PrinterModel = parsed.PrinterModel,
            EmbeddedLan = editor.EmbeddedLan is { } lan ? new(lan.IPv4, lan.Port) : null,
            PrinterSettings = EzpxPrinterSettings.TemplateValues(parsed.Setup),
            FileHash = template.Sha256,
            WidthMm = parsed.Setup.LabelWidth,
            HeightMm = parsed.Setup.MediaLengthToMm(parsed.Setup.LabelLength),
            DotsPerMm = parsed.Setup.DotsPerMm,
            MaxObjectXDots = EzpxObjectProperties.PositionMaximum(parsed.Setup, horizontal: true),
            MaxObjectYDots = EzpxObjectProperties.PositionMaximum(parsed.Setup, horizontal: false),
            MaxFigureWidthDots = EzpxFigureProperties.SizeMaximum(parsed.Setup, horizontal: true),
            MaxFigureHeightDots = EzpxFigureProperties.SizeMaximum(parsed.Setup, horizontal: false),
            Dpi = dpi,
            Setup = ToSetupDto(parsed.Setup),
            Shapes = shapes,
            Counters = Indexed(parsed.Label.SerialFormat, "C"),
            Variables = Indexed(parsed.Label.VariableFormat, "V"),
            HasRecordSource = parsed.Label.DataBaseFormat != "None",
            EzplText = ezplText,
            EzplOk = ezplOk,
            FileName = template.FileName,
            Size = template.Size,
        };
    }

    private static TemplateSetupDto ToSetupDto(EzpxSetup s) => new()
    {
        WidthMm = s.LabelWidth,
        HeightMm = s.MediaLengthToMm(s.LabelLength),
        GapMm = s.MediaLengthToMm(s.GapLength),
        DotsPerMm = s.PageSetupDotsPerMm,
        LeftMarginDots = s.LeftMargin,
        RightMarginDots = s.Layout.RightMargin,
        TopMarginDots = s.TopMargin,
        BottomMarginDots = s.Layout.BottomMargin,
        LabelMode = s.Layout.LabelMode,
        HorAcross = s.Layout.PageHorAcross,
        VerAcross = s.Layout.PageVerAcross,
        HorGapMm = s.Layout.PageHorGap,
        VerGapMm = s.Layout.PageVerGap,
        AcrossType = (int)s.Layout.AcrossType,
        Shape = s.Layout.Shape,
        LabelType = s.LabelType,
        FeedMm = s.MediaLengthToMm(s.FeedLength),
        BlackMarkMm = s.MediaLengthToMm(s.BlackMark),
        BlackMarkPositionMm = s.MediaLengthToMm(s.Position),
        BlackMarkAfter = s.ZSign != '-',
        Speed = s.Speed,
        Darkness = s.Darkness,
        Copies = s.Copy,
        DirectThermal = s.PrintMode == 0,
    };

    private static EzpxShapeEdit[] ToEdits(List<TemplateEditorShapeChangeDto> changes)
    {
        // Удаление — первым: индексы правок даны в исходном списке, после удаления они
        // сдвигаются.
        var ordered = changes.OrderByDescending(c => c.Remove).ThenBy(c => c.Index).ToList();

        return ordered.Select(c => new EzpxShapeEdit(
            c.Index, c.X, c.Y, c.Width, c.Height, c.Data, c.Remove, c.FontScale,
            c.TextAlign, c.Bold, c.Italic, c.Underline, c.FontFamily, c.FontHeightPoints,
            c.ItemLabel, c.Locked, c.IsPrint, c.FigureProperties, c.ImageProperties,
            c.TextProperties, c.BarcodeNarrowDots, c.BarcodeSettings is { } b ? ToBarcodeSettings(b) : null,
            c.TwoDProperties)).ToArray();
    }

    private static EzpxBarcodeSettings ToBarcodeSettings(TemplateEditorBarcodeSettingsDto b) => new(
        b.Rotation, b.Alignment, b.BuiltinFont, b.OffsetDots, b.FontFamily, b.FontPoints, b.FontStyle, b.Symbology,
        b.Subset, b.CheckDigit, b.BearerStyle, b.BearerWidth, b.QuietZone, b.CustomGuardBar, b.GuardHeight,
        b.BuiltinFontSize, b.IsbtAutoChecksum, b.BoxThickness, b.CenterOnPrint, b.RemoveSerialPadding);

    private static bool IsVectorBarcode(EzpxShape shape) =>
        shape is EzpxBarCode || shape is EzpxRasterShape r && TwoDBarcode.IsTwoD(r.TypeName);

    // Тот же критерий наличия подписи, что в BarcodeRaster.Render (для почтовых сверху подпись сдвигается).
    private static bool HasCanvasCaption(EzpxBarCode b)
    {
        var alignment = b.CaptionAlignment;
        if (b.Symbology is BarCodeType.PostNet or BarCodeType.Planet
            && alignment is CaptionType.TopAndLeft or CaptionType.TopAndCenter or CaptionType.TopAndRight or CaptionType.TopAndJustify)
            alignment -= 1;
        return alignment != CaptionType.None && b.Symbology != BarCodeType.FIM;
    }

    /// <summary>Блок текста с фиксированной высотой строки: GoLabel сам не растягивает ^V-блок
    /// (ToolPointer.ResizeObjectProcedure пропускает GetVariableBlockInfo_From_Data). Квадратики
    /// на канве остаются, но жест не тянет объект («fixed»).</summary>
    private static bool IsFixedText(EzpxText text) =>
        text.UseBlock || (text.Data?.Contains("^V", StringComparison.Ordinal) ?? false);

    private static string ResizeModeOf(EzpxShape shape) => shape switch
    {
        EzpxText text => IsFixedText(text) ? "fixed" : "text",
        EzpxBarCode barcode => EzpxBarcodeDimensions.CanEdit(barcode) && !EzpxBarcodeDimensions.IsPostal(barcode.Symbology) ? "uniform" : "none",
        EzpxRectangle => "free",
        EzpxLine { LineShape: LineShape.HLine } => "line-x",
        EzpxLine { LineShape: LineShape.VLine } => "line-y",
        EzpxLine { LineShape: LineShape.FillRect } => "free",
        EzpxRasterShape { TypeName: "Ellipse" or "RoundRect" or "VarShape" or "TableForm" } => "free",
        EzpxRasterShape { TypeName: "Image" } image => EzpxImageProperties.IsDeviceImage(image) ? "none"
            : EzpxImageProperties.KeepsRatio(image.Element) ? "uniform" : "free",
        EzpxRasterShape { TypeName: "WindowText" or "WindowTextBox" or "GdiWindowTextBox" } => "uniform",
        EzpxRasterShape r2d when TwoDBarcode.IsTwoD(r2d.TypeName) => r2d.TypeName == "MaxiCode" ? "fixed" : "uniform",
        _ => "none",
    };

    private static (float? Width, float? Height) SizeOf(EzpxShape s) => s switch
    {
        EzpxRasterShape { IsGraphic: false } r => (r.Width, r.Height),
        EzpxRasterShape r => (r.BoundRect.Width, r.BoundRect.Height),
        EzpxBarCode b => (b.Width, b.Height),
        EzpxRectangle rect => (rect.Width, rect.Height),
        EzpxLine line => (line.Width, line.Height),
        _ => (null, null),
    };

    /// <summary>Числовой атрибут фигуры с запасным значением (у растровых текстов шрифтовые
    /// поля живут атрибутами элемента, модель их не хранит).</summary>
    private static float Attr(EzpxShape s, string name, float fallback) =>
        float.TryParse(s.Element?.Attribute(name)?.Value, System.Globalization.CultureInfo.InvariantCulture, out var value)
            && float.IsFinite(value) ? value : fallback;

    private static string KindCaption(EzpxShape s) => s switch
    {
        EzpxText => "Текст (шрифт принтера)",
        EzpxBarCode b when b.IsRaster => "Штрихкод (картинка)",
        EzpxBarCode => "Штрихкод (команда)",
        EzpxRectangle => "Рамка",
        EzpxLine { LineShape: LineShape.FillRect } => "Закрашенный прямоугольник",
        EzpxLine => "Линия",
        EzpxRasterShape { TypeName: "Ellipse" } => "Эллипс",
        EzpxRasterShape { TypeName: "TableForm" } => "Таблица",
        EzpxRasterShape { TypeName: "VarShape" } polygon => EzpxPolygon.Types.GetValueOrDefault(
            (string?)polygon.Element?.Element("ShapeType") ?? "Diamond", "Фигура"),
        EzpxRasterShape { TypeName: "RoundRect" } => "Закругленный прямоугольник",
        EzpxRasterShape r when r.TypeName == "Image" => "Картинка",
        EzpxRasterShape { TypeName: "GdiWindowTextBox" } => "Текстовое поле Windows",
        EzpxRasterShape { TypeName: "WindowTextBox" } => "Текст Windows с переносом строк",
        EzpxRasterShape { TypeName: "QRCode" } => "QR-код",
        EzpxRasterShape { TypeName: "DataMatrix" } => "Data Matrix",
        EzpxRasterShape { TypeName: "Aztec" } => "Aztec",
        EzpxRasterShape { TypeName: "Pdf417" } => "PDF417",
        EzpxRasterShape { TypeName: "MicroPdf417" } => "Micro PDF417",
        EzpxRasterShape { TypeName: "CodaBlockF" } => "CODABLOCK F",
        EzpxRasterShape { TypeName: "DotCode" } => "DotCode",
        EzpxRasterShape { TypeName: "HanXin" } => "Han Xin",
        EzpxRasterShape { TypeName: "MaxiCode" } => "MaxiCode",
        EzpxRasterShape { TypeName: "GS1DataBar" } => "GS1 DataBar",
        EzpxRasterShape { TypeName: "GS1Composite" } => "GS1 Composite",
        EzpxRasterShape => "Текст (Windows)",
        _ => "Прочее",
    };

    private static List<string> Indexed(string?[] formats, string prefix)
    {
        var result = new List<string>();
        for (int i = 0; i < formats.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(formats[i]))
            {
                result.Add($"{prefix}{i:D2}: {formats[i]}");
            }
        }
        return result;
    }
}

/// <summary>
/// Рендерер для отладочного текста задания: вместо двоичного Q-блока пишет одну строку-метку,
/// чтобы весь EZPL читался как текст. Задание с ним не печатается — только для показа.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class MarkerRasterRenderer : IRasterRenderer
{
    public void Render(RasterRequest request, EzplWriter output)
    {
        string data = request.Shape is EzpxGraphic graphic
            ? request.Job.FillPrintingData(graphic, bformat: false)
            : "";
        output.WriteLine(
            $"Q; {request.Shape.TypeName}; @x={request.OffsetX + request.Shape.X:0},y={request.OffsetY + request.Shape.Y:0}; данные: {data}");
    }
}
