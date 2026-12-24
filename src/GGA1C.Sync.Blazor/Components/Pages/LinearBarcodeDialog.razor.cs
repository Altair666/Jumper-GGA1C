using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Templates;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using MudBlazor;
using Volo.Abp;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class LinearBarcodeDialog : IDisposable
{
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = null!;
    [Inject] private IPrintTemplateEditorAppService Editor { get; set; } = null!;
    [Inject] private ILogger<LinearBarcodeDialog> Logger { get; set; } = null!;
    [Inject] private IJSRuntime Js { get; set; } = null!;
    [Parameter] public TemplateEditorAddShapeDto? Location { get; set; }
    [Parameter] public TemplateEditorBarcodeTargetDto? Target { get; set; }
    [Parameter] public TemplateEditorNewBarcodeDto? InitialDraft { get; set; }
    [Parameter] public IReadOnlyList<TestPrintSourceDto> Sources { get; set; } = [];
    [Parameter] public int? BufferId { get; set; }
    [Parameter] public int RecordIndex { get; set; }
    public sealed record Result(TemplateEditorNewBarcodeDto Draft, int? BufferId, int RecordIndex);

    private int? _bufferId;
    private int _recordIndex;
    private string?[]? _record;
    private string?[] _partValues = [];
    private TestPrintSourceDto? CurrentBuffer => Sources.FirstOrDefault(b => b.ClientId == _bufferId);
    [Parameter, EditorRequired] public TemplateEditorDto Template { get; set; } = null!;
    [Parameter] public double UnitsPerDot { get; set; } = 1;
    [Parameter] public string Unit { get; set; } = "точ.";

    private static readonly string[] Tabs = ["Символика штрихкода", "Текст", "Основные настройки"];
    private static readonly string[] Subsets = ["A", "B", "C"];
    private static readonly string[] CheckDigits = Enum.GetNames<CheckDigitType>().Where(n => n != "None").ToArray();
    private static readonly int[] Directions = [0, 90, 180, 270];
    private const int MaxParts = 64;
    private const int CodeLimit = 4096;
    private TemplateEditorBarcodeSettingsDto _settings = new(0, "BottomAndLeft", true, 1, "Arial", 12, 0, "Code39",
        Subset: "A", CheckDigit: "MOD_43", BearerStyle: 2, BearerWidth: 3, QuietZone: 10, GuardHeight: 0,
        IsbtAutoChecksum: true, BoxThickness: 3);
    private (string Family, float Points, int Style) _systemFont = ("Arial", 12, 0);
    private float _builtinPoints = 12;
    private readonly List<TemplateBarcodeDataPartDto> _parts = [new(1, "1234")];
    private float _height = 80, _narrow = 2, _wide = 6;
    private int _selected = -1, _tab;
    private string _search = "", _label = "", _gs1 = "";
    private bool _locked, _print = true, _showRatio, _gs1Open, _fontValid = true, _checking = true, _validated, _disposed;
    private static readonly string[] PartIcons = ["", "text", "serial", "variable", "linkdata", "database", "date", "time"];
    private static readonly int[] InsertOrder = [1, 2, 3, 7, 6, 4, 5];
    private bool _focusPart;
    private int _sourceMenu, _copyGeneration;
    private ElementReference _partInput;
    private double? _ratio;
    private string? _png, _error, _dateFormat, _timeFormat, _clipboardStatus;
    private bool _useDisplayedObjectValue = true;
    private CancellationTokenSource? _preview;

    private BarCodeType Type => Enum.Parse<BarCodeType>(_settings.Symbology!);
    private TemplateBarcodeDataPartDto? SelectedPart => _selected >= 0 ? _parts[_selected] : null;
    private bool CanSetBuiltinSize => _settings.BuiltinFont && _settings.Alignment is "BottomAndLeft" or "TopAndLeft";
    private bool CanApply => _fontValid && !_checking && _validated;
    private bool CanAddGs1 => Type == BarCodeType.EAN128;
    private string Sample => Type is BarCodeType.Code39 or BarCodeType.Code39Extended ? "4321"
        : EzpxBarcodeText.ToDisplay(Type, EzpxBarcodeSymbologies.InsertionData(Type));
    private IEnumerable<TemplateEditorShapeDto> Objects => Template.Shapes
        .Where(s => s.Index != Target?.Index && s.ShowsData && !string.IsNullOrEmpty(s.ItemLabel));
    private IEnumerable<(BarCodeType Type, string Caption)> Symbols => EzpxBarcodeSymbologies.Options
        .Where(x => Normalize(x.Caption).Contains(Normalize(_search), StringComparison.OrdinalIgnoreCase)
            || Normalize(x.Type.ToString()).Contains(Normalize(_search), StringComparison.OrdinalIgnoreCase))
        .OrderBy(x => x.Caption, StringComparer.CurrentCultureIgnoreCase);

    protected override Task OnInitializedAsync()
    {
        _bufferId = BufferId;
        _recordIndex = RecordIndex;
        _record = CurrentBuffer?.Rows.ElementAtOrDefault(_recordIndex)?.PreviewRecord();
        if (InitialDraft is { } draft)
        {
            _settings = draft.Settings;
            if (_settings.BuiltinFont) _builtinPoints = _settings.FontPoints;
            else _systemFont = (_settings.FontFamily, _settings.FontPoints, _settings.FontStyle);
            (_height, _narrow, _wide) = (draft.HeightDots, draft.NarrowDots, draft.WideDots);
            (_label, _locked, _print) = (draft.ItemLabel ?? "", draft.Locked, draft.IsPrint);
            (_dateFormat, _timeFormat, _useDisplayedObjectValue) = (draft.DateFormat, draft.TimeFormat, draft.UseDisplayedObjectValue);
            _parts.Clear();
            _parts.AddRange(draft.Parts ?? [new(1, draft.Data)]);
        }
        else if (Template.Dpi == 300) (_narrow, _wide) = (3, 8);
        return PreviewAsync();
    }

    private async Task PreviewAsync()
    {
        _preview?.Cancel();
        using var request = new CancellationTokenSource();
        _preview = request;
        _checking = true;
        _validated = false;
        _png = _error = null;
        _partValues = [];
        try
        {
            var draft = Draft();
            if (!_fontValid) { _error = "Проверьте размер и начертание шрифта."; return; }
            if (draft.Data.Length == 0) { _error = "Введите данные штрихкода."; return; }
            if (draft.Data.Length > CodeLimit) { _error = "Длина данных не должна превышать 4096 знаков."; return; }
            await Task.Delay(150, request.Token);
            var location = Location;
            var recordValues = _record;
            var preview = Target is { } target
                ? await Editor.PreviewBarcodeEditAsync(new(target, draft, recordValues))
                : await Editor.PreviewNewBarcodeAsync(new TemplateEditorAddShapeDto
                {
                    TemplateId = location!.TemplateId, ExpectedFileHash = location.ExpectedFileHash,
                    Kind = location.Kind, XMm = location.XMm, YMm = location.YMm, BarcodeDraft = draft, PreviewRecord = recordValues,
                });
            if (_disposed || request.IsCancellationRequested) return;
            _png = preview.Png;
            _partValues = preview.PartValues;
            bool record = draft.Parts!.Any(p => p.Kind == 5 && (p.Value.Length <= 2 || !int.TryParse(p.Value.AsSpan(2), out int field)
                || recordValues is not { } row || field >= row.Length || row[field] == null));
            _validated = _png != null || record;
            if (_png == null)
                _error = record ? "Предпросмотр недоступен без строки базы. Значения подставятся при печати."
                    : "Данные не подходят для выбранной символики.";
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (UserFriendlyException ex)
        {
            if (!request.IsCancellationRequested && !_disposed) _error = ex.Message;
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "Не удалось построить предпросмотр нового штрихкода");
            if (!request.IsCancellationRequested && !_disposed) _error = "Не удалось построить предпросмотр.";
        }
        finally
        {
            if (ReferenceEquals(_preview, request)) { _preview = null; _checking = false; }
        }
    }

    private TemplateEditorNewBarcodeDto Draft()
    {
        var parts = _parts.Select(p => p.Kind == 1 ? p with { Value = EzpxBarcodeText.FromDisplay(Type, p.Value) } : p).ToArray();
        var settings = _settings with
        {
            Subset = Type == BarCodeType.Code128Subset ? _settings.Subset : null,
            CheckDigit = EzpxBarcodeProperties.HasCheckDigit(Type) ? _settings.CheckDigit : null,
            BearerStyle = Type == BarCodeType.DUN14 ? _settings.BearerStyle : null,
            BearerWidth = Type == BarCodeType.DUN14 ? _settings.BearerWidth : null,
            QuietZone = Type == BarCodeType.DUN14 ? _settings.QuietZone : null,
            CustomGuardBar = EzpxBarcodeProperties.IsRetail(Type) ? _settings.CustomGuardBar : null,
            GuardHeight = EzpxBarcodeProperties.IsRetail(Type) ? _settings.GuardHeight : null,
            BuiltinFontSize = EzpxBarcodeProperties.HasBuiltinSize(Type) ? _settings.BuiltinFontSize : null,
            BoxThickness = Type == BarCodeType.ISBT ? _settings.BoxThickness : null,
            IsbtAutoChecksum = Type == BarCodeType.ISBT ? _settings.IsbtAutoChecksum : null,
        };
        return new(settings, string.Concat(parts.Select(p => p.Value)), _height, _narrow, _wide, _locked, _print, _label, parts, _dateFormat, _timeFormat, _useDisplayedObjectValue);
    }

    private void Accept()
    {
        if (!CanApply) return;
        _validated = false;
        Dialog.Close(DialogResult.Ok(new Result(Draft(), _bufferId, _recordIndex)));
    }

    public void Dispose() { _disposed = true; _preview?.Cancel(); ResetCopyStatus(); }

    private void SelectTab(int tab)
    {
        _tab = tab;
        ResetCopyStatus();
    }

    private void CloseSourceMenu() => _sourceMenu = 0;
    private Task SetTypeAsync(string name)
    {
        if (!EzpxBarcodeSymbologies.TryParse(name, out var type) || type == Type) return Task.CompletedTask;
        if (EzpxBarcodeDimensions.IsPostal(type))
        {
            (_height, _narrow) = EzpxBarcodeDimensions.PostalSize(Template.Dpi);
            _wide = _narrow;
        }
        else if (EzpxBarcodeDimensions.IsPostal(Type))
        {
            (_height, _narrow, _wide) = Template.Dpi == 300 ? (80, 3, 8) : (80, 2, 6);
        }
        _showRatio = _gs1Open = false;
        ResetCopyStatus();
        var caption = Enum.Parse<CaptionType>(_settings.Alignment);
        var next = _settings with
        {
            Symbology = name,
            Alignment = EzpxBarcodeProperties.AllowsCaption(caption, type) ? _settings.Alignment : EzpxBarcodeProperties.DefaultCaption(type).ToString(),
        };
        if (!EzpxBarcodeProperties.HasFontMode(type)) { next = FontMode(next, true); _fontValid = true; }
        return ChangeAsync(next);
    }

    private Task ChangeAsync(TemplateEditorBarcodeSettingsDto value) { _settings = value; return PreviewAsync(); }
    private Task SetLabelAsync(string value) { _label = value; return PreviewAsync(); }
    private Task SetFontModeAsync(bool builtin)
    {
        _fontValid = true;
        return ChangeAsync(FontMode(_settings, builtin));
    }

    private TemplateEditorBarcodeSettingsDto FontMode(TemplateEditorBarcodeSettingsDto s, bool builtin)
    {
        if (builtin == s.BuiltinFont) return s;
        if (s.BuiltinFont) _builtinPoints = s.FontPoints;
        var f = builtin ? ("Microsoft Sans Serif", _builtinPoints, 0) : _systemFont;
        return s with { BuiltinFont = builtin, FontFamily = f.Item1, FontPoints = f.Item2, FontStyle = f.Item3 };
    }

    private Task SetFontAsync(TemplateEditorBarcodeSettingsDto? value)
    {
        _fontValid = value != null;
        if (value == null) return PreviewAsync();
        _systemFont = (value.FontFamily, value.FontPoints, value.FontStyle);
        return ChangeAsync(_settings with { FontFamily = value.FontFamily, FontPoints = value.FontPoints, FontStyle = value.FontStyle });
    }

    private float Size(BarcodeDimension dimension) => dimension switch { BarcodeDimension.Height => _height, BarcodeDimension.Narrow => _narrow, _ => _wide };
    private Task SetDimensionAsync(BarcodeDimension dimension, float dots)
    {
        switch (dimension)
        {
            case BarcodeDimension.Height: _height = dots; break;
            case BarcodeDimension.Narrow: _narrow = dots; break;
            case BarcodeDimension.Wide: _wide = dots; break;
        }
        return PreviewAsync();
    }

    private double RatioDots => Math.Round(_narrow * (_ratio ?? 0));
    private bool RatioValid => _ratio is >= 0.1 and <= 60 && RatioDots is >= 2 and <= 60;

    private void ToggleRatio()
    {
        _showRatio = !_showRatio;
        if (_showRatio) _ratio = Math.Round(_wide / _narrow, 3);
    }

    private Task ApplyRatioAsync()
    {
        if (!RatioValid) return Task.CompletedTask;
        _showRatio = false;
        return SetDimensionAsync(BarcodeDimension.Wide, (float)RatioDots);
    }

    private static Task SetNumberAsync(ChangeEventArgs args, float min, float max, double scale, Func<float, Task> changed) =>
        double.TryParse(Text(args), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && double.IsFinite(value)
            ? changed((float)Math.Clamp(Math.Round(value / scale), min, max)) : Task.CompletedTask;

    private static string Text(ChangeEventArgs args) => args.Value as string ?? "";
    private static int? Integer(ChangeEventArgs args) => int.TryParse(Text(args), CultureInfo.InvariantCulture, out int n) ? n : null;
    private static string Numeric(double n) => n.ToString("0.###", CultureInfo.InvariantCulture);
    private static string Normalize(string s) => s.Replace("-", "", StringComparison.Ordinal).Replace(" ", "", StringComparison.Ordinal);

    private static string PartIcon(int kind) => kind is >= 1 and <= 7 ? PartIcons[kind] : "datasource";

    private static string PartTitle(int kind) => kind switch
    {
        1 => "Текст", 2 => "Счётчик", 3 => "Переменная", 4 => "Значение объекта", 5 => "Поле базы", 6 => "Дата", 7 => "Время", _ => "",
    };

    private IEnumerable<(string Value, string Name)> SourceOptions(int kind) =>
        (kind == 2 ? Template.Counters : Template.Variables).Select(s => ("^" + s.Split(':', 2)[0], s));

    private string PartCaption(int index)
    {
        var item = _parts[index];
        if (item.Kind == 1) return item.Value;
        var key = item.Kind == 4 ? item.LinkItemLabel : item.Value.TrimStart('^');
        var value = _partValues.ElementAtOrDefault(index);
        if (item.Kind == 5 && _record != null)
            value = _record.ElementAtOrDefault(FieldIndex(item.Value));
        return $"[{key}] {value}";
    }

    private void SelectPart(int index)
    {
        ResetCopyStatus();
        CloseSourceMenu();
        _selected = index;
    }

    private Task OpenPartAsync(int index)
    {
        SelectPart(index);
        if (SelectedPart?.Kind != 5 || _record != null || Sources.Count == 0) return Task.CompletedTask;
        SelectRecord(Sources[0], 0);
        return PreviewAsync();
    }

    private Task EditPart()
    {
        _focusPart = SelectedPart is { Kind: >= 1 and <= 7 };
        return Task.CompletedTask;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_focusPart || SelectedPart == null || _disposed) return;
        _focusPart = false;
        try { await _partInput.FocusAsync(); }
        catch (JSDisconnectedException) { }
    }

    private bool CanAdd(int kind) => _parts.Count < MaxParts && (kind switch
    {
        2 or 3 => SourceOptions(kind).Any(), 4 => Objects.Any(), 5 => Sources.Count > 0 || Template.HasRecordSource, _ => true,
    });

    private Task AddAsync(int kind)
    {
        if (!CanAdd(kind)) return Task.CompletedTask;
        var part = kind switch
        {
            2 or 3 => new(kind, SourceOptions(kind).First().Value),
            4 => ObjectPart(Objects.First()),
            5 => new(kind, "^F00"), 6 => new(kind, "^D"), 7 => new(kind, "^T"),
            _ => new TemplateBarcodeDataPartDto(1, ""),
        };
        if (_parts.Count == 1 && _parts[0] == new TemplateBarcodeDataPartDto(1, "")) _parts.Clear();
        _parts.Add(part);
        if (kind == 5 && _record == null && Sources.Count > 0) SelectRecord(Sources[0], 0);
        SelectPart(_parts.Count - 1);
        return PreviewAsync();
    }

    private static TemplateBarcodeDataPartDto ObjectPart(TemplateEditorShapeDto item) => new(4, item.Data ?? "", item.ItemLabel);
    private Task SetObjectAsync(string label) => Objects.FirstOrDefault(x => x.ItemLabel == label) is { } item
        ? UpdatePartAsync(ObjectPart(item)) : Task.CompletedTask;

    private void LeavePart()
    {
        _selected = -1;
        _focusPart = false;
        CloseSourceMenu();
        if (!_settings.BuiltinFont && !_fontValid) _tab = 1;
    }

    private Task UpdatePartAsync(TemplateBarcodeDataPartDto item)
    {
        if (_selected < 0) return Task.CompletedTask;
        _parts[_selected] = item;
        return PreviewAsync();
    }

    private Task MoveAsync(int delta)
    {
        int target = _selected + delta;
        if (_selected < 0 || target < 0 || target >= _parts.Count) return Task.CompletedTask;
        (_parts[_selected], _parts[target]) = (_parts[target], _parts[_selected]);
        SelectPart(target);
        return PreviewAsync();
    }

    private Task DeleteAsync()
    {
        if (_selected < 0) return Task.CompletedTask;
        _parts.RemoveAt(_selected);
        if (_parts.Count == 0) LeavePart();
        else SelectPart(_parts.Count - 1);
        return PreviewAsync();
    }

    private void ResetCopyStatus()
    {
        ++_copyGeneration;
        _clipboardStatus = null;
    }

    private async Task CopySampleAsync()
    {
        ResetCopyStatus();
        var generation = _copyGeneration;
        string message;
        try
        {
            await Js.InvokeVoidAsync("navigator.clipboard.writeText", Sample);
            message = "Скопировано";
        }
        catch (JSException)
        {
            message = "Буфер обмена недоступен";
        }
        if (generation != _copyGeneration) return;
        _clipboardStatus = message;
        StateHasChanged();
        await Task.Delay(1800);
        if (generation == _copyGeneration) ResetCopyStatus();
    }

    private Task UseSampleAsync()
    {
        // Вставляем образец как текст, не уничтожая настроенные связи и остальные части.
        if (_parts.Count == 1 && _parts[0].Kind == 1) _parts[0] = new(1, Sample);
        else if (_parts.Count < MaxParts) _parts.Add(new(1, Sample));
        return PreviewAsync();
    }

    private static int FieldIndex(string value) => value.Length == 4 && value.StartsWith("^F", StringComparison.Ordinal)
        && int.TryParse(value.AsSpan(2), NumberStyles.None, CultureInfo.InvariantCulture, out var index) ? index : -1;

    private void SelectRecord(TestPrintSourceDto buffer, int index)
    {
        _bufferId = buffer.ClientId;
        _recordIndex = index;
        _record = buffer.Rows[index].PreviewRecord();
    }

    private Task ChangeBufferAsync(ChangeEventArgs args)
    {
        if (Sources.FirstOrDefault(b => b.ClientId == Integer(args)) is not { } buffer) return Task.CompletedTask;
        SelectRecord(buffer, 0);
        return PreviewAsync();
    }

    private Task ChangeRecordAsync(ChangeEventArgs args)
    {
        if (Integer(args) is not { } index || CurrentBuffer is not { } buffer || index < 0 || index >= buffer.Rows.Count)
            return Task.CompletedTask;
        SelectRecord(buffer, index);
        return PreviewAsync();
    }

    private int MaxField => Template.HasRecordSource ? EzpxLabel.MaxField : TestPrintRowDto.Columns.Count - 1;
    private Task SetFieldAsync(TemplateBarcodeDataPartDto part, ChangeEventArgs args) => Integer(args) is { } field
        ? UpdatePartAsync(part with { Value = $"^F{Math.Clamp(field, 0, MaxField):D2}" }) : Task.CompletedTask;

    private static (string Value, string Name)[] ClockOptions(int kind) => kind == 6
        ? [("%y", "Год"), ("%m", "Месяц"), ("%d", "День")]
        : [("%H", "Часы"), ("%M", "Минуты"), ("%S", "Секунды")];

    private Task SetClockPatternAsync(int kind, string value)
    {
        if (kind == 6) _dateFormat = value.Length == 0 ? null : value;
        else _timeFormat = value.Length == 0 ? null : value;
        return PreviewAsync();
    }

    private static string ClockFormat(TemplateBarcodeDataPartDto part) => part.Value.Length >= 4 && part.Value[2] == '%' ? part.Value[2..4] : "";
    private static int ClockOffset(TemplateBarcodeDataPartDto part)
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

    private Task SetClockAsync(TemplateBarcodeDataPartDto part, string format, int offset)
    {
        int max = part.Kind == 6 ? 9999 : 59999;
        int amount = Math.Abs(Math.Clamp(offset, -max, max));
        string signed = offset < 0 ? "-" : "+";
        string suffix = amount == 0 ? "" : part.Kind == 6 ? $"{signed}{amount:D4}.00" : $"{signed}{amount / 60:D3}.{amount % 60:D2}";
        return UpdatePartAsync(part with { Value = (part.Kind == 6 ? "^D" : "^T") + format + suffix });
    }

    private void OpenGs1()
    {
        _gs1 = string.Concat(_parts.Where(p => p.Kind == 1).Select(p => p.Value));
        _gs1Open = true;
    }

    private string[] SplitGs1()
    {
        var parts = EzpxGs1Text.Split(EzpxBarcodeText.FromDisplay(Type, _gs1));
        return parts.Length <= MaxParts ? parts : [];
    }

    private Task ApplyGs1Async()
    {
        var pieces = SplitGs1();
        if (pieces.Length == 0) return Task.CompletedTask;
        _parts.Clear();
        _parts.AddRange(pieces.Select(v => new TemplateBarcodeDataPartDto(1, EzpxBarcodeText.ToDisplay(Type, v))));
        _gs1Open = false;
        LeavePart();
        return PreviewAsync();
    }
}
