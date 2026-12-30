using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Templates;

namespace GGA1C.Sync.Blazor.Components.Pages;

public sealed record SymbologyItem(string Value, string Caption);

/// <summary>Единое состояние и логика дерева частей («Содержимое данных») и редактора части
/// для всех окон настроек (1D, 2D, текст). Не копировать в отдельные диалоги.</summary>
public sealed class SettingsDataPanel
{
    private static readonly string[] PartIcons =
        ["", "text", "serial", "variable", "linkdata", "database", "date", "time"];

    public static readonly int[] InsertOrder = [1, 2, 3, 7, 6, 4, 5];

    public List<TemplateBarcodeDataPartDto> Parts { get; }
    public TemplateEditorDto Template { get; }
    public int ExcludeShapeIndex { get; }

    public IReadOnlyList<TestPrintSourceDto> Sources { get; set; } = [];
    public int? BufferId { get; private set; }
    public int RecordIndex { get; private set; }
    public string?[]? Record { get; private set; }
    public string?[]? PartValues { get; set; }
    public string? DateFormat { get; set; }
    public string? TimeFormat { get; set; }
    public bool UseDisplayedValue { get; set; } = true;

    public int SelectedIndex { get; private set; } = -1;
    public bool FocusRequested { get; private set; }

    public Func<Task>? Preview { get; set; }
    public Action? LeftPart { get; set; }

    public SettingsDataPanel(List<TemplateBarcodeDataPartDto> parts, TemplateEditorDto template, int excludeShapeIndex)
    {
        Parts = parts;
        Template = template;
        ExcludeShapeIndex = excludeShapeIndex;
    }

    public TemplateBarcodeDataPartDto? SelectedPart =>
        SelectedIndex >= 0 && SelectedIndex < Parts.Count ? Parts[SelectedIndex] : null;

    public TestPrintSourceDto? CurrentBuffer => Sources.FirstOrDefault(b => b.ClientId == BufferId);

    public IEnumerable<TemplateEditorShapeDto> Objects => Template.Shapes
        .Where(s => s.Index != ExcludeShapeIndex && s.ShowsData && !string.IsNullOrEmpty(s.ItemLabel));

    public void InitBuffer(int? bufferId, int recordIndex, string?[]? fallbackRecord = null)
    {
        BufferId = bufferId;
        RecordIndex = recordIndex;
        Record = CurrentBuffer?.Rows.ElementAtOrDefault(RecordIndex)?.PreviewRecord() ?? fallbackRecord;
    }

    public static string PartIcon(int kind) => kind is >= 1 and <= 7 ? PartIcons[kind] : "datasource";

    public static string PartTitle(int kind) => kind switch
    {
        1 => "Текст", 2 => "Счётчик", 3 => "Переменная", 4 => "Значение объекта",
        5 => "Поле базы", 6 => "Дата", 7 => "Время", _ => "",
    };

    public string PartCaption(int index)
    {
        var item = Parts[index];
        if (item.Kind == 1) return (item.Value ?? "").Replace("\r\n", "<\\n>").Replace("\n", "<\\n>");
        var key = item.Kind == 4 ? item.LinkItemLabel : item.Value.TrimStart('^');
        var value = PartValues is { } values && index < values.Length ? values[index] : null;
        if (item.Kind == 5 && Record != null)
            value = Record.ElementAtOrDefault(FieldIndex(item.Value));
        return $"[{key}] {value}";
    }

    public IEnumerable<(string Value, string Name)> SourceOptions(int kind) =>
        (kind == 2 ? Template.Counters : Template.Variables).Select(s => ("^" + s.Split(':', 2)[0], s));

    public IEnumerable<(string Value, string Name)> SourceSelectOptions(TemplateBarcodeDataPartDto part)
    {
        var options = SourceOptions(part.Kind).ToList();
        if (!string.IsNullOrEmpty(part.Value) && options.All(o => o.Value != part.Value))
            options.Insert(0, (part.Value, part.Value));
        return options;
    }

    public IEnumerable<(string Value, string Name)> ObjectOptions(TemplateBarcodeDataPartDto part)
    {
        var options = Objects.Select(o => (Value: o.ItemLabel, Name: o.ItemLabel)).ToList();
        if (!string.IsNullOrEmpty(part.LinkItemLabel) && options.All(o => o.Value != part.LinkItemLabel))
            options.Insert(0, (part.LinkItemLabel!, part.LinkItemLabel!));
        return options;
    }

    public bool CanAdd(int kind) => Parts.Count < BarcodeDataParts.MaxParts && (kind switch
    {
        2 or 3 => SourceOptions(kind).Any(),
        4 => Objects.Any(),
        5 => Sources.Count > 0 || Template.HasRecordSource,
        _ => true,
    });

    public Task OpenPartAsync(int index)
    {
        SelectPart(index);
        if (SelectedPart?.Kind != 5 || Record != null || Sources.Count == 0) return Task.CompletedTask;
        SelectRecord(Sources[0], 0);
        return PreviewAsync();
    }

    public void SelectPart(int index)
    {
        if (index < -1 || index >= Parts.Count) return;
        SelectedIndex = index;
    }

    public void LeavePart()
    {
        SelectedIndex = -1;
        FocusRequested = false;
        LeftPart?.Invoke();
    }

    public void EditPart()
    {
        FocusRequested = SelectedPart is { Kind: >= 1 and <= 7 };
    }

    public bool ConsumeFocusRequest()
    {
        bool value = FocusRequested;
        FocusRequested = false;
        return value;
    }

    public Task AddAsync(int kind)
    {
        if (!CanAdd(kind)) return Task.CompletedTask;
        var part = kind switch
        {
            2 or 3 => new TemplateBarcodeDataPartDto(kind, SourceOptions(kind).First().Value),
            4 => ObjectPart(Objects.First()),
            5 => new TemplateBarcodeDataPartDto(kind, "^F00"),
            6 => new TemplateBarcodeDataPartDto(kind, "^D"),
            7 => new TemplateBarcodeDataPartDto(kind, "^T"),
            _ => new TemplateBarcodeDataPartDto(1, ""),
        };
        if (Parts.Count == 1 && Parts[0] == new TemplateBarcodeDataPartDto(1, "")) Parts.Clear();
        Parts.Add(part);
        if (kind == 5 && Record == null && Sources.Count > 0) SelectRecord(Sources[0], 0);
        SelectPart(Parts.Count - 1);
        return PreviewAsync();
    }

    public Task MoveAsync(int delta)
    {
        int target = SelectedIndex + delta;
        if (SelectedIndex < 0 || target < 0 || target >= Parts.Count) return Task.CompletedTask;
        (Parts[SelectedIndex], Parts[target]) = (Parts[target], Parts[SelectedIndex]);
        SelectedIndex = target;
        return PreviewAsync();
    }

    public Task DeleteAsync()
    {
        if (SelectedIndex < 0 || SelectedIndex >= Parts.Count) return Task.CompletedTask;
        Parts.RemoveAt(SelectedIndex);
        if (Parts.Count == 0)
        {
            Parts.Add(new TemplateBarcodeDataPartDto(1, ""));
            LeavePart();
        }
        else
        {
            SelectedIndex = Math.Min(SelectedIndex, Parts.Count - 1);
        }
        return PreviewAsync();
    }

    public Task UpdateSelectedAsync(TemplateBarcodeDataPartDto item)
    {
        if (SelectedIndex < 0 || SelectedIndex >= Parts.Count) return Task.CompletedTask;
        Parts[SelectedIndex] = item;
        return PreviewAsync();
    }

    public Task SetObjectAsync(string label) =>
        Objects.FirstOrDefault(x => x.ItemLabel == label) is { } item
            ? UpdateSelectedAsync(ObjectPart(item)) : Task.CompletedTask;

    public Task SetUseDisplayedAsync(bool value)
    {
        UseDisplayedValue = value;
        return PreviewAsync();
    }

    public Task SelectFieldAsync(string field)
    {
        var part = SelectedPart;
        return part != null ? UpdateSelectedAsync(part with { Value = field }) : Task.CompletedTask;
    }

    public Task SetFieldNumberAsync(TemplateBarcodeDataPartDto part, string raw) =>
        int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var field)
            ? UpdateSelectedAsync(part with { Value = $"^F{Math.Clamp(field, 0, MaxField):D2}" })
            : Task.CompletedTask;

    public int MaxField => Template.HasRecordSource ? EzpxLabel.MaxField : TestPrintRowDto.Columns.Count - 1;

    public Task ChangeBufferAsync(string raw)
    {
        if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
            && Sources.FirstOrDefault(b => b.ClientId == id) is { } buffer)
        {
            SelectRecord(buffer, 0);
            return PreviewAsync();
        }
        return Task.CompletedTask;
    }

    public Task ChangeRecordAsync(string raw)
    {
        if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var index)
            && CurrentBuffer is { } buffer && index >= 0 && index < buffer.Rows.Count)
        {
            SelectRecord(buffer, index);
            return PreviewAsync();
        }
        return Task.CompletedTask;
    }

    public void SelectRecord(TestPrintSourceDto buffer, int index)
    {
        BufferId = buffer.ClientId;
        RecordIndex = index;
        Record = buffer.Rows[index].PreviewRecord();
    }

    public string ClockPattern(int kind) => (kind == 6 ? DateFormat : TimeFormat) ?? "";

    public Task SetClockPatternAsync(int kind, string value)
    {
        if (kind == 6) DateFormat = value.Length == 0 ? null : value;
        else TimeFormat = value.Length == 0 ? null : value;
        return PreviewAsync();
    }

    public Task SetClockAsync(TemplateBarcodeDataPartDto part, string format, int offset)
    {
        int max = part.Kind == 6 ? 9999 : 59999;
        int amount = Math.Abs(Math.Clamp(offset, -max, max));
        string signed = offset < 0 ? "-" : "+";
        string suffix = amount == 0 ? "" : part.Kind == 6
            ? $"{signed}{amount:D4}.00" : $"{signed}{amount / 60:D3}.{amount % 60:D2}";
        return UpdateSelectedAsync(part with { Value = (part.Kind == 6 ? "^D" : "^T") + format + suffix });
    }

    private Task PreviewAsync() => Preview?.Invoke() ?? Task.CompletedTask;

    private static TemplateBarcodeDataPartDto ObjectPart(TemplateEditorShapeDto item) =>
        new(4, item.Data ?? "", item.ItemLabel);

    private static int FieldIndex(string value) => value.Length == 4 && value.StartsWith("^F", StringComparison.Ordinal)
        && int.TryParse(value.AsSpan(2), NumberStyles.None, CultureInfo.InvariantCulture, out var index) ? index : -1;

    public static (string Value, string Name)[] ClockOptions(int kind) => kind == 6
        ? [("%y", "Год"), ("%m", "Месяц"), ("%d", "День")]
        : [("%H", "Часы"), ("%M", "Минуты"), ("%S", "Секунды")];

    public static string ClockFormat(TemplateBarcodeDataPartDto part) =>
        part.Value.Length >= 4 && part.Value[2] == '%' ? part.Value[2..4] : "";

    public static int ClockOffset(TemplateBarcodeDataPartDto part)
    {
        var format = ClockFormat(part);
        var start = 2 + format.Length;
        if (part.Value.Length <= start || part.Value[start] is not ('+' or '-')) return 0;
        var pieces = part.Value[(start + 1)..].Split('.');
        if (pieces.Length != 2 || !int.TryParse(pieces[0], NumberStyles.None, CultureInfo.InvariantCulture, out int leading)
            || !int.TryParse(pieces[1], NumberStyles.None, CultureInfo.InvariantCulture, out int trailing)
            || leading > 9999 || trailing > 59) return 0;
        return (part.Value[start] == '-' ? -1 : 1) * (part.Kind == 6 ? leading : leading * 60 + trailing);
    }
}
