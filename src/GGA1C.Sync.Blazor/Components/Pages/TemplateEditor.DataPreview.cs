using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GGA1C.Sync.Templates;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TemplateEditor
{
    private readonly Dictionary<TemplateEditorShapeDto, object> _dataPreviewRequests = new();

    private static bool CanRefreshDataPreview(TemplateEditorShapeDto shape) =>
        shape.TypeName is "BarCode" or "WindowText" or "WindowTextBox" or "GdiWindowTextBox";

    private async Task SetSelectedDataAsync(string? value)
    {
        if (Selected is not { ShowsData: true, HasLinkedData: false } shape) return;
        var data = value ?? "";
        if (shape.Data == data) return;
        shape.Data = data;
        // Векторный текст меняется сразу при рендере Razor. Растр нужен также для штрихкода,
        // который сейчас показывался заглушкой (пустые/некодируемые данные).
        if (CanRefreshDataPreview(shape)) await RefreshDataPreviewAsync(shape, debounce: true);
    }

    private async Task RefreshDataPreviewAsync(TemplateEditorShapeDto shape, bool debounce = false,
        IReadOnlyDictionary<string, string>? textProperties = null)
    {
        if (Model is not { } model) return;
        var index = shape.Index;
        var request = new object();
        _dataPreviewRequests[shape] = request;
        bool IsCurrent() => Model == model && shape.Index == index
            && _dataPreviewRequests.GetValueOrDefault(shape) == request;
        try
        {
            // Сохраняем ввод в черновике немедленно; перерисовываем растр после короткой паузы.
            if (debounce) await Task.Delay(150);
            if (!IsCurrent()) return;
            var shownData = DisplayData(shape);
            var before = _savedShapes[index];
            var width = shape.Width;
            var height = shape.Height;
            var scale = _fontScales.GetValueOrDefault(index, 1f);
            var preview = await EditorService.RenderPreviewAsync(new TemplateEditorChangesDto
            {
                TemplateId = model.TemplateId,
                ExpectedFileHash = model.FileHash,
                Changes = [new TemplateEditorShapeChangeDto
                {
                    Index = index, Data = shownData,
                    Width = width != before.Width ? width : null,
                    Height = height != before.Height ? height : null,
                    FontScale = scale != 1f ? scale : null,
                    TextProperties = textProperties is { Count: > 0 } ? textProperties : null,
                    FontHeightPoints = shape.TypeName == "Text" && shape.FontHeightPoints != before.FontHeightPoints
                        ? shape.FontHeightPoints : null,
                }],
            });
            if (!IsCurrent() || shownData != DisplayData(shape) || width != shape.Width || height != shape.Height
                || scale != _fontScales.GetValueOrDefault(index, 1f)) return;
            ApplyDataPreview(shape, index, preview);
            // Правки панелей не перерисовывают канву после ответа — растр и рамка строки
            // «Текста» применяются здесь (П17.10).
            await InvokeAsync(StateHasChanged);
            // Правки панелей не перерисовывают канву после ответа — растр и рамка строки
            // «Текста» применяются здесь (П17.10).
            await InvokeAsync(StateHasChanged);
        }
        catch (Exception ex)
        {
            if (IsCurrent()) await Notify.Error("Не удалось обновить предпросмотр: " + ex.Message);
        }
        finally
        {
            if (IsCurrent()) _dataPreviewRequests.Remove(shape);
        }
    }

    private static void ApplyDataPreview(TemplateEditorShapeDto shape, int index, TemplatePreviewDto preview)
    {
        shape.RasterPngBase64 = preview.Rasters.GetValueOrDefault(index);
        shape.IsRaster = shape.RasterPngBase64 != null;
        if (preview.RasterSizes.TryGetValue(index, out var size))
        {
            shape.RasterWidthDots = size[0];
            shape.RasterHeightDots = size[1];
        }
        shape.RasterOffsetXDots = preview.RasterOffsets.TryGetValue(index, out var offset) ? offset[0] : 0;
        shape.RasterOffsetYDots = offset?[1] ?? 0;
        if (preview.TextFrames.TryGetValue(index, out var frame))
        {
            shape.TextFrameWidthDots = frame;
        }
    }
}
