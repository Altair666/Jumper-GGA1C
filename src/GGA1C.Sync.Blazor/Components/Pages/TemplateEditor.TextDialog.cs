using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Templates;
using MudBlazor;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TemplateEditor
{
    /// <summary>Двойной клик по текстовому объекту на канве: окно настроек текста с вкладками GoLabel II
    /// и тем же правым блоком данных/предпросмотра, что у штрихкодов. Без сохранения шаблона до «ОК».</summary>
    private async Task OnTextShapeDoubleClickedDialogAsync(int index)
    {
        if (Busy || SettingsOpen || _textDetailsOpen || _pendingAddKind != null || Model is not { } model
            || model.Shapes.FirstOrDefault(s => s.Index == index) is not { } shape || !IsTextBlock(shape))
            return;

        _textDetailsOpen = true;
        Busy = true;
        try
        {
            await OnShapeClicked(index, false);
            var target = new TemplateEditorBarcodeTargetDto(model.TemplateId, index, model.FileHash);
            var original = await EditorService.OpenTextAsync(target);
            if (Model != model) return;

            // Несохранённые правки боковой панели этого объекта подхватываем в черновик диалога;
            // черновики остальных объектов в диалог не попадают и остаются нетронутыми.
            var merged = new Dictionary<string, string>(original.Values, StringComparer.Ordinal);
            string data = original.Data;
            var parts = original.Parts;

            if (_savedShapes.TryGetValue(index, out var before))
            {
                foreach (var pair in ChangedTextProperties(shape, before))
                    ApplySidePanelTextChange(merged, shape.TypeName, pair.Key, pair.Value, merged.GetValueOrDefault("Alignment"));

                if (shape.Data != before.Data && !shape.HasLinkedData && shape.Data != original.Data)
                {
                    data = shape.Data;
                    parts = BarcodeDataParts.Split(shape.Data)
                        .Select(p => new TemplateBarcodeDataPartDto(p.Kind, p.Value, p.LinkItemLabel)).ToList();
                }
                if (shape.Bold != before.Bold) merged["Bold"] = BoolText(shape.Bold);
                if (shape.Italic != before.Italic) merged["Italic"] = BoolText(shape.Italic);
                if (shape.Underline != before.Underline) merged["Underline"] = BoolText(shape.Underline);
                if (shape.TextAlign != before.TextAlign && shape.TextAlign is "Left" or "Center" or "Right")
                    merged["TextAlign"] = shape.TextAlign;
                if (shape.FontFamily != before.FontFamily && !string.IsNullOrWhiteSpace(shape.FontFamily))
                    merged["FontFamily"] = shape.FontFamily;
            }

            merged.TryAdd("Bold", BoolText(shape.Bold));
            merged.TryAdd("Italic", BoolText(shape.Italic));
            merged.TryAdd("Underline", BoolText(shape.Underline));
            merged.TryAdd("Strikeout", "false");
            merged["FontStyle"] = (merged["Bold"], merged["Italic"]) switch
            {
                ("true", "true") => "Bold Italic",
                ("true", "false") => "Bold",
                ("false", "true") => "Italic",
                _ => "Regular",
            };

            var initial = original with
            {
                Data = data,
                ItemLabel = shape.ItemLabel,
                Locked = shape.Locked,
                IsPrint = shape.IsPrint,
                Values = merged,
                Parts = parts,
            };

            var dialog = await DialogService.ShowAsync<TextObjectDetailsDialog>(
                TextDialogProperties.FormTitle(shape.TypeName),
                new DialogParameters<TextObjectDetailsDialog>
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

            if (await dialog.Result is not { Canceled: false, Data: TemplateEditorTextDraftDto draft }
                || Model != model)
                return;

            var saved = await EditorService.UpdateTextAsync(target, draft, BarcodePreviewRecord());
            if (Model != model || saved.FileHash == model.FileHash) return;

            // Свежая модель сервера, но черновики остальных объектов и несохранённый перенос этого — сохраняются.
            var previousShapes = model.Shapes.ToArray();
            var posX = shape.X;
            var posY = shape.Y;
            var posRotation = shape.RotationDegrees;
            var posWinDirection = shape.WindowsDirection;
            AdoptObjectModel(saved);

            foreach (var old in previousShapes)
            {
                if (old.Index == index) continue;
                var at = Model.Shapes.FindIndex(s => s.Index == old.Index);
                if (at >= 0) Model.Shapes[at] = old;
            }
            if (Model.Shapes.FirstOrDefault(s => s.Index == index) is { } fresh
                && fresh.RotationDegrees == posRotation && fresh.WindowsDirection == posWinDirection)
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
            _textDetailsOpen = false;
            await InvokeAsync(StateHasChanged);
        }
    }

    private static string BoolText(bool value) => value ? "true" : "false";

    private static void ApplySidePanelTextChange(Dictionary<string, string> values, string typeName,
        string key, string value, string? currentAlign)
    {
        switch (key)
        {
            case "Direction":
                // Углы в градусах боковой панели -> значение Direction, аналогично повороту на панели.
                string enumName = value switch
                {
                    "90" => "Angle90",
                    "180" => "Angle180",
                    "270" => "Angle270",
                    _ => "Angle0",
                };
                values["Direction"] = enumName;
                break;
            case "WindowsDirection":
                values["Direction"] = value;
                break;
            case "FontWidthRatio":
                values["FontRatio"] = value;
                break;
            case "bSpaceCropping":
                values["SpaceCropping"] = value;
                break;
            case "Bounding":
            case "Alignment":
                values[key] = value;
                string align = values.GetValueOrDefault("Alignment", currentAlign ?? "Left");
                string bounding = values.GetValueOrDefault("Bounding", "Top");
                values["AlignmentGrid"] = align + bounding;
                break;
            default:
                values[key] = value;
                if (key == "FontWidth" && values.GetValueOrDefault("FontType") == FontSource.TrueType_Font.ToString()
                    && float.TryParse(value, out var fw) && float.TryParse(values.GetValueOrDefault("FontHeight"), out var fh)
                    && Math.Abs(fw - fh) > 0.01f)
                    values["NormalRatio"] = "false";
                break;
        }
    }
}
