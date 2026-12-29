using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using GGA1C.Sync.Printing;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Volo.Abp;

namespace GGA1C.Sync.Templates;

public partial class PrintTemplateEditorAppService
{
    public async Task<TemplateEditorTwoDDraftDto> OpenTwoDAsync(TemplateEditorBarcodeTargetDto target)
    {
        var (_, _, _, shape) = await LoadTwoDAsync(target);
        return ReadTwoDDraft(shape);
    }

    public async Task<TemplateTwoDPreviewDto> PreviewTwoDEditAsync(TemplateTwoDPreviewInputDto input)
    {
        var (_, editor, _, shape) = await LoadTwoDAsync(input.Target);
        int w0 = Dots(shape.BoundRect.Width), h0 = Dots(shape.BoundRect.Height);
        bool native0 = TwoDBarcode.PrintsNative(shape);
        string?[]? partValues = null;
        try
        {
            ApplyTwoDDraftCore(editor, input.Target.Index, shape, input.Draft, forSave: false, input.PreviewRecord);
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException or FormatException or ArgumentException)
        {
            return new TemplateTwoDPreviewDto(null, Dots(shape.BoundRect.Width), Dots(shape.BoundRect.Height),
                0, 0, TwoDBarcode.PrintsNative(shape), false, ex.Message);
        }

        var data = shape.Data;
        var native = TwoDBarcode.PrintsNative(shape);
        var modeText = shape.TypeName == "HanXin"
            ? "Печать растром Q (Han Xin не имеет нативной команды EZPL)."
            : native
                ? "Печать нативной командой EZPL принтера."
                : "Печать растром Q через модуль кодирования.";

        partValues = new EzplJob(editor.Template, new PrintValues()).PreviewPartValues(shape, input.PreviewRecord);
        w0 = Dots(shape.BoundRect.Width);
        h0 = Dots(shape.BoundRect.Height);
        if (string.IsNullOrEmpty(data))
        {
            return new TemplateTwoDPreviewDto(null, w0, h0, 0, 0, native, false,
                "Введите данные штрихкода.", partValues);
        }

        if (LabelPreview.RenderShapePng(shape, editor.Template.Setup.Dpi, editor.Template, input.PreviewRecord) is { } png)
        {
            var cap = TwoDBarcode.CaptionAlignmentOf(shape);
            string note = native && cap != CaptionType.None
                ? " Подпись под кодом выводит сам принтер в составе нативной команды."
                : !native && cap != CaptionType.None
                    ? " Внимание: в растровом режиме текст подписи не выводится."
                    : "";
            if (shape.TypeName == "QRCode" && !string.IsNullOrEmpty(shape.Element?.Attribute("LogoBase64")?.Value))
                note += " Логотип выводится вместе с кодом растром Q.";
            return new TemplateTwoDPreviewDto(Convert.ToBase64String(png.Png), png.WidthDots, png.HeightDots,
                png.OffsetXDots, png.OffsetYDots, native, true, modeText + note, partValues);
        }

        var w = Dots(shape.BoundRect.Width);
        var h = Dots(shape.BoundRect.Height);
        if (shape.TypeName == "CodaBlockF")
            return new TemplateTwoDPreviewDto(null, w, h, 0, 0, native, true,
                modeText + " Предпросмотр недоступен — код целиком рисует принтер командой B052 (на канве показана рамка размера кода).",
                partValues);
        if (TwoDProperties.HasPrinterVariables(data))
            return new TemplateTwoDPreviewDto(null, w, h, 0, 0, native, true,
                modeText + " Предпросмотр без строки буфера или значений переменных принтера недоступен — они подставятся при печати.",
                partValues);

        return new TemplateTwoDPreviewDto(null, w, h, 0, 0, native, false,
            "Данные не подходят для выбранного типа и настроек: проверьте длину, символы и режим данных. " + modeText, partValues);
    }

    public async Task<TemplateEditorDto> UpdateTwoDAsync(TemplateEditorBarcodeTargetDto target, TemplateEditorTwoDDraftDto draft, string?[]? previewRecord = null)
    {
        var (template, editor, file, shape) = await LoadTwoDAsync(target);
        try
        {
            ApplyTwoDDraftCore(editor, target.Index, shape, draft, forSave: true, previewRecord);
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException or FormatException or ArgumentException)
        {
            throw new UserFriendlyException(ex.Message);
        }

        if (editor.HasXmlChanges)
        {
            AdjustNewShapeBounds(editor, target.Index);
            return await SaveNewVersionAsync(template, editor);
        }
        var unchanged = ToDto(template, editor, file);
        unchanged.Fonts = await ListEditorFontsAsync();
        return unchanged;
    }

    private async Task<(PrintTemplate Template, EzpxEditor Editor, byte[] File, EzpxRasterShape Shape)> LoadTwoDAsync(
        TemplateEditorBarcodeTargetDto target)
    {
        var template = await GetLabelTemplateAsync(target.TemplateId);
        if (!string.Equals(target.ExpectedFileHash, template.Sha256, StringComparison.Ordinal))
            throw new UserFriendlyException("Файл шаблона изменился. Откройте редактор заново.");
        var file = await ReadFileAsync(template);
        var editor = EzpxEditor.Load(new MemoryStream(file));
        var shapes = editor.Template.Label.Shapes;
        if (target.Index < 0 || target.Index >= shapes.Count
            || shapes[target.Index] is not EzpxRasterShape shape || !TwoDBarcode.IsTwoD(shape.TypeName))
            throw new UserFriendlyException("Этот объект не является поддерживаемым 2D-штрихкодом.");
        return (template, editor, file, shape);
    }

    private static void ApplyTwoDDraftCore(EzpxEditor editor, int index, EzpxRasterShape shape, TemplateEditorTwoDDraftDto draft,
        bool forSave, string?[]? previewRecord = null)
    {
        if (draft.Rotation is not (0 or 90 or 180 or 270))
            throw new InvalidOperationException("Поворот должен быть 0, 90, 180 или 270 градусов.");
        if (draft.ItemLabel?.Length > 128)
            throw new InvalidOperationException("Имя объекта не должно превышать 128 знаков.");
        if (forSave && string.IsNullOrWhiteSpace(draft.ItemLabel) && draft.ItemLabel != shape.ItemLabel)
            throw new InvalidOperationException("Имя объекта не должно быть пустым.");

        if (shape.TypeName == "QRCode")
            TwoDProperties.Apply(shape, new Dictionary<string, string>
            {
                ["LogoBase64"] = string.IsNullOrWhiteSpace(draft.LogoBase64) ? "" : draft.LogoBase64,
            });

        IReadOnlyList<BarcodeDataPart> parts;
        if (draft.Parts != null)
        {
            var requested = draft.Parts.Select(p => new BarcodeDataPart(p.Kind, p.Value, p.LinkItemLabel)).ToArray();
            parts = BarcodeDataParts.Validate(editor.Template.Label, shape, requested);
        }
        else
        {
            parts = BarcodeDataParts.Split(draft.Data ?? "");
        }

        string data = BarcodeDataParts.Compose(parts);
        if (data.Length > 4096)
            throw new InvalidOperationException("Длина данных не должна превышать 4096 знаков.");
        if (forSave && string.IsNullOrWhiteSpace(data))
            throw new InvalidOperationException("Введите данные штрихкода.");

        var edit = new EzpxShapeEdit(
            index,
            Data: null,
            ItemLabel: draft.ItemLabel,
            Locked: draft.Locked,
            IsPrint: draft.IsPrint,
            TextProperties: new Dictionary<string, string>
            {
                ["Direction"] = draft.Rotation.ToString(CultureInfo.InvariantCulture),
            },
            TwoDProperties: draft.Properties);

        var rotationSnapshot = RotationSnapshot.Capture(shape, editor.Template, previewRecord);
        editor.Apply([edit], previewData: true, validatePanelPosition: false);

        BarcodeDataParts.WriteXml(shape, parts, data, draft.DateFormat, draft.TimeFormat, draft.UseDisplayedObjectValue);
        TwoDProperties.RefreshBounds(shape, editor.Template.Setup.Dpi);
        rotationSnapshot?.ApplyIfRotated(shape, editor.Template, previewRecord);
    }

    private static TemplateEditorTwoDDraftDto ReadTwoDDraft(EzpxRasterShape shape)
    {
        var props = TwoDProperties.Read(shape);
        var logo = shape.TypeName == "QRCode" ? shape.Element?.Attribute("LogoBase64")?.Value : null;
        var parts = BarcodeDataParts.Read(shape.Element, shape.Data)
            .Select(p => new TemplateBarcodeDataPartDto(p.Kind, p.Value, p.LinkItemLabel)).ToList();
        return new TemplateEditorTwoDDraftDto(shape.Data, props, RotationDegreesOf(shape.Direction),
            shape.ItemLabel, shape.Locked, shape.IsPrint, string.IsNullOrEmpty(logo) ? null : logo,
            parts, shape.DateFormat, shape.TimeFormat, shape.LinkMode == "DisplayData");
    }

    private static int Dots(float value) => Math.Max(1, (int)Math.Ceiling(value));

    private static int RotationDegreesOf(Orientation direction) => direction switch
    {
        Orientation.Angle90 or Orientation.Angle90_Vertical => 90,
        Orientation.Angle180 or Orientation.Angle180_Vertical => 180,
        Orientation.Angle270 or Orientation.Angle270_Vertical => 270,
        _ => 0,
    };
}
