using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using Volo.Abp;

namespace GGA1C.Sync.Templates;

public partial class PrintTemplateEditorAppService
{
    public async Task<TemplateEditorNewBarcodeDto> OpenBarcodeAsync(TemplateEditorBarcodeTargetDto target)
    {
        var (_, _, _, barcode) = await LoadBarcodeAsync(target);
        return ReadBarcodeDraft(barcode);
    }

    public async Task<TemplateBarcodePreviewDto> PreviewBarcodeEditAsync(TemplateEditorBarcodePreviewDto input)
    {
        var (_, editor, _, barcode) = await LoadBarcodeAsync(input.Target);
        ApplyBarcodeEdit(editor, input.Target.Index, barcode, input.Draft);
        return PreviewBarcode(editor, barcode, input.PreviewRecord);
    }

    public async Task<TemplateEditorDto> UpdateBarcodeAsync(TemplateEditorBarcodeTargetDto target, TemplateEditorNewBarcodeDto draft, string?[]? previewRecord = null)
    {
        var (template, editor, file, barcode) = await LoadBarcodeAsync(target);
        var rotationSnapshot = RotationSnapshot.Capture(barcode, editor.Template, previewRecord);
        ApplyBarcodeEdit(editor, target.Index, barcode, draft);
        if (editor.HasXmlChanges)
        {
            AdjustNewShapeBounds(editor, target.Index);
            rotationSnapshot?.ApplyIfRotated(barcode, editor.Template, previewRecord);
            return await SaveNewVersionAsync(template, editor);
        }
        var unchanged = ToDto(template, editor, file);
        unchanged.Fonts = await ListEditorFontsAsync();
        return unchanged;
    }

    private async Task<(PrintTemplate Template, EzpxEditor Editor, byte[] File, EzpxBarCode Barcode)> LoadBarcodeAsync(
        TemplateEditorBarcodeTargetDto target)
    {
        var template = await GetLabelTemplateAsync(target.TemplateId);
        if (!string.Equals(target.ExpectedFileHash, template.Sha256, StringComparison.Ordinal))
            throw new UserFriendlyException("Файл шаблона изменился. Откройте редактор заново.");
        var file = await ReadFileAsync(template);
        var editor = EzpxEditor.Load(new MemoryStream(file));
        var shapes = editor.Template.Label.Shapes;
        if (target.Index < 0 || target.Index >= shapes.Count || shapes[target.Index] is not EzpxBarCode barcode
            || !EzpxBarcodeDimensions.CanEdit(barcode))
            throw new UserFriendlyException("Этот объект нельзя открыть как линейный штрихкод.");
        return (template, editor, file, barcode);
    }

    private static void ApplyBarcodeEdit(EzpxEditor editor, int index, EzpxBarCode barcode, TemplateEditorNewBarcodeDto draft)
    {
        if (!EzpxBarcodeSymbologies.TryParse(draft.Settings.Symbology, out var type) || draft.Parts == null)
            throw new UserFriendlyException("Укажите символику и состав данных линейного штрихкода.");
        try
        {
            ApplyBarcodeDraft(editor, index, draft, type, ReadBarcodeDraft(barcode));
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            throw new UserFriendlyException(ex.Message);
        }
    }

    private static TemplateEditorNewBarcodeDto ReadBarcodeDraft(EzpxBarCode barcode)
    {
        var parts = barcode.Element?.Element("ItemInfoList")?.Elements("Item").Select(e =>
            new TemplateBarcodeDataPartDto(int.TryParse((string?)e.Element("ItemSymbol"), out var kind) ? kind : 0,
                (string?)e.Element("ItemData") ?? "",
                (string?)e.Element("LinkItemLabel"))).ToArray();
        return new(ReadBarcodeSettings(barcode), barcode.Data, barcode.Height, barcode.Narrow, barcode.Width,
            barcode.Locked, barcode.IsPrint, barcode.ItemLabel,
            parts is { Length: > 0 } ? parts : [new(1, barcode.Data)], barcode.DateFormat, barcode.TimeFormat,
            barcode.LinkMode == "DisplayData");
    }

    private static TemplateEditorBarcodeSettingsDto ReadBarcodeSettings(EzpxBarCode barcode)
    {
        var s = EzpxBarcodeProperties.Read(barcode);
        return new(s.Rotation, s.Alignment, s.BuiltinFont, s.OffsetDots, s.FontFamily, s.FontPoints, s.FontStyle,
            s.Symbology, s.Subset, s.CheckDigit, s.BearerStyle, s.BearerWidth, s.QuietZone, s.CustomGuardBar,
            s.GuardHeight, s.BuiltinFontSize, s.IsbtAutoChecksum, s.BoxThickness, s.CenterOnPrint, s.RemoveSerialPadding);
    }
}
