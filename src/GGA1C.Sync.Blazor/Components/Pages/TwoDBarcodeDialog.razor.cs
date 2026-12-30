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

    private SettingsDataPanel _data = null!;
    private Dictionary<string, string> _props = new(StringComparer.Ordinal);
    private readonly List<TemplateBarcodeDataPartDto> _parts = [new(1, "")];
    private string _label = "";
    private int _rotation;
    private bool _locked;
    private bool _print = true;
    private string? _logo;
    private string _sample = "";
    private string _tab = "sym";
    private string? _clipboardStatus;
    private int _copyGeneration;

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

    private bool IsDigitalLink => TypeName is "QRCode" or "DataMatrix" && _props.GetValueOrDefault("DigitalLink") == "true";
    private bool HasToAscii => TypeName is "Aztec" or "Pdf417" or "DataMatrix" or "QRCode" or "MicroPdf417";

    private static int Ai22MaxLength => DigitalLinkBuilder.MaxLengthOf("22");
    private static int Ai10MaxLength => DigitalLinkBuilder.MaxLengthOf("10");
    private static int Ai21MaxLength => DigitalLinkBuilder.MaxLengthOf("21");
    private static int Ai254MaxLength => DigitalLinkBuilder.MaxLengthOf("254");

    private string WholeData => string.Concat(_parts.Select(p => p.Value));

    protected override async Task OnInitializedAsync()
    {
        _parts.Clear();
        var initialParts = InitialDraft.Parts is { Count: > 0 } list
            ? list
            : BarcodeDataParts.Split(InitialDraft.Data).Select(ToDto).ToArray();
        _parts.AddRange(initialParts);

        _data = new SettingsDataPanel(_parts, Template, Target.Index)
        {
            Preview = PreviewAsync,
            Sources = Sources,
        };

        _props = new Dictionary<string, string>(InitialDraft.Properties ?? new Dictionary<string, string>(), StringComparer.Ordinal);
        _label = InitialDraft.ItemLabel ?? "";
        _rotation = InitialDraft.Rotation is 0 or 90 or 180 or 270 ? InitialDraft.Rotation : 0;
        _locked = InitialDraft.Locked;
        _print = InitialDraft.IsPrint;
        _logo = InitialDraft.LogoBase64;
        _data.DateFormat = InitialDraft.DateFormat;
        _data.TimeFormat = InitialDraft.TimeFormat;
        _data.UseDisplayedValue = InitialDraft.UseDisplayedObjectValue;
        _sample = TwoDProps.SampleData(TypeName, _props);
        _tab = Tabs[0].Id;

        _data.InitBuffer(BufferId, RecordIndex, PreviewRecord);

        if (IsDigitalLink) LoadDigitalLinkFromData(regenerateData: true);

        await PreviewAsync();
    }

    protected override void OnParametersSet()
    {
        if (_data != null) _data.Sources = Sources;
    }

    private static TemplateBarcodeDataPartDto ToDto(BarcodeDataPart p) => new(p.Kind, p.Value, p.LinkItemLabel);

    private TemplateEditorTwoDDraftDto CurrentDraft() => new(
        WholeData, new Dictionary<string, string>(_props, StringComparer.Ordinal), _rotation, _label, _locked, _print, _logo,
        _parts.ToArray(), _data.DateFormat, _data.TimeFormat, _data.UseDisplayedValue);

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
    private bool IsDisabled(TwoDFieldSpec f) => !f.IsEnabled(_props);
    private double Scale(TwoDFieldSpec f) => f.InDots ? (UnitsPerDot > 0 ? UnitsPerDot : 1) : 1;
    private double NumericValue(TwoDFieldSpec f) =>
        double.TryParse(Raw(f), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v * Scale(f) : f.Min * Scale(f);
    private string NumText(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    private string StepText(TwoDFieldSpec f) => f.InDots ? NumText(Scale(f)) : "1";
    private static string Text(ChangeEventArgs e) => e.Value?.ToString() ?? "";


    private TemplateEditorBarcodeSettingsDto CaptionFontDraft
    {
        get
        {
            var (family, points, style) = TwoDProps.CaptionFontValues(_props.GetValueOrDefault("CaptionFontCmd"));
            return new TemplateEditorBarcodeSettingsDto(0, "BottomAndLeft", false, 0f, family, points, style);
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
        _data.LeavePart();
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
        _data.LeavePart();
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

    private void SelectTab(string id)
    {
        _tab = id;
        ResetCopyStatus();
    }

    private void LeavePart() => _data.LeavePart();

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
                _data.PartValues = null;
                _isValid = false;
                _isError = true;
                _message = "Введите данные штрихкода.";
                return;
            }
            await Task.Delay(150, request.Token);
            var preview = await Editor.PreviewTwoDEditAsync(new TemplateTwoDPreviewInputDto(Target, CurrentDraft(), _data.Record));
            if (_disposed || request.IsCancellationRequested) return;

            _png = preview.Png;
            _data.PartValues = preview.PartValues;
            _isValid = preview.IsValid;
            _isError = !preview.IsValid;
            _message = preview.IsValid && !string.IsNullOrEmpty(preview.Png) ? "" : preview.Message;
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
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
