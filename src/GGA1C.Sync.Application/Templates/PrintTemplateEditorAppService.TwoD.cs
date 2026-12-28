using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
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
        var e = shape.Element!;
        if (shape.TypeName == "QRCode")
            e.SetAttributeValue("LogoBase64", string.IsNullOrWhiteSpace(input.Draft.LogoBase64) ? null : input.Draft.LogoBase64);

        try
        {
            editor.Apply([BuildTwoDEdit(input.Target.Index, shape, input.Draft)], previewData: true);
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException or FormatException or ArgumentException)
        {
            return new TemplateTwoDPreviewDto(null, Dots(shape.BoundRect.Width), Dots(shape.BoundRect.Height),
                0, 0, TwoDBarcode.PrintsNative(shape), false, ex.Message);
        }

        var data = SubstituteRecordFields(shape.Data, input.PreviewRecord);
        var native = TwoDBarcode.PrintsNative(shape);
        var modeText = shape.TypeName == "HanXin"
            ? "Печать растром Q (Han Xin не имеет нативной команды EZPL)."
            : native
                ? "Печать нативной командой EZPL принтера."
                : "Печать растром Q через модуль кодирования.";

        if (data != shape.Data) shape.Data = data;
        if (LabelPreview.RenderShapePng(shape, editor.Template.Setup.Dpi, editor.Template, input.PreviewRecord) is { } png)
        {
            var cap = TwoDBarcode.CaptionAlignmentOf(shape);
            string note = native && cap != CaptionType.None
                ? " Подпись под кодом выводит сам принтер в составе нативной команды."
                : !native && cap != CaptionType.None
                    ? " Внимание: в растровом режиме текст подписи не выводится."
                    : "";
            if (shape.TypeName == "QRCode" && !string.IsNullOrEmpty(e.Attribute("LogoBase64")?.Value))
                note += " Логотип выводится вместе с кодом растром Q.";
            return new TemplateTwoDPreviewDto(Convert.ToBase64String(png.Png), png.WidthDots, png.HeightDots,
                png.OffsetXDots, png.OffsetYDots, native, true, modeText + note);
        }

        var w = Dots(shape.BoundRect.Width);
        var h = Dots(shape.BoundRect.Height);
        if (string.IsNullOrEmpty(data))
            return new TemplateTwoDPreviewDto(null, w, h, 0, 0, native, false, "Введите данные штрихкода.");
        if (shape.TypeName == "CodaBlockF")
            return new TemplateTwoDPreviewDto(null, w, h, 0, 0, native, true,
                modeText + " Предпросмотр недоступен — код целиком рисует принтер командой B052 (на канве показана рамка размера кода).");
        if (TwoDProperties.HasPrinterVariables(data))
            return new TemplateTwoDPreviewDto(null, w, h, 0, 0, native, true,
                modeText + " Предпросмотр недоступен из-за переменных принтера: их значения подставятся при печати.");

        return new TemplateTwoDPreviewDto(null, w, h, 0, 0, native, false,
            "Данные не подходят для выбранного типа и настроек: проверьте длину, символы и режим данных. " + modeText);
    }

    public async Task<TemplateEditorDto> UpdateTwoDAsync(TemplateEditorBarcodeTargetDto target, TemplateEditorTwoDDraftDto draft)
    {
        var (template, editor, file, shape) = await LoadTwoDAsync(target);
        if (shape.TypeName == "QRCode")
            shape.Element!.SetAttributeValue("LogoBase64", string.IsNullOrWhiteSpace(draft.LogoBase64) ? null : draft.LogoBase64);
        try
        {
            editor.Apply([BuildTwoDEdit(target.Index, shape, draft)], validatePanelPosition: false);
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

    private static TemplateEditorTwoDDraftDto ReadTwoDDraft(EzpxRasterShape shape)
    {
        var props = TwoDProperties.Read(shape);
        var logo = shape.TypeName == "QRCode" ? shape.Element?.Attribute("LogoBase64")?.Value : null;
        return new TemplateEditorTwoDDraftDto(shape.Data, props, RotationDegreesOf(shape.Direction),
            shape.ItemLabel, shape.Locked, shape.IsPrint, string.IsNullOrEmpty(logo) ? null : logo);
    }

    private static EzpxShapeEdit BuildTwoDEdit(int index, EzpxRasterShape shape, TemplateEditorTwoDDraftDto draft)
    {
        if (draft.Rotation is not (0 or 90 or 180 or 270))
            throw new InvalidOperationException("Поворот должен быть 0, 90, 180 или 270 градусов.");
        return new EzpxShapeEdit(
            index,
            Data: draft.Data,
            ItemLabel: draft.ItemLabel,
            Locked: draft.Locked,
            IsPrint: draft.IsPrint,
            TextProperties: new Dictionary<string, string>
            {
                ["Direction"] = draft.Rotation.ToString(CultureInfo.InvariantCulture),
            },
            TwoDProperties: draft.Properties);
    }

    private static int Dots(float value) => Math.Max(1, (int)Math.Ceiling(value));

    private static int RotationDegreesOf(Orientation direction) => direction switch
    {
        Orientation.Angle90 or Orientation.Angle90_Vertical => 90,
        Orientation.Angle180 or Orientation.Angle180_Vertical => 180,
        Orientation.Angle270 or Orientation.Angle270_Vertical => 270,
        _ => 0,
    };

    private static string SubstituteRecordFields(string data, string?[]? record)
    {
        if (record is not { Length: > 0 } || string.IsNullOrEmpty(data)) return data;
        return Regex.Replace(data, @"\^F(\d{2})", m =>
            int.TryParse(m.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var field)
            && field < record.Length && record[field] != null ? record[field]! : m.Value);
    }
}
