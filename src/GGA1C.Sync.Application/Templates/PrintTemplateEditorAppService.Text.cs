using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using GGA1C.Sync.Printing;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Volo.Abp;

namespace GGA1C.Sync.Templates;

public partial class PrintTemplateEditorAppService
{
    public async Task<TemplateEditorTextDraftDto> OpenTextAsync(TemplateEditorBarcodeTargetDto target)
    {
        var (_, editor, _, shape) = await LoadTextAsync(target);
        return ReadTextDraft(shape, editor.Template.Setup.Dpi);
    }

    public async Task<TemplateTextPreviewDto> PreviewTextEditAsync(TemplateTextPreviewInputDto input)
    {
        var (_, editor, _, shape) = await LoadTextAsync(input.Target);
        float dpi = editor.Template.Setup.Dpi;
        string?[]? partValues;
        try
        {
            ApplyTextDraftCore(editor, shape, input.Draft, forSave: false, input.PreviewRecord);
            partValues = new EzplJob(editor.Template, new PrintValues()).PreviewPartValues(shape, input.PreviewRecord);
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException or FormatException or ArgumentException or IndexOutOfRangeException)
        {
            return new TemplateTextPreviewDto(null, false, ex.Message);
        }

        if (string.IsNullOrEmpty(shape.Data))
            return new TemplateTextPreviewDto(null, false, "Введите текст.", partValues);

        string? resolved;
        try
        {
            resolved = new EzplJob(editor.Template, new PrintValues()).PreviewComposedBarcode(shape, input.PreviewRecord);
        }
        catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException or FormatException or ArgumentException or OverflowException or System.Xml.XmlException)
        {
            return new TemplateTextPreviewDto(null, false, ex.Message, partValues);
        }

        try
        {
            if (LabelPreview.RenderShapePng(shape, dpi, editor.Template, input.PreviewRecord, resolvedData: resolved, includePrinterText: true) is { } png)
                return new TemplateTextPreviewDto(Convert.ToBase64String(png.Png), true, "", partValues);
        }
        catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException or FormatException or ArgumentException or OverflowException)
        {
            return new TemplateTextPreviewDto(null, false, ex.Message, partValues);
        }

        return new TemplateTextPreviewDto(null, true, "Предпросмотр текста недоступен для этих параметров.", partValues);
    }

    public async Task<TemplateEditorDto> UpdateTextAsync(TemplateEditorBarcodeTargetDto target, TemplateEditorTextDraftDto draft, string?[]? previewRecord = null)
    {
        var (template, editor, file, shape) = await LoadTextAsync(target);
        try
        {
            ApplyTextDraftCore(editor, shape, draft, forSave: true, previewRecord);
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException or FormatException or ArgumentException)
        {
            throw new UserFriendlyException(ex.Message);
        }

        if (editor.HasXmlChanges)
            return await SaveNewVersionAsync(template, editor);

        var unchanged = ToDto(template, editor, file);
        unchanged.Fonts = await ListEditorFontsAsync();
        return unchanged;
    }

    private async Task<(PrintTemplate Template, EzpxEditor Editor, byte[] File, EzpxGraphic Shape)> LoadTextAsync(
        TemplateEditorBarcodeTargetDto target)
    {
        var template = await GetLabelTemplateAsync(target.TemplateId);
        if (!string.Equals(target.ExpectedFileHash, template.Sha256, StringComparison.Ordinal))
            throw new UserFriendlyException("Файл шаблона изменился. Откройте редактор заново.");
        var file = await ReadFileAsync(template);
        var editor = EzpxEditor.Load(new MemoryStream(file));
        var shapes = editor.Template.Label.Shapes;
        if (target.Index < 0 || target.Index >= shapes.Count
            || shapes[target.Index] is not EzpxGraphic shape || !TextDialogProperties.IsSupported(shape.TypeName))
            throw new UserFriendlyException("Этот объект не является поддерживаемым текстовым объектом.");
        return (template, editor, file, shape);
    }

    private static void ApplyTextDraftCore(EzpxEditor editor, EzpxGraphic shape, TemplateEditorTextDraftDto draft, bool forSave, string?[]? previewRecord = null)
    {
        if (draft.ItemLabel?.Length > 128)
            throw new InvalidOperationException("Имя объекта не должно превышать 128 знаков.");
        if (forSave && string.IsNullOrWhiteSpace(draft.ItemLabel) && draft.ItemLabel != shape.ItemLabel)
            throw new InvalidOperationException("Имя объекта не должно быть пустым.");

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
            throw new InvalidOperationException("Длина текста не должна превышать 4096 знаков.");
        if (forSave && string.IsNullOrWhiteSpace(data))
            throw new InvalidOperationException("Введите текст.");

        var e = shape.Element!;
        if ((string?)e.Element("ItemLabel")?.Value != draft.ItemLabel)
        {
            e.SetElementValue("ItemLabel", draft.ItemLabel ?? "");
            shape.ItemLabel = draft.ItemLabel ?? "";
        }
        SetAttrIfChanged(e, "Locked", (draft.Locked ? "true" : "false"));
        shape.Locked = draft.Locked;
        SetAttrIfChanged(e, "IsPrint", (draft.IsPrint ? "true" : "false"));
        shape.IsPrint = draft.IsPrint;

        var rotationSnapshot = RotationSnapshot.Capture(shape, editor.Template, previewRecord);
        TextDialogProperties.ApplyValues(shape, draft.Values ?? new Dictionary<string, string>(),
            draft.Replacements?.Select(r => (r.Find ?? "", r.Replace ?? "")).ToList() ?? [],
            editor.Template.Setup.Dpi);

        BarcodeDataParts.WriteXml(shape, parts, data, draft.DateFormat, draft.TimeFormat, draft.UseDisplayedObjectValue);
        rotationSnapshot?.ApplyIfRotated(shape, editor.Template, previewRecord);
    }

    private static void SetAttrIfChanged(XElement e, string name, string value)
    {
        if ((string?)e.Attribute(name) != value) e.SetAttributeValue(name, value);
    }

    private static TemplateEditorTextDraftDto ReadTextDraft(EzpxGraphic shape, float dpi)
    {
        var values = TextDialogProperties.ReadValues(shape, dpi);
        var replacements = TextDialogProperties.ReadReplacements(shape)
            .Select(r => new TemplateTextReplaceDto(r.Find, r.Replace)).ToList();
        var parts = BarcodeDataParts.Read(shape.Element, shape.Data)
            .Select(p => new TemplateBarcodeDataPartDto(p.Kind, p.Value, p.LinkItemLabel)).ToList();
        return new TemplateEditorTextDraftDto(shape.Data, shape.ItemLabel, shape.Locked, shape.IsPrint, values,
            replacements, parts, shape.DateFormat, shape.TimeFormat, shape.LinkMode == "DisplayData");
    }
}
