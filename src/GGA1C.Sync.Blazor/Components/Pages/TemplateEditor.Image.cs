using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Templates;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TemplateEditor
{
    private async Task SetPanelDimensionAsync(double value, bool horizontal)
    {
        if (Selected is not { } shape) return;
        if (shape.ImageProperties.Count != 0)
            await SetImageDimensionAsync(shape, value, horizontal);
        else
        {
            var previous = horizontal ? shape.Width : shape.Height;
            SetFigureDimension(value, horizontal);
            if ((horizontal ? shape.Width : shape.Height) != previous && CanRefreshDataPreview(shape))
                await RefreshDataPreviewAsync(shape);
        }
    }

    private static double? ImageDimensionRatio(TemplateEditorShapeDto shape, bool horizontal) =>
        shape.Width is > 0 && shape.Height is > 0 && shape.ImageProperties[EzpxImageProperties.FixedRatio] == "true"
            ? horizontal ? (double)shape.Height.Value / shape.Width.Value : (double)shape.Width.Value / shape.Height.Value
            : null;

    private (double Min, double Max) ImageDimensionRange(TemplateEditorShapeDto shape, bool horizontal)
    {
        if (Model == null || shape.Width is not { } width || shape.Height is not { } height)
            return (1, 0);

        var before = _savedShapes[shape.Index];
        double maxW = Math.Min(EzpxImageProperties.MaxRasterSideDots,
            Math.Max(Model.WidthMm * Model.DotsPerMm, Math.Max(width, before.Width ?? 0)));
        double maxH = Math.Min(EzpxImageProperties.MaxRasterSideDots,
            Math.Max(Model.HeightMm * Model.DotsPerMm, Math.Max(height, before.Height ?? 0)));
        var max = horizontal ? maxW : maxH;
        if (ImageDimensionRatio(shape, horizontal) is { } ratio)
        {
            var otherMax = horizontal ? maxH : maxW;
            return (Math.Max(1, 1 / ratio), Math.Min(max,
                Math.Min(otherMax / ratio, Math.Sqrt(EzpxImageProperties.MaxRasterPixels / ratio))));
        }
        var other = horizontal ? height : width;
        return other >= 1 ? (1, Math.Min(max, EzpxImageProperties.MaxRasterPixels / (double)other)) : (1, 0);
    }

    private async Task SetImageDimensionAsync(TemplateEditorShapeDto shape, double value, bool horizontal)
    {
        if (Model == null || shape.ImageFromDevice || Busy || shape.Width is not { } width || shape.Height is not { } height)
            return;
        if (value == Math.Round(DotsToUnit(horizontal ? width : height), 2)) return;
        var dots = UnitToDots(value);
        var (min, max) = ImageDimensionRange(shape, horizontal);
        if (!float.IsFinite(dots) || dots < min || dots > max) return;

        var ratio = ImageDimensionRatio(shape, horizontal);
        float w = horizontal ? dots : ratio is { } wRatio ? (float)(dots * wRatio) : width;
        float h = !horizontal ? dots : ratio is { } hRatio ? (float)(dots * hRatio) : height;
        if (EzpxImageProperties.CheckRasterSize(w, h) is not null) return;
        SetImageBounds(shape, w, h);
        await RefreshImageAsync(shape);
    }

    private static void SetImageBounds(TemplateEditorShapeDto shape, float width, float height)
    {
        shape.Width = width;
        shape.Height = height;
    }

    private async Task SetImagePropertyAsync((string Field, string Value) change)
    {
        if (Selected is not { } shape || shape.ImageFromDevice || Busy || shape.ImageProperties.Count == 0) return;
        var (field, value) = change;
        var key = (shape.Index, field);
        _propertyErrors.Remove(key);
        if (shape.ImageProperties.GetValueOrDefault(field) == value) return;
        if (EzpxImageProperties.Check(field, value) is { } problem)
        {
            _propertyErrors[key] = problem;
            return;
        }
        if (field == EzpxImageProperties.Angle && shape.ImageSourceWidth > 0 && shape.ImageSourceHeight > 0
            && shape.Width is { } width && shape.Height is { } height)
        {
            var (w, h) = EzpxImageProperties.BoundsAfterRotation(shape.ImageSourceWidth, shape.ImageSourceHeight, width, height,
                EzpxImageProperties.ReadAngle(shape.ImageProperties[EzpxImageProperties.Angle]), EzpxImageProperties.ReadAngle(value));
            if (EzpxImageProperties.CheckRasterSize(w, h) is { } sizeError)
            {
                await Notify.Error(sizeError);
                return;
            }
            SetImageBounds(shape, w, h);
        }
        shape.ImageProperties = new(shape.ImageProperties) { [field] = value };
        if (field == EzpxImageProperties.FixedRatio)
            shape.ResizeMode = value == "true" ? "uniform" : "free";
        else
            await RefreshImageAsync(shape);
    }

    private static Dictionary<string, string> ChangedImageProperties(TemplateEditorShapeDto shape, ShapeSnapshot before) =>
        shape.ImageProperties.Where(p => before.ImageProperties.GetValueOrDefault(p.Key) != p.Value)
            .ToDictionary(p => p.Key, p => p.Value);

    private async Task RefreshImageAsync(TemplateEditorShapeDto shape)
    {
        if (Model is not { } model || shape.ImageFromDevice || shape.ImageSourceWidth == 0) return;
        var index = shape.Index;
        var width = shape.Width;
        var height = shape.Height;
        var options = shape.ImageProperties;
        bool IsCurrent() => Model == model && shape.Index == index && shape.Width == width && shape.Height == height
            && options.Where(p => p.Key != EzpxImageProperties.FixedRatio)
                .All(p => shape.ImageProperties.GetValueOrDefault(p.Key) == p.Value);
        try
        {
            var preview = await EditorService.RenderPreviewAsync(new TemplateEditorChangesDto
            {
                TemplateId = model.TemplateId,
                ExpectedFileHash = model.FileHash,
                Changes = [new TemplateEditorShapeChangeDto
                {
                    Index = index, Width = width, Height = height,
                    ImageProperties = ChangedImageProperties(shape, _savedShapes[index]),
                }],
            });
            if (!IsCurrent()) return;
            shape.RasterPngBase64 = preview.Rasters.GetValueOrDefault(index);
            shape.IsRaster = shape.RasterPngBase64 != null;
            if (!shape.IsRaster) await Notify.Error("Не удалось обновить предпросмотр картинки.");
        }
        catch (Exception ex)
        {
            if (IsCurrent()) await Notify.Error(ex.Message);
        }
    }
}
