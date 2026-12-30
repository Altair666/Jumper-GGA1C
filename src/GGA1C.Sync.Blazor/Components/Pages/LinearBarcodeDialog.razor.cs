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

    private SettingsDataPanel _data = null!;
    private TemplateEditorBarcodeSettingsDto _settings = new(0, "BottomAndLeft", true, 1, "Arial", 12, 0, "Code39",
        Subset: "A", CheckDigit: "MOD_43", BearerStyle: 2, BearerWidth: 3, QuietZone: 10, GuardHeight: 0,
        IsbtAutoChecksum: true, BoxThickness: 3);
    private (string Family, float Points, int Style) _systemFont = ("Arial", 12, 0);
    private float _builtinPoints = 12;
    private readonly List<TemplateBarcodeDataPartDto> _parts = [new(1, "1234")];
    private float _height = 80, _narrow = 2, _wide = 6;
    private int _tab;
    private string _label = "";
    private bool _locked, _print = true, _showRatio, _fontValid = true, _checking = true, _validated, _disposed;
    private const int CodeLimit = 4096;
    private static readonly string[] Subsets = ["A", "B", "C"];
    private static readonly string[] CheckDigits = Enum.GetNames<CheckDigitType>().Where(n => n != "None").ToArray();
    private int _copyGeneration;
    private double? _ratio;
    private string? _png, _error, _clipboardStatus;
    private CancellationTokenSource? _preview;

    [Parameter, EditorRequired] public TemplateEditorDto Template { get; set; } = null!;
    [Parameter] public double UnitsPerDot { get; set; } = 1;
    [Parameter] public string Unit { get; set; } = "точ.";

    private BarCodeType Type => Enum.Parse<BarCodeType>(_settings.Symbology!);
    private bool CanSetBuiltinSize => _settings.BuiltinFont && _settings.Alignment is "BottomAndLeft" or "TopAndLeft";
    private bool CanApply => _fontValid && !_checking && _validated;
    private string Sample => Type is BarCodeType.Code39 or BarCodeType.Code39Extended ? "4321"
        : EzpxBarcodeText.ToDisplay(Type, EzpxBarcodeSymbologies.InsertionData(Type));

    protected override Task OnInitializedAsync()
    {
        _data = new SettingsDataPanel(_parts, Template, Target?.Index ?? int.MinValue)
        {
            Preview = PreviewAsync,
            Sources = Sources,
            LeftPart = OnLeftPart,
        };
        _data.InitBuffer(BufferId, RecordIndex);

        if (InitialDraft is { } draft)
        {
            _settings = draft.Settings;
            if (_settings.BuiltinFont) _builtinPoints = _settings.FontPoints;
            else _systemFont = (_settings.FontFamily, _settings.FontPoints, _settings.FontStyle);
            (_height, _narrow, _wide) = (draft.HeightDots, draft.NarrowDots, draft.WideDots);
            (_label, _locked, _print) = (draft.ItemLabel ?? "", draft.Locked, draft.IsPrint);
            (_data.DateFormat, _data.TimeFormat, _data.UseDisplayedValue) = (draft.DateFormat, draft.TimeFormat, draft.UseDisplayedObjectValue);
            _parts.Clear();
            _parts.AddRange(draft.Parts ?? [new(1, draft.Data)]);
        }
        else if (Template.Dpi == 300) (_narrow, _wide) = (3, 8);
        return PreviewAsync();
    }

    protected override void OnParametersSet()
    {
        if (_data != null) _data.Sources = Sources;
    }

    private void OnLeftPart()
    {
        if (!_settings.BuiltinFont && !_fontValid) _tab = 1;
    }

    private async Task PreviewAsync()
    {
        _preview?.Cancel();
        using var request = new CancellationTokenSource();
        _preview = request;
        _checking = true;
        _validated = false;
        _png = _error = null;
        _data.PartValues = null;
        try
        {
            var draft = Draft();
            if (!_fontValid) { _error = "Проверьте размер и начертание шрифта."; return; }
            if (draft.Data.Length == 0) { _error = "Введите данные штрихкода."; return; }
            if (draft.Data.Length > CodeLimit) { _error = "Длина данных не должна превышать 4096 знаков."; return; }
            await Task.Delay(150, request.Token);
            var location = Location;
            var recordValues = _data.Record;
            var preview = Target is { } target
                ? await Editor.PreviewBarcodeEditAsync(new(target, draft, recordValues))
                : await Editor.PreviewNewBarcodeAsync(new TemplateEditorAddShapeDto
                {
                    TemplateId = location!.TemplateId, ExpectedFileHash = location.ExpectedFileHash,
                    Kind = location.Kind, XMm = location.XMm, YMm = location.YMm, BarcodeDraft = draft, PreviewRecord = recordValues,
                });
            if (_disposed || request.IsCancellationRequested) return;
            _png = preview.Png;
            _data.PartValues = preview.PartValues;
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
            Subset = Type == BarCodeType.Code128Subset ? EffectiveSubset : null,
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
        return new(settings, string.Concat(parts.Select(p => p.Value)), _height, _narrow, _wide, _locked, _print, _label,
            parts, _data.DateFormat, _data.TimeFormat, _data.UseDisplayedValue);
    }

    private void Accept()
    {
        if (!CanApply) return;
        _validated = false;
        Dialog.Close(DialogResult.Ok(new Result(Draft(), _data.BufferId, _data.RecordIndex)));
    }

    public void Dispose() { _disposed = true; _preview?.Cancel(); ResetCopyStatus(); }

    private void SelectTab(int tab)
    {
        _tab = tab;
        ResetCopyStatus();
    }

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
        _showRatio = false;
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

    private string EffectiveSubset => _settings.Subset is "A" or "B" or "C" ? _settings.Subset : "A";

    private Task OnSubsetSwitchAsync(string subset, bool value) =>
        value && EffectiveSubset != subset ? ChangeAsync(_settings with { Subset = subset }) : Task.CompletedTask;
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
        else if (_parts.Count < BarcodeDataParts.MaxParts) _parts.Add(new(1, Sample));
        return PreviewAsync();
    }
}
