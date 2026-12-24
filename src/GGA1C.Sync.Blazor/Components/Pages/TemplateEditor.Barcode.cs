using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GGA1C.Sync.Printing;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Templates;
using MudBlazor;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TemplateEditor
{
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
            await RefreshDataPreviewAsync(shape, keepRasterOrigin: shape.BarcodeSettings is { Rotation: not 0 });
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
        await RefreshDataPreviewAsync(shape, keepRasterOrigin: before.Rotation != 0 || value.Rotation != 0);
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
