using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Raster;
using GGA1C.Sync.Templates;
using MudBlazor;
using TwoDProps = GGA1C.Sync.Printing.GoLabel.Ezpx.TwoDProperties;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TemplateEditor
{
    private static bool IsTwoDShape(TemplateEditorShapeDto shape) => TwoDBarcode.IsTwoD(shape.TypeName);

    /// <summary>Двойной клик по 2D коду на канве (или кнопка в панели «Свойства»): окно настроек 2D
    /// с полным составом параметров, образцами, логотипом QR и предпросмотром без сохранения шаблона.</summary>
    private async Task OnTwoDShapeDoubleClickedAsync(int index)
    {
        if (Busy || SettingsOpen || _pendingAddKind != null || Model is not { } model
            || model.Shapes.FirstOrDefault(s => s.Index == index) is not { } shape
            || !TwoDBarcode.IsTwoD(shape.TypeName))
            return;

        Busy = true;
        try
        {
            await OnShapeClicked(index, false);
            var target = new TemplateEditorBarcodeTargetDto(model.TemplateId, index, model.FileHash);
            var original = await EditorService.OpenTwoDAsync(target);
            if (Model != model) return;

            // Подхватываем несохранённые правки этой панели (данные, свойства, поворот, блокировку),
            // не забирая черновики других объектов.
            var mergedProps = new Dictionary<string, string>(original.Properties);
            foreach (var pair in shape.TwoDProperties)
            {
                if (mergedProps.ContainsKey(pair.Key)) mergedProps[pair.Key] = pair.Value;
            }
            var initial = original with
            {
                Data = shape.Data,
                ItemLabel = shape.ItemLabel,
                Rotation = shape.DirectionEditable ? shape.RotationDegrees : original.Rotation,
                Locked = shape.Locked,
                IsPrint = shape.IsPrint,
                Properties = mergedProps,
                Parts = shape.Data == original.Data
                    ? original.Parts
                    : BarcodeDataParts.Split(shape.Data)
                        .Select(p => new TemplateBarcodeDataPartDto(p.Kind, p.Value, p.LinkItemLabel)).ToList(),
            };

            var dialog = await DialogService.ShowAsync<TwoDBarcodeDialog>(
                $"Настройки 2D штрихкода — {shape.KindCaption}",
                new DialogParameters<TwoDBarcodeDialog>
                {
                    { d => d.Template, model },
                    { d => d.Target, target },
                    { d => d.InitialDraft, initial },
                    { d => d.TypeName, shape.TypeName },
                    { d => d.PreviewRecord, BarcodePreviewRecord() },
                    { d => d.Sources, BufferSources },
                    { d => d.BufferId, SelectedBufferId },
                    { d => d.RecordIndex, _recordIndex },
                    { d => d.UnitsPerDot, BarcodeUnitsPerDot },
                    { d => d.Unit, UnitShort(Unit) },
                },
                new DialogOptions { CloseOnEscapeKey = true, BackdropClick = false, MaxWidth = MaxWidth.False });

            if (await dialog.Result is not { Canceled: false, Data: TemplateEditorTwoDDraftDto draft }
                || Model != model)
                return;

            var saved = await EditorService.UpdateTwoDAsync(target, draft, BarcodePreviewRecord());
            if (Model != model || saved.FileHash == model.FileHash) return;

            // AdoptStructuralChange 1D здесь не подходит: он возвращает старые объекты поверх сохранённых.
            // Ставим свежую серверную модель (с новыми снимками _savedShapes), затем возвращаем несохранённые
            // черновики ОСТАЛЬНЫХ объектов, а для отредактированного кода оставляем лишь несохранённый перенос.
            var previousShapes = model.Shapes.ToArray();
            var posX = shape.X;
            var posY = shape.Y;
            var posRotation = shape.RotationDegrees;
            AdoptObjectModel(saved);

            foreach (var old in previousShapes)
            {
                if (old.Index == index) continue;
                var at = Model.Shapes.FindIndex(s => s.Index == old.Index);
                if (at >= 0) Model.Shapes[at] = old;
            }
            if (Model.Shapes.FirstOrDefault(s => s.Index == index) is { } fresh
                && fresh.RotationDegrees == posRotation)
            {
                fresh.X = posX;
                fresh.Y = posY;
            }
        }
        catch (Exception ex)
        {
            await Notify.Error(ex.Message);
        }
        finally
        {
            Busy = false;
            await InvokeAsync(StateHasChanged);
        }
    }

    private Task SetTwoDRotationAsync(TemplateEditorShapeDto shape, int degrees) =>
        SetTextPropertyAsync(shape, s => s.RotationDegrees = degrees);

    private async Task SetTwoDPanelValueAsync(TemplateEditorShapeDto shape, (string Key, string Value) change)
    {
        if (Busy || shape.Locked || !TwoDBarcode.IsTwoD(shape.TypeName)) return;
        if (shape.TwoDProperties.TryGetValue(change.Key, out var current) && current == change.Value) return;
        try
        {
            var next = TwoDProps.WithValue(shape.TypeName, shape.TwoDProperties, change.Key, change.Value);
            if (change.Key == "bBuiltinFont" && change.Value == "false" && shape.TypeName is "GS1DataBar" or "GS1Composite"
                && TwoDProps.CaptionFontValues(next.GetValueOrDefault("CaptionFontCmd")).Points > 16)
                next = TwoDProps.WithValue(shape.TypeName, next, "CaptionFontCmd", "Microsoft Sans Serif,11");

            // При смене подтипа GS1DataBar/Composite данные прежнего подтипа часто невалидны (длина/контрольный разряд):
            // подставляем штатный образец GoLabel для нового типа, чтобы код не исчезал с этикетки.
            if (change.Key == "Symbology" && shape.TypeName is "GS1DataBar" or "GS1Composite" && !shape.HasLinkedData
                && !TwoDProps.CanEncodeForSymbology(shape.TypeName, next.GetValueOrDefault("Symbology", change.Value), next, shape.Data))
                shape.Data = TwoDProps.SampleData(shape.TypeName, next);

            shape.TwoDProperties = next;
        }
        catch (InvalidOperationException ex)
        {
            await Notify.Error(ex.Message);
            return;
        }
        await RefreshDataPreviewAsync(shape, debounce: true);
    }

    private Task SetTwoDBuiltinFontPanelAsync(TemplateEditorShapeDto shape, bool value) =>
        SetTwoDPanelValueAsync(shape, ("bBuiltinFont", value ? "true" : "false"));

    private Task SetTwoDPaddingPanelAsync(TemplateEditorShapeDto shape, bool value) =>
        SetTwoDPanelValueAsync(shape, ("bRemovePreZeroAndEmpty", value ? "true" : "false"));

    private async Task OnAztecModePanelAsync(TemplateEditorShapeDto shape, string mode)
    {
        if (Busy || shape.Locked || shape.TypeName != "Aztec") return;
        var next = TwoDProps.WithValue(shape.TypeName, shape.TwoDProperties, "AztecEccMode", mode);
        // Rune берёт номер руны 0..255 из поля «Данные» — если там обычный текст, подставляем 1, чтобы руна сразу построилась.
        if (mode == "Rune" && !shape.HasLinkedData && !TwoDBarcode.IsValidRuneData(shape.Data))
            shape.Data = "1";
        shape.TwoDProperties = next;
        await RefreshDataPreviewAsync(shape, debounce: true);
    }

    private bool _twodFontOpen;

    private async Task OpenTwoDCaptionFontAsync(TemplateEditorShapeDto shape)
    {
        if (_twodFontOpen || Busy || shape.Locked || shape.TypeName is not ("GS1DataBar" or "GS1Composite")) return;
        var (family, points, style) = TwoDProps.CaptionFontValues(shape.TwoDProperties.GetValueOrDefault("CaptionFontCmd"));
        var settings = new TemplateEditorBarcodeSettingsDto(0, "BottomAndLeft", false, 0f, family, points, style);
        _twodFontOpen = true;
        try
        {
            var dialog = await DialogService.ShowAsync<BarcodeCaptionFontDialog>("Выбрать шрифт",
                new DialogParameters<BarcodeCaptionFontDialog> { { d => d.Original, settings } },
                new DialogOptions { CloseOnEscapeKey = true, FullWidth = true, MaxWidth = MaxWidth.Small });
            if (await dialog.Result is { Canceled: false, Data: TemplateEditorBarcodeSettingsDto result })
            {
                var cmd = TwoDProps.MakeCaptionFontCmd(result.FontFamily, result.FontPoints, result.FontStyle);
                await SetTwoDPanelValueAsync(shape, ("CaptionFontCmd", cmd));
            }
        }
        catch (Exception ex)
        {
            await Notify.Error(ex.Message);
        }
        finally
        {
            _twodFontOpen = false;
            await InvokeAsync(StateHasChanged);
        }
    }

    private static string TwoDPreviewNote(TemplateEditorShapeDto shape)
    {
        if (shape.TypeName == "Aztec" && shape.TwoDProperties.GetValueOrDefault("AztecEccMode") == "Rune")
            return "Символ Rune: в поле «Данные» укажите целое число от 0 до 255.";
        if (TwoDProps.HasPrinterVariables(shape.Data ?? ""))
            return "В данных переменные принтера (^F/^V/^C): значения подставятся при печати.";
        if (shape.TypeName == "GS1Composite")
            return "Для GS1 Composite нужны данные «основной|составной» (основной: UPC-A 11 цифр, UPC-E 6 цифр, EAN-13 12 цифр, EAN-8 7 цифр или полные с верным контрольным разрядом).";
        return "Предпросмотр не построен — проверьте данные и настройки символики в окне по двойному клику.";
    }
}
