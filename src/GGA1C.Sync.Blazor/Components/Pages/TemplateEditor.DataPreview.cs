using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Raster;
using GGA1C.Sync.Templates;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TemplateEditor
{
    private readonly Dictionary<TemplateEditorShapeDto, object> _dataPreviewRequests = new();

    private static bool CanRefreshDataPreview(TemplateEditorShapeDto shape) =>
        shape.TypeName is "BarCode" or "WindowText" or "WindowTextBox" or "GdiWindowTextBox"
        || TwoDBarcode.IsTwoD(shape.TypeName);

    private string? PanelData(TemplateEditorShapeDto shape)
    {
        var data = shape.HasLinkedData ? DisplayData(shape) : shape.Data;
        return shape.BarcodeSettings is { } barcode && data != null ? EzpxBarcodeText.ToDisplay(BarcodeType(barcode), data) : data;
    }

    private async Task SetSelectedDataAsync(string? value)
    {
        if (Selected is not { ShowsData: true, HasLinkedData: false } shape) return;
        var data = value ?? "";
        if (shape.BarcodeSettings is { } barcode) data = EzpxBarcodeText.FromDisplay(BarcodeType(barcode), data);
        if (shape.Data == data) return;
        shape.Data = data;
        // Векторный текст меняется сразу при рендере Razor. Растр нужен также для штрихкода,
        // который сейчас показывался заглушкой (пустые/некодируемые данные).
        if (CanRefreshDataPreview(shape)) await RefreshDataPreviewAsync(shape, debounce: true);
    }

    private TemplateEditorShapeChangeDto BuildDataPreviewChange(TemplateEditorShapeDto shape, bool forRotation = false)
    {
        var before = _savedShapes[shape.Index];
        var textProperties = ChangedTextProperties(shape, before);
        // Серверный предпросмотр стартует с сохранённого файла. При повороте отправляем целевое
        // направление явно (даже если совпало с сохранённым) и не шлём X/Y от прошлого центрирования:
        // сервер сам выставит центрированные X/Y под этот угол и вернёт их в Positions.
        if (forRotation && EzpxTextProperties.IsWindowsText(shape.TypeName) && shape.WindowsDirection is { } rotDir)
        {
            textProperties["WindowsDirection"] = rotDir;
        }
        var twoDProperties = TwoDBarcode.IsTwoD(shape.TypeName) ? ChangedTwoDProperties(shape, before) : new Dictionary<string, string>();
        var scale = _fontScales.GetValueOrDefault(shape.Index, 1f);
        return new TemplateEditorShapeChangeDto
        {
            Index = shape.Index, Data = shape.HasLinkedData ? null : DisplayData(shape),
            X = EzpxTextProperties.IsWindowsText(shape.TypeName) && !forRotation && shape.X != before.X ? shape.X : null,
            Y = EzpxTextProperties.IsWindowsText(shape.TypeName) && !forRotation && shape.Y != before.Y ? shape.Y : null,
            Width = shape.Width != before.Width ? shape.Width : null,
            Height = shape.Height != before.Height ? shape.Height : null,
            BarcodeNarrowDots = shape.BarcodeNarrowDots != before.BarcodeNarrowDots ? shape.BarcodeNarrowDots : null,
            BarcodeSettings = shape.BarcodeSettings != before.BarcodeSettings ? shape.BarcodeSettings : null,
            FontScale = scale != 1f ? scale : null,
            TextProperties = textProperties.Count > 0 ? textProperties : null,
            TwoDProperties = twoDProperties.Count > 0 ? twoDProperties : null,
            FontHeightPoints = shape.TypeName == "Text" && shape.FontHeightPoints != before.FontHeightPoints
                ? shape.FontHeightPoints : null,
        };
    }

    private async Task RefreshDataPreviewAsync(TemplateEditorShapeDto shape, bool debounce = false, bool forRotation = false)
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
            var change = BuildDataPreviewChange(shape, forRotation);
            var x = shape.X;
            var y = shape.Y;
            var width = shape.Width;
            var height = shape.Height;
            var narrow = shape.BarcodeNarrowDots;
            var barcodeSettings = shape.BarcodeSettings;
            var scale = _fontScales.GetValueOrDefault(index, 1f);
            var preview = await EditorService.RenderPreviewAsync(new TemplateEditorChangesDto
            {
                TemplateId = model.TemplateId,
                ExpectedFileHash = model.FileHash,
                Changes = [change],
                PreviewRecord = BarcodePreviewRecord(),
            });
            if (!IsCurrent() || shownData != DisplayData(shape) || width != shape.Width || height != shape.Height
                || narrow != shape.BarcodeNarrowDots || barcodeSettings != shape.BarcodeSettings
                || scale != _fontScales.GetValueOrDefault(index, 1f)
                || change.X.HasValue && x != shape.X || change.Y.HasValue && y != shape.Y) return;
            ApplyDataPreview(shape, index, preview);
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
        if (preview.Positions.TryGetValue(index, out var pos) && pos.Length >= 2)
        {
            shape.X = pos[0];
            shape.Y = pos[1];
        }
        if (preview.TextFrames.TryGetValue(index, out var frame))
        {
            shape.TextFrameWidthDots = frame;
        }
        if (preview.TextMetrics.TryGetValue(index, out var tm) && tm.Length >= 5)
        {
            shape.TextEmDots = tm[0];
            shape.TextBaselineDots = tm[1];
            shape.TextLineStepDots = tm[2];
            shape.TextScaleX = tm[3];
            shape.TextScaleY = tm[4];
        }
    }
}
