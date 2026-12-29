using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GGA1C.Sync.Printing;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Raster;
using GGA1C.Sync.Templates;
using MudBlazor;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TemplateEditor
{
    private async Task<LinearBarcodeDialog.Result?> ShowLinearBarcodeDialogAsync(TemplateEditorDto model,
        TemplateEditorAddShapeDto? location = null, TemplateEditorBarcodeTargetDto? target = null,
        TemplateEditorNewBarcodeDto? initialDraft = null)
    {
        var dialog = await DialogService.ShowAsync<LinearBarcodeDialog>(target == null ? "Штрихкод" : "Редактор штрихкода",
            new DialogParameters<LinearBarcodeDialog>
            {
                { d => d.Template, model }, { d => d.Location, location }, { d => d.Target, target },
                { d => d.InitialDraft, initialDraft }, { d => d.Sources, BufferSources },
                { d => d.BufferId, SelectedBufferId }, { d => d.RecordIndex, _recordIndex },
                { d => d.UnitsPerDot, BarcodeUnitsPerDot }, { d => d.Unit, UnitShort(Unit) },
            }, new DialogOptions { CloseOnEscapeKey = true, BackdropClick = false, MaxWidth = MaxWidth.False });
        return await dialog.Result is { Canceled: false, Data: LinearBarcodeDialog.Result result } ? result : null;
    }

    private async Task ApplyDialogBufferAsync(LinearBarcodeDialog.Result result)
    {
        SelectedBufferId = result.BufferId;
        _recordIndex = result.RecordIndex;
        _gotoOpen = false;
        await RefreshBufferSubstitutionAsync();
    }

    private async Task OnBarcodeShapeDoubleClickedAsync(int index)
    {
        if (Busy || SettingsOpen || _pendingAddKind != null || Model is not { } model
            || model.Shapes.FirstOrDefault(s => s.Index == index) is not { TypeName: "BarCode", BarcodeDimensionsEditable: true } shape)
            return;

        Busy = true;
        try
        {
            await OnShapeClicked(index, false);
            var target = new TemplateEditorBarcodeTargetDto(model.TemplateId, index, model.FileHash);
            var original = await EditorService.OpenBarcodeAsync(target);
            if (Model != model) return;
            // Подхватываем правки этой панели, но не присоединяем черновики других объектов.
            var initial = original with
            {
                Settings = shape.BarcodeSettings ?? original.Settings, ItemLabel = shape.ItemLabel,
                HeightDots = shape.Height ?? original.HeightDots, NarrowDots = shape.BarcodeNarrowDots ?? original.NarrowDots,
                WideDots = shape.Width ?? original.WideDots, Locked = shape.Locked, IsPrint = shape.IsPrint,
                Data = shape.Data,
                Parts = !shape.HasLinkedData && shape.Data != original.Data ? [new(1, shape.Data)] : original.Parts,
            };
            var draft = await ShowLinearBarcodeDialogAsync(model, target: target, initialDraft: initial);
            if (draft == null || Model != model) return;
            var saved = await EditorService.UpdateBarcodeAsync(target, draft.Draft, BarcodePreviewRecord());
            if (Model != model) return;
            if (saved.FileHash == model.FileHash)
            {
                if (draft.BufferId != SelectedBufferId || draft.RecordIndex != _recordIndex)
                    await ApplyDialogBufferAsync(draft);
                return;
            }
            AdoptStructuralChange(saved, model.Shapes.Where(s => s.Index != index).ToDictionary(s => s.Index, s => s.Index));
            // Координаты не являются частью диалога: несохранённый перенос остаётся черновиком.
            saved.Shapes[index].X = shape.X;
            saved.Shapes[index].Y = shape.Y;
            await ApplyDialogBufferAsync(draft);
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

    private double BarcodeUnitsPerDot => Unit == LengthUnit.Dot ? 1
        : UnitsPerMm / EzpxBarcodeDimensions.DotsPerMillimetre(Model!.Dpi);

    private static float BarcodeDots(TemplateEditorShapeDto shape, BarcodeDimension dimension) => dimension switch
    {
        BarcodeDimension.Height => shape.Height!.Value,
        BarcodeDimension.Narrow => shape.BarcodeNarrowDots!.Value,
        _ => shape.Width!.Value,
    };

    private static void SetBarcodeDots(TemplateEditorShapeDto shape, BarcodeDimension dimension, float dots)
    {
        var (min, max, _) = EzpxBarcodeDimensions.Get(dimension);
        dots = Math.Clamp(dots, min, max);
        switch (dimension)
        {
            case BarcodeDimension.Height: shape.Height = dots; break;
            case BarcodeDimension.Narrow: shape.BarcodeNarrowDots = dots; break;
            case BarcodeDimension.Wide: shape.Width = dots; break;
        }
    }

    private async Task SetBarcodeDimensionAsync(TemplateEditorShapeDto shape, BarcodeDimension dimension, double value)
    {
        if (Selected != shape || Busy || shape.Locked || shape.BarcodeSettings is not { } settings
            || !shape.BarcodeDimensionsEditable || !EzpxBarcodeDimensions.Enabled(dimension, BarcodeType(settings)) || !double.IsFinite(value)) return;
        var previous = BarcodeDots(shape, dimension);
        if (value == Math.Round(previous * BarcodeUnitsPerDot, 3)) return;
        SetBarcodeDots(shape, dimension, (float)(value / BarcodeUnitsPerDot));
        if (BarcodeDots(shape, dimension) != previous)
            await RefreshDataPreviewAsync(shape);
    }

    private static (double Min, double Max) BarcodeResizeBounds(TemplateEditorShapeDto shape)
    {
        double lower = 0, upper = double.MaxValue;
        foreach (var dimension in Enum.GetValues<BarcodeDimension>())
        {
            var dots = BarcodeDots(shape, dimension);
            if (!(dots > 0) || !float.IsFinite(dots)) return (1, 1);
            var (min, max, _) = EzpxBarcodeDimensions.Get(dimension);
            // Сохраняем исходные значения старого шаблона, пока пользователь не меняет размер.
            lower = Math.Max(lower, Math.Min(1, min / (double)dots));
            upper = Math.Min(upper, Math.Max(1, max / (double)dots));
        }
        return (lower, upper);
    }

    /// <summary>
    /// 2D при ресайзе масштабируется родным параметром размера модуля (Multiple / Width+Narrow и т.п.),
    /// целыми ступенями в пределах спецификации TwoDProperties — тогда EZPL-команда, BoundRect и
    /// векторный рисунок канвы показывают один и тот же новый размер. MaxiCode модуль не меняет («fixed»).
    /// </summary>
    private static bool ScaleTwoDPropertiesForResize(TemplateEditorShapeDto shape, float kx, float ky)
    {
        if (!TwoDBarcode.IsTwoD(shape.TypeName) || shape.TypeName == "MaxiCode") return false;
        var specs = TwoDProperties.FieldsFor(shape.TypeName)
            .GroupBy(s => s.Key).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);

        int? ScaledInt(string key, double factor)
        {
            if (!specs.TryGetValue(key, out var spec)) return null;
            double min = Math.Max(1, spec.Min), max = Math.Max(min, spec.Max);
            double current = double.TryParse(shape.TwoDProperties.GetValueOrDefault(key),
                NumberStyles.Float, CultureInfo.InvariantCulture, out var c) && c > 0
                ? c : double.TryParse(spec.DefaultValue, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : min;
            return (int)Math.Clamp(Math.Round(current * factor, MidpointRounding.AwayFromZero), min, max);
        }

        void Put(string key, int? value)
        {
            if (value.HasValue) shape.TwoDProperties[key] = value.Value.ToString(CultureInfo.InvariantCulture);
        }

        if (shape.TypeName is "Pdf417" or "MicroPdf417")
        {
            Put("Width", ScaledInt("Width", kx));
            Put("Height", ScaledInt("Height", ky));
        }
        else if (shape.TypeName is "GS1DataBar" or "GS1Composite")
        {
            Put("Narrow", ScaledInt("Narrow", kx));
            if (shape.TwoDProperties.TryGetValue("Height", out var hRaw)
                && double.TryParse(hRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out var h) && h > 0)
                Put("Height", ScaledInt("Height", ky));
        }
        else if (shape.TypeName == "CodaBlockF")
        {
            var narrow = ScaledInt("Narrow", kx);
            var rowH = ScaledInt("Height", ky);
            Put("Narrow", narrow);
            if (rowH.HasValue && narrow.HasValue)
                rowH = Math.Max(rowH.Value, narrow.Value);
            Put("Height", rowH);
        }
        else
        {
            Put("Multiple", ScaledInt("Multiple", kx));
        }
        return true;
    }

    private static readonly Dictionary<string, string> BarcodeSymbologyNames = EzpxBarcodeSymbologies.Options
        .OrderBy(x => x.Caption, StringComparer.CurrentCulture).ToDictionary(x => x.Type.ToString(), x => x.Caption);

    private static string BarcodeSymbologyName(string? value) => value == null ? ""
        : BarcodeSymbologyNames.GetValueOrDefault(value, value);

    private static Task<IEnumerable<string>> SearchBarcodeSymbologies(string? text, CancellationToken _)
    {
        var query = Normalize(text ?? "");
        return Task.FromResult(BarcodeSymbologyNames.Where(x => Normalize(x.Key).Contains(query, StringComparison.OrdinalIgnoreCase)
            || Normalize(x.Value).Contains(query, StringComparison.OrdinalIgnoreCase)).Select(x => x.Key));

        static string Normalize(string s) => s.Replace(" ", "", StringComparison.Ordinal).Replace("-", "", StringComparison.Ordinal);
    }

    private async Task SetBarcodeSymbologyAsync(TemplateEditorShapeDto shape, string? value)
    {
        if (Selected != shape || Busy || shape.Locked || shape.BarcodeSettings is not { } settings
            || settings.Symbology == value || !EzpxBarcodeSymbologies.TryParse(value, out var type)) return;
        shape.BarcodeSettings = settings with
        {
            Symbology = value,
            Alignment = Enum.TryParse<CaptionType>(settings.Alignment, out var caption) && EzpxBarcodeProperties.AllowsCaption(caption, type)
                ? settings.Alignment : EzpxBarcodeProperties.DefaultCaption(type).ToString(),
            BuiltinFont = settings.BuiltinFont || !EzpxBarcodeProperties.HasFontMode(type),
            Subset = type == BarCodeType.Code128Subset && settings.Subset is not ("A" or "B" or "C") ? "A" : settings.Subset,
        };
        if (EzpxBarcodeDimensions.IsPostal(type))
        {
            var (height, module) = EzpxBarcodeDimensions.PostalSize(Model!.Dpi);
            shape.Height = height;
            shape.BarcodeNarrowDots = shape.Width = module;
        }
        shape.ResizeMode = EzpxBarcodeDimensions.IsPostal(type) ? "none" : "uniform";
        await RefreshDataPreviewAsync(shape);
    }

    private static BarCodeType BarcodeType(TemplateEditorBarcodeSettingsDto settings) =>
        EzpxBarcodeSymbologies.TryParse(settings.Symbology, out var type) ? type : BarCodeType.Code39;

    private static string BarcodeAlignmentText(string? value) =>
        Enum.TryParse<CaptionType>(value, out var placement) && Enum.IsDefined(placement)
            ? EzpxBarcodeProperties.AlignmentCaption(placement) : value ?? "";

    private static bool CanSetBarcodeFontSize(TemplateEditorBarcodeSettingsDto settings) => settings.BuiltinFont
        && settings.Alignment is "BottomAndLeft" or "TopAndLeft";

    private static TemplateEditorBarcodeSettingsDto WithBarcodeFontSize(TemplateEditorBarcodeSettingsDto settings, bool enabled) =>
        settings with { BuiltinFontSize = enabled, FontFamily = "Microsoft Sans Serif", FontPoints = enabled ? settings.FontPoints : 12, FontStyle = 0 };

    private static readonly int[] BarcodeRotations = [0, 90, 180, 270];
    private bool _barcodeFontOpen;

    private async Task SetBarcodeSettingsAsync(TemplateEditorShapeDto shape, TemplateEditorBarcodeSettingsDto value)
    {
        if (Selected != shape || Busy || shape.Locked || shape.BarcodeSettings is not { } before || before == value) return;
        shape.BarcodeSettings = value;
        await RefreshDataPreviewAsync(shape);
    }

    private Task SetBarcodeOffsetAsync(TemplateEditorShapeDto shape, double value)
    {
        if (shape.BarcodeSettings is not { BuiltinFont: false } settings || !double.IsFinite(value)
            || value == Math.Round(settings.OffsetDots * BarcodeUnitsPerDot, 3)) return Task.CompletedTask;
        var dots = (float)Math.Clamp(value / BarcodeUnitsPerDot,
            EzpxBarcodeProperties.MinimumOffset, EzpxBarcodeProperties.MaximumOffset);
        return SetBarcodeSettingsAsync(shape, settings with { OffsetDots = dots });
    }

    private async Task OpenBarcodeFontAsync(TemplateEditorShapeDto shape)
    {
        if (_barcodeFontOpen || Busy || Selected != shape || shape.Locked
            || shape.BarcodeSettings is not { BuiltinFont: false } settings) return;
        _barcodeFontOpen = true;
        try
        {
            var dialog = await DialogService.ShowAsync<BarcodeCaptionFontDialog>("Выбрать шрифт",
                new DialogParameters<BarcodeCaptionFontDialog> { { d => d.Original, settings } },
                new DialogOptions { CloseOnEscapeKey = true, FullWidth = true, MaxWidth = MaxWidth.Small });
            if (await dialog.Result is { Canceled: false, Data: TemplateEditorBarcodeSettingsDto result }
                && shape.BarcodeSettings == settings)
                await SetBarcodeSettingsAsync(shape, result);
        }
        finally
        {
            _barcodeFontOpen = false;
            await InvokeAsync(StateHasChanged);
        }
    }
}
