using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Templates;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using MudBlazor;
using TwoDProps = GGA1C.Sync.Printing.GoLabel.Ezpx.TwoDProperties;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TwoDBarcodeDialog : IDisposable
{
    private const int MaxDataLength = 4096;
    private const long MaxLogoBytes = 2 * 1024 * 1024;
    private static readonly string[] PartIcons = ["", "text", "serial", "variable", "linkdata", "database", "date", "time"];
    private static readonly int[] InsertOrder = [1, 2, 3, 7, 6, 4, 5];

    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = null!;
    [Inject] private IPrintTemplateEditorAppService Editor { get; set; } = null!;
    [Inject] private IJSRuntime Js { get; set; } = null!;

    [Parameter, EditorRequired] public TemplateEditorDto Template { get; set; } = null!;
    [Parameter, EditorRequired] public TemplateEditorBarcodeTargetDto Target { get; set; } = null!;
    [Parameter, EditorRequired] public TemplateEditorTwoDDraftDto InitialDraft { get; set; } = null!;
    [Parameter, EditorRequired] public string TypeName { get; set; } = "";
    [Parameter] public string?[]? PreviewRecord { get; set; }
    [Parameter] public IReadOnlyList<TestPrintSourceDto> Sources { get; set; } = [];
    [Parameter] public int? BufferId { get; set; }
    [Parameter] public int RecordIndex { get; set; }
    [Parameter] public double UnitsPerDot { get; set; } = 1;
    [Parameter] public string Unit { get; set; } = "точ.";

    private Dictionary<string, string> _props = new(StringComparer.Ordinal);
    private readonly List<TemplateBarcodeDataPartDto> _parts = [new(1, "")];
    private string?[]? _partValues;
    private string?[]? _record;
    private int? _bufferId;
    private int _recordIndex;
    private string _label = "";
    private int _rotation;
    private bool _locked;
    private bool _print = true;
    private string? _logo;
    private string? _dateFormat;
    private string? _timeFormat;
    private bool _useDisplayedValue = true;
    private string _sample = "";
    private string _tab = "sym";
    private int _selected = -1;
    private int _sourceMenu;
    private string? _clipboardStatus;
    private int _copyGeneration;
    private bool _focusPart;
    private ElementReference _partInput;

    // Поля вкладки Digital Link (UC_DigitalLink в GoLabel II).
    private string _dlResolver = DigitalLinkBuilder.DefaultResolver;
    private string _dlAi = "01";
    private string _dlPrimary = "";
    private string _dlAi22 = "";
    private string _dlAi10 = "";
    private string _dlAi21 = "";
    private string _dlAi254 = "";
    private (string Key, string Value)[] _dlAttrs = NewAttrRows();

    private string? _png;
    private bool _isValid;
    private bool _isError;
    private bool _checking;
    private string _message = "";
    private bool _disposed;
    private CancellationTokenSource? _preview;

    private bool CanApply => !_checking && _isValid && !_disposed;
    private IReadOnlyList<TwoDDialogTab> Tabs => TwoDProps.DialogTabs(TypeName);
    private TemplateBarcodeDataPartDto? SelectedPart => _selected >= 0 && _selected < _parts.Count ? _parts[_selected] : null;
    private TestPrintSourceDto? CurrentBuffer => Sources.FirstOrDefault(b => b.ClientId == _bufferId);

    private bool IsDigitalLink => TypeName is "QRCode" or "DataMatrix" && _props.GetValueOrDefault("DigitalLink") == "true";
    private bool HasToAscii => TypeName is "Aztec" or "Pdf417" or "DataMatrix" or "QRCode" or "MicroPdf417";

    private static int Ai22MaxLength => DigitalLinkBuilder.MaxLengthOf("22");
    private static int Ai10MaxLength => DigitalLinkBuilder.MaxLengthOf("10");
    private static int Ai21MaxLength => DigitalLinkBuilder.MaxLengthOf("21");
    private static int Ai254MaxLength => DigitalLinkBuilder.MaxLengthOf("254");

    private string WholeData => string.Concat(_parts.Select(p => p.Value));

    private IEnumerable<TemplateEditorShapeDto> Objects => Template.Shapes
        .Where(s => s.Index != Target.Index && s.ShowsData && !string.IsNullOrEmpty(s.ItemLabel));

    protected override async Task OnInitializedAsync()
    {
        _parts.Clear();
        var initialParts = InitialDraft.Parts is { Count: > 0 } list
            ? list
            : BarcodeDataParts.Split(InitialDraft.Data).Select(ToDto).ToArray();
        _parts.AddRange(initialParts);

        _props = new Dictionary<string, string>(InitialDraft.Properties ?? new Dictionary<string, string>(), StringComparer.Ordinal);
        _label = InitialDraft.ItemLabel ?? "";
        _rotation = InitialDraft.Rotation is 0 or 90 or 180 or 270 ? InitialDraft.Rotation : 0;
        _locked = InitialDraft.Locked;
        _print = InitialDraft.IsPrint;
        _logo = InitialDraft.LogoBase64;
        _dateFormat = InitialDraft.DateFormat;
        _timeFormat = InitialDraft.TimeFormat;
        _useDisplayedValue = InitialDraft.UseDisplayedObjectValue;
        _sample = TwoDProps.SampleData(TypeName, _props);
        _tab = Tabs[0].Id;

        _bufferId = BufferId;
        _recordIndex = RecordIndex;
        _record = CurrentBuffer?.Rows.ElementAtOrDefault(_recordIndex)?.PreviewRecord() ?? PreviewRecord;

        if (IsDigitalLink) LoadDigitalLinkFromData(regenerateData: true);

        await PreviewAsync();
    }

    private static TemplateBarcodeDataPartDto ToDto(BarcodeDataPart p) => new(p.Kind, p.Value, p.LinkItemLabel);

    private TemplateEditorTwoDDraftDto CurrentDraft() => new(
        WholeData, new Dictionary<string, string>(_props, StringComparer.Ordinal), _rotation, _label, _locked, _print, _logo,
        _parts.ToArray(), _dateFormat, _timeFormat, _useDisplayedValue);

    // ── Вкладки и поля GoLabel ─────────────────────────────────────────────

    private TwoDFieldSpec ByKey(string key) =>
        TwoDProps.FieldsFor(TypeName).First(f => f.Key == key);

    private IEnumerable<TwoDFieldOption> SelectOptions(TwoDFieldSpec f)
    {
        var options = f.EffectiveOptions(_props).ToList();
        var current = Raw(f);
        if (!string.IsNullOrEmpty(current) && options.All(o => o.Value != current))
            options.Add(new TwoDFieldOption(current, current));
        return options;
    }

    private string Raw(TwoDFieldSpec f) => _props.TryGetValue(f.Key, out var v) ? v : f.DefaultValue;
    private bool IsTrue(TwoDFieldSpec f) => Raw(f) == "true";
    private static string AriaBool(bool v) => v ? "true" : "false";
    private bool IsDisabled(TwoDFieldSpec f) => !f.IsEnabled(_props);
    private double Scale(TwoDFieldSpec f) => f.InDots ? (UnitsPerDot > 0 ? UnitsPerDot : 1) : 1;
    private double NumericValue(TwoDFieldSpec f) =>
        double.TryParse(Raw(f), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v * Scale(f) : f.Min * Scale(f);
    private string NumText(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    private string StepText(TwoDFieldSpec f) => f.InDots ? NumText(Scale(f)) : "1";
    private static string Text(ChangeEventArgs e) => e.Value?.ToString() ?? "";

    private void OnLockedChanged(bool value) { _locked = value; }

    private void OnNoPrintChanged(bool value) { _print = !value; }

    private Task OnBuiltinFontSwitch(bool value) => SetFieldAsync("bBuiltinFont", value ? "true" : "false");

    private Task OnSystemFontSwitch(bool value) => SetFieldAsync("bBuiltinFont", value ? "false" : "true");

    private TemplateEditorBarcodeSettingsDto CaptionFontDraft
    {
        get
        {
            var (family, points, style) = TwoDProps.CaptionFontValues(_props.GetValueOrDefault("CaptionFontCmd"));
            return new TemplateEditorBarcodeSettingsDto(0, "BottomAndLeft", false, 0f, family, points, style);
        }
    }

    private string CaptionFontPickerKey
    {
        get
        {
            var d = CaptionFontDraft;
            return $"{d.FontFamily}|{d.FontPoints}|{d.FontStyle}";
        }
    }

    private async Task OnCaptionFontPickerChanged(TemplateEditorBarcodeSettingsDto? settings)
    {
        if (settings == null || IsBuiltinFont) return;
        await SetFieldAsync("CaptionFontCmd", TwoDProps.MakeCaptionFontCmd(settings.FontFamily, settings.FontPoints, settings.FontStyle));
    }

    private Task OnFieldBool(TwoDFieldSpec f, ChangeEventArgs e) =>
        SetFieldAsync(f.Key, e.Value is true ? "true" : "false");

    private Task OnSwitchChanged(TwoDFieldSpec f, bool value)
    {
        if (f.Key == "DigitalLink")
        {
            SetPropsValue(f.Key, value ? "true" : "false");
            if (value) LoadDigitalLinkFromData(regenerateData: true);
            return PreviewAsync();
        }
        return SetFieldAsync(f.Key, value ? "true" : "false");
    }

    private void SetPropsValue(string key, string value)
    {
        try
        {
            _props = TwoDProps.WithValue(TypeName, _props, key, value);
        }
        catch (InvalidOperationException ex)
        {
            _isValid = false;
            _isError = true;
            _message = ex.Message;
        }
    }

    private Task OnFieldSelect(TwoDFieldSpec f, ChangeEventArgs e) => SetFieldAsync(f.Key, Text(e));

    private Task OnFieldText(TwoDFieldSpec f, ChangeEventArgs e) => SetFieldAsync(f.Key, Text(e));

    private Task OnFieldNumber(TwoDFieldSpec f, ChangeEventArgs e)
    {
        if (!double.TryParse(Text(e), NumberStyles.Float, CultureInfo.InvariantCulture, out var value)) return Task.CompletedTask;
        var dots = f.InDots
            ? (int)Math.Clamp(Math.Round(value / Scale(f), MidpointRounding.AwayFromZero), (int)f.Min, (int)f.Max)
            : (int)Math.Clamp(Math.Round(value, MidpointRounding.AwayFromZero), f.Min, f.Max);
        return SetFieldAsync(f.Key, dots.ToString(CultureInfo.InvariantCulture));
    }

    private Task SetFieldAsync(string key, string value)
    {
        try
        {
            _props = TwoDProps.WithValue(TypeName, _props, key, value);
        }
        catch (InvalidOperationException ex)
        {
            _isValid = false;
            _isError = true;
            _message = ex.Message;
            return Task.CompletedTask;
        }
        _sample = TwoDProps.SampleData(TypeName, _props);
        // Смена подтипа GS1 Composite с данными прежнего типа: подставляем валидный штатный образец, чтобы предпросмотр не пустел.
        if (TypeName == "GS1Composite" && key == "Symbology"
            && !TwoDProps.CanEncodeForSymbology(TypeName, _props.GetValueOrDefault("Symbology", value), _props, WholeData))
            PutSampleIntoParts(TwoDProps.SampleData(TypeName, _props));
        return PreviewAsync();
    }

    private void PutSampleIntoParts(string sample)
    {
        if (_parts.Count == 1 && _parts[0].Kind == 1) _parts[0] = new TemplateBarcodeDataPartDto(1, sample);
        else if (_parts.Count < BarcodeDataParts.MaxParts) _parts.Add(new TemplateBarcodeDataPartDto(1, sample));
        LeavePart();
    }

    private void OnLabelInput(ChangeEventArgs e) => _label = Text(e);

    private void OnRotationChanged(ChangeEventArgs e)
    {
        if (int.TryParse(Text(e), NumberStyles.Integer, CultureInfo.InvariantCulture, out var degrees)
            && degrees is 0 or 90 or 180 or 270)
        {
            _rotation = degrees;
            _ = PreviewAsync();
        }
    }

    // ── Digital Link (UC_DigitalLink) ─────────────────────────────────────────

    private static (string Key, string Value)[] NewAttrRows() =>
        [("", ""), ("", ""), ("", ""), ("", "")];

    private void LoadDigitalLinkFromData(bool regenerateData)
    {
        var parsed = DigitalLinkBuilder.Parse(WholeData);
        _dlResolver = parsed.Resolver;
        _dlAi = parsed.AiCode;
        _dlPrimary = parsed.Primary;
        _dlAi22 = parsed.Ai22;
        _dlAi10 = parsed.Ai10;
        _dlAi21 = parsed.Ai21;
        _dlAi254 = parsed.Ai254;
        _dlAttrs = parsed.Attrs;

        if (regenerateData && parsed.CanGenerate) GenerateDigitalLinkIntoParts();
    }

    private string GenerateDigitalLink() =>
        DigitalLinkBuilder.Generate(_dlResolver, _dlAi, _dlPrimary, _dlAi22, _dlAi10, _dlAi21, _dlAi254, _dlAttrs);

    private void GenerateDigitalLinkIntoParts()
    {
        var uri = GenerateDigitalLink();
        if (uri.Length > MaxDataLength) uri = uri[..MaxDataLength];
        if (WholeData == uri) return;
        _parts.Clear();
        _parts.AddRange(BarcodeDataParts.Split(uri).Select(ToDto));
        LeavePart();
    }

    private Task ApplyDigitalLinkChangeAsync()
    {
        if (!IsDigitalLink) return Task.CompletedTask;
        GenerateDigitalLinkIntoParts();
        return PreviewAsync();
    }

    private Task OnDlResolverChange(ChangeEventArgs e)
    {
        _dlResolver = Text(e);
        return ApplyDigitalLinkChangeAsync();
    }

    private Task OnDlAiChange(ChangeEventArgs e)
    {
        _dlAi = Text(e);
        _dlPrimary = DigitalLinkBuilder.Sanitize(_dlAi, _dlPrimary);
        return ApplyDigitalLinkChangeAsync();
    }

    private Task OnDlPrimaryChange(ChangeEventArgs e)
    {
        _dlPrimary = DigitalLinkBuilder.Sanitize(_dlAi, Text(e));
        return ApplyDigitalLinkChangeAsync();
    }

    private Task OnDl22Change(ChangeEventArgs e)
    {
        _dlAi22 = DigitalLinkBuilder.Sanitize("22", Text(e));
        return ApplyDigitalLinkChangeAsync();
    }

    private Task OnDl10Change(ChangeEventArgs e)
    {
        _dlAi10 = DigitalLinkBuilder.Sanitize("10", Text(e));
        return ApplyDigitalLinkChangeAsync();
    }

    private Task OnDl21Change(ChangeEventArgs e)
    {
        _dlAi21 = DigitalLinkBuilder.Sanitize("21", Text(e));
        return ApplyDigitalLinkChangeAsync();
    }

    private Task OnDl254Change(ChangeEventArgs e)
    {
        _dlAi254 = DigitalLinkBuilder.Sanitize("254", Text(e));
        return ApplyDigitalLinkChangeAsync();
    }

    private Task OnDlAttrKeyChange(int index, ChangeEventArgs e)
    {
        if (index < 0 || index >= _dlAttrs.Length) return Task.CompletedTask;
        var (_, value) = _dlAttrs[index];
        _dlAttrs[index] = (DigitalLinkBuilder.SanitizeKey(Text(e)), value);
        return ApplyDigitalLinkChangeAsync();
    }

    private Task OnDlAttrValueChange(int index, ChangeEventArgs e)
    {
        if (index < 0 || index >= _dlAttrs.Length) return Task.CompletedTask;
        var (key, _) = _dlAttrs[index];
        _dlAttrs[index] = (key, DigitalLinkBuilder.Sanitize(key, Text(e)));
        return ApplyDigitalLinkChangeAsync();
    }

    private void RemoveLogo()
    {
        _logo = null;
        _ = PreviewAsync();
    }

    private async Task OnLogoFileAsync(InputFileChangeEventArgs e)
    {
        var file = e.File;
        if (file == null) return;
        if (file.Size > MaxLogoBytes)
        {
            _isValid = false;
            _isError = true;
            _message = "Файл логотипа больше 2 МБ. Выберите изображение меньшего размера.";
            return;
        }
        try
        {
            using var input = file.OpenReadStream(MaxLogoBytes);
            using var ms = new MemoryStream();
            await input.CopyToAsync(ms);
            _logo = Convert.ToBase64String(ms.ToArray());
            await PreviewAsync();
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or ArgumentException)
        {
            _isError = true;
            _message = "Не удалось прочитать файл логотипа: " + ex.Message;
        }
    }

    // ── Дерево «Содержание данных» (как в 1D и GoLabel) ──────────────────────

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
        if (item.Kind == 1) return item.Value.Replace("\r\n", "<\\n>").Replace("\n", "<\\n>");
        var key = item.Kind == 4 ? item.LinkItemLabel : item.Value.TrimStart('^');
        var value = _partValues != null && index < _partValues.Length ? _partValues[index] : null;
        if (item.Kind == 5 && _record != null)
            value = _record.ElementAtOrDefault(FieldIndex(item.Value));
        return $"[{key}] {value}";
    }

    private static int FieldIndex(string value) => value.Length == 4 && value.StartsWith("^F", StringComparison.Ordinal)
        && int.TryParse(value.AsSpan(2), NumberStyles.None, CultureInfo.InvariantCulture, out var index) ? index : -1;

    private void CloseSourceMenu() => _sourceMenu = 0;

    private void SelectTab(string id)
    {
        _tab = id;
        CloseSourceMenu();
        ResetCopyStatus();
    }

    private Task OpenPartAsync(int index)
    {
        SelectPart(index);
        if (SelectedPart?.Kind != 5 || _record != null || Sources.Count == 0) return Task.CompletedTask;
        SelectRecord(Sources[0], 0);
        return PreviewAsync();
    }

    private void SelectPart(int index)
    {
        CloseSourceMenu();
        _selected = index;
    }

    private void LeavePart()
    {
        _selected = -1;
        _focusPart = false;
        CloseSourceMenu();
    }

    private void EditPart()
    {
        _focusPart = SelectedPart is { Kind: >= 1 and <= 7 };
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_focusPart || SelectedPart == null || _disposed) return;
        _focusPart = false;
        try { await _partInput.FocusAsync(); }
        catch (JSDisconnectedException) { }
        catch (InvalidOperationException) { }
    }

    private bool CanAdd(int kind) => _parts.Count < BarcodeDataParts.MaxParts && (kind switch
    {
        2 or 3 => SourceOptions(kind).Any(), 4 => Objects.Any(), 5 => Sources.Count > 0 || Template.HasRecordSource, _ => true,
    });

    private Task AddAsync(int kind)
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
        if (_parts.Count == 1 && _parts[0] == new TemplateBarcodeDataPartDto(1, "")) _parts.Clear();
        _parts.Add(part);
        if (kind == 5 && _record == null && Sources.Count > 0) SelectRecord(Sources[0], 0);
        SelectPart(_parts.Count - 1);
        return PreviewAsync();
    }

    private static TemplateBarcodeDataPartDto ObjectPart(TemplateEditorShapeDto item) =>
        new(4, item.Data ?? "", item.ItemLabel);

    private Task SetObjectAsync(string label) => Objects.FirstOrDefault(x => x.ItemLabel == label) is { } item
        ? UpdateSelectedAsync(ObjectPart(item)) : Task.CompletedTask;

    private Task UpdateSelectedAsync(TemplateBarcodeDataPartDto item)
    {
        if (_selected < 0 || _selected >= _parts.Count) return Task.CompletedTask;
        _parts[_selected] = item;
        return PreviewAsync();
    }

    private void OnPartTextInput(TemplateBarcodeDataPartDto part, ChangeEventArgs e) =>
        _ = UpdateSelectedAsync(part with { Value = Text(e) });

    private void OnPartSelectChange(TemplateBarcodeDataPartDto part, ChangeEventArgs e) =>
        _ = UpdateSelectedAsync(part with { Value = Text(e) });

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
        if (_selected < 0 || _selected >= _parts.Count) return Task.CompletedTask;
        _parts.RemoveAt(_selected);
        if (_parts.Count == 0)
        {
            _parts.Add(new TemplateBarcodeDataPartDto(1, ""));
            LeavePart();
        }
        else
        {
            SelectPart(Math.Min(_selected, _parts.Count - 1));
        }
        return PreviewAsync();
    }

    private IEnumerable<(string Value, string Name)> SourceSelectOptions(TemplateBarcodeDataPartDto part)
    {
        var options = SourceOptions(part.Kind).ToList();
        if (!string.IsNullOrEmpty(part.Value) && options.All(o => o.Value != part.Value))
            options.Insert(0, (part.Value, part.Value));
        return options;
    }

    private IEnumerable<(string Value, string Name)> ObjectOptions(TemplateBarcodeDataPartDto part)
    {
        var options = Objects.Select(o => (Value: o.ItemLabel, Name: o.ItemLabel)).ToList();
        if (!string.IsNullOrEmpty(part.LinkItemLabel) && options.All(o => o.Value != part.LinkItemLabel))
            options.Insert(0, (part.LinkItemLabel!, part.LinkItemLabel!));
        return options;
    }

    private int MaxField => Template.HasRecordSource ? EzpxLabel.MaxField : TestPrintRowDto.Columns.Count - 1;

    private Task SetFieldNumberAsync(TemplateBarcodeDataPartDto part, ChangeEventArgs e) => int.TryParse(Text(e), out var field)
        ? UpdateSelectedAsync(part with { Value = $"^F{Math.Clamp(field, 0, MaxField):D2}" }) : Task.CompletedTask;

    private static (string Value, string Name)[] ClockOptions(int kind) => kind == 6
        ? [("%y", "Год"), ("%m", "Месяц"), ("%d", "День")]
        : [("%H", "Часы"), ("%M", "Минуты"), ("%S", "Секунды")];

    private static string ClockFormat(TemplateBarcodeDataPartDto part) =>
        part.Value.Length >= 4 && part.Value[2] == '%' ? part.Value[2..4] : "";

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
        return UpdateSelectedAsync(part with { Value = (part.Kind == 6 ? "^D" : "^T") + format + suffix });
    }

    private Task SetClockPatternAsync(int kind, string value)
    {
        if (kind == 6) _dateFormat = value.Length == 0 ? null : value;
        else _timeFormat = value.Length == 0 ? null : value;
        return PreviewAsync();
    }

    private void SelectRecord(TestPrintSourceDto buffer, int index)
    {
        _bufferId = buffer.ClientId;
        _recordIndex = index;
        _record = buffer.Rows[index].PreviewRecord();
    }

    private void ChangeBuffer(ChangeEventArgs e)
    {
        if (Integer(e) is { } id && Sources.FirstOrDefault(b => b.ClientId == id) is { } buffer)
        {
            SelectRecord(buffer, 0);
            _ = PreviewAsync();
        }
    }

    private void ChangeRecord(ChangeEventArgs e)
    {
        if (Integer(e) is { } index && CurrentBuffer is { } buffer && index >= 0 && index < buffer.Rows.Count)
        {
            SelectRecord(buffer, index);
            _ = PreviewAsync();
        }
    }

    private static int? Integer(ChangeEventArgs e) => int.TryParse(Text(e), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : null;

    // ── Образец ──────────────────────────────────────────────────────────────

    private void UseSample()
    {
        PutSampleIntoParts(TwoDProps.SampleData(TypeName, _props));
        _ = PreviewAsync();
    }

    private async Task CopySampleAsync()
    {
        ResetCopyStatus();
        var generation = _copyGeneration;
        string message;
        try
        {
            await Js.InvokeVoidAsync("navigator.clipboard.writeText", _sample);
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

    private void ResetCopyStatus()
    {
        ++_copyGeneration;
        _clipboardStatus = null;
    }

    // ── Предпросмотр ──────────────────────────────────────────────────────

    private async Task PreviewAsync()
    {
        TryCancel(_preview);
        var request = new CancellationTokenSource();
        _preview = request;
        _checking = true;
        StateHasChanged();

        try
        {
            if (string.IsNullOrEmpty(WholeData))
            {
                _png = null;
                _partValues = null;
                _isValid = false;
                _isError = true;
                _message = "Введите данные штрихкода.";
                return;
            }
            await Task.Delay(150, request.Token);
            var preview = await Editor.PreviewTwoDEditAsync(new TemplateTwoDPreviewInputDto(Target, CurrentDraft(), _record));
            if (_disposed || request.IsCancellationRequested) return;

            _png = preview.Png;
            _partValues = preview.PartValues;
            _isValid = preview.IsValid;
            _isError = !preview.IsValid;
            // При отрисованной картинке служебные подписи («Команда EZPL», «Размер», «Печать нативной…») не показываем;
            // текст остаётся только для реальных ошибок и недоступности растрового превью.
            _message = preview.IsValid && !string.IsNullOrEmpty(preview.Png) ? "" : preview.Message;
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
            // Устаревший запрос отменён более новым вводом.
        }
        catch (Exception ex)
        {
            if (_disposed || request.IsCancellationRequested) return;
            _isValid = false;
            _isError = true;
            _message = ex.Message;
        }
        finally
        {
            if (!_disposed && ReferenceEquals(_preview, request))
            {
                _checking = false;
                StateHasChanged();
            }
        }
    }

    private void Accept()
    {
        if (!CanApply) return;
        Dialog.Close(DialogResult.Ok(CurrentDraft()));
    }

    private static void TryCancel(CancellationTokenSource? cts)
    {
        try { cts?.Cancel(); } catch (ObjectDisposedException) { }
    }

    public void Dispose()
    {
        _disposed = true;
        TryCancel(_preview);
    }
}
