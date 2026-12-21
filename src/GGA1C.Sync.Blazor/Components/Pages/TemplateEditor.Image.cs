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
            SetFigureDimension(value, horizontal);
    }

    private async Task SetImageDimensionAsync(TemplateEditorShapeDto shape, double value, bool horizontal)
    {
        if (Model == null || shape.ImageFromDevice || Busy || shape.Width is not { } width || shape.Height is not { } height)
            return;
        string field = horizontal ? "Width" : "Height";
        _propertyErrors.Remove((shape.Index, field));
        if (value == Math.Round(DotsToUnit(horizontal ? width : height), 2)) return;

        float w = horizontal ? UnitToDots(value) : width;
        float h = horizontal ? height : UnitToDots(value);
        if (width > 0 && height > 0 && shape.ImageProperties[EzpxImageProperties.FixedRatio] == "true")
        {
            if (horizontal) h = w * height / width;
            else w = h * width / height;
        }
        var before = _savedShapes[shape.Index];
        float maxW = Math.Max(Model.WidthMm * Model.DotsPerMm, Math.Max(width, before.Width ?? 0));
        float maxH = Math.Max(Model.HeightMm * Model.DotsPerMm, Math.Max(height, before.Height ?? 0));
        var error = w != width && (w < 1 || w > maxW) ? ImageSizeError(true, maxW)
            : h != height && (h < 1 || h > maxH) ? ImageSizeError(false, maxH)
            : EzpxImageProperties.CheckRasterSize(w, h);
        if (error != null)
        {
            _propertyErrors[(shape.Index, field)] = error;
            return;
        }
        SetImageBounds(shape, w, h);
        await RefreshImageAsync(shape);
    }

    private string ImageSizeError(bool horizontal, float max) =>
        $"{FigureSizeCaption(horizontal)}: допустимо {DotsToUnit(1):0.##} … {DotsToUnit(max):0.##} {UnitShort(Unit)}.";

    private void SetImageBounds(TemplateEditorShapeDto shape, float width, float height)
    {
        if (width != shape.Width) _propertyErrors.Remove((shape.Index, "Width"));
        if (height != shape.Height) _propertyErrors.Remove((shape.Index, "Height"));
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
                _propertyErrors[key] = sizeError;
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
