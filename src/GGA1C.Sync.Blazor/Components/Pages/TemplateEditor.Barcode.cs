using System;
using System.Threading.Tasks;
using GGA1C.Sync.Printing;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Templates;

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
        if (Selected != shape || Busy || shape.Locked || !shape.BarcodeDimensionsEditable || !double.IsFinite(value)) return;
        var previous = BarcodeDots(shape, dimension);
        if (value == Math.Round(previous * BarcodeUnitsPerDot, 3)) return;
        SetBarcodeDots(shape, dimension, (float)(value / BarcodeUnitsPerDot));
        if (BarcodeDots(shape, dimension) != previous) await RefreshDataPreviewAsync(shape);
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
}
