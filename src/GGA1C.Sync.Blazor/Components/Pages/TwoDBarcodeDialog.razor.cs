using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Templates;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using TwoDProps = GGA1C.Sync.Printing.GoLabel.Ezpx.TwoDProperties;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TwoDBarcodeDialog : IDisposable
{
    private const int MaxDataLength = 4096;
    private const long MaxLogoBytes = 2 * 1024 * 1024;

    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = null!;
    [Inject] private IPrintTemplateEditorAppService Editor { get; set; } = null!;

    [Parameter, EditorRequired] public TemplateEditorDto Template { get; set; } = null!;
    [Parameter, EditorRequired] public TemplateEditorBarcodeTargetDto Target { get; set; } = null!;
    [Parameter, EditorRequired] public TemplateEditorTwoDDraftDto InitialDraft { get; set; } = null!;
    [Parameter, EditorRequired] public string TypeName { get; set; } = "";
    [Parameter] public string?[]? PreviewRecord { get; set; }
    [Parameter] public double UnitsPerDot { get; set; } = 1;
    [Parameter] public string Unit { get; set; } = "точ.";

    private Dictionary<string, string> _props = new();
    private string _data = "";
    private string _label = "";
    private int _rotation;
    private bool _locked;
    private bool _print = true;
    private string? _logo;
    private string _sample = "";
    private string _tab = "sym";

    private string? _png;
    private int _width;
    private int _height;
    private bool _printsNative;
    private bool _isValid;
    private bool _isError;
    private bool _checking;
    private string _message = "";
    private bool _disposed;
    private CancellationTokenSource? _preview;

    private bool CanApply => !_checking && _isValid && !_disposed;

    private IReadOnlyList<(string Id, string Title)> Tabs { get; set; } = [];

    protected override async Task OnInitializedAsync()
    {
        _data = InitialDraft.Data ?? "";
        _props = new Dictionary<string, string>(InitialDraft.Properties ?? new Dictionary<string, string>());
        _label = InitialDraft.ItemLabel ?? "";
        _rotation = InitialDraft.Rotation is 0 or 90 or 180 or 270 ? InitialDraft.Rotation : 0;
        _locked = InitialDraft.Locked;
        _print = InitialDraft.IsPrint;
        _logo = InitialDraft.LogoBase64;
        _sample = TwoDProps.SampleData(TypeName, _props);

        var tabs = new List<(string, string)> { ("sym", "Символика") };
        if (TwoDProps.FieldsFor(TypeName).Any(f => f.Group == "Подпись")) tabs.Add(("cap", "Подпись"));
        tabs.Add(("base", "Основные настройки"));
        Tabs = tabs;

        await PreviewAsync();
    }

    private TemplateEditorTwoDDraftDto CurrentDraft() => new(
        _data, new Dictionary<string, string>(_props), _rotation, _label, _locked, _print, _logo);

    private Task OnFieldChangedAsync((string Key, string Value) change)
    {
        try
        {
            _props = TwoDProps.WithValue(TypeName, _props, change.Key, change.Value);
            if (change.Key is "Type" or "Symbology") _sample = TwoDProps.SampleData(TypeName, _props);
        }
        catch (InvalidOperationException ex)
        {
            _isValid = false;
            _isError = true;
            _message = ex.Message;
            StateHasChanged();
            return Task.CompletedTask;
        }
        return PreviewAsync();
    }

    private void UseSample()
    {
        _data = TwoDProps.SampleData(TypeName, _props);
        _ = PreviewAsync();
    }

    private void OnLabelInput(ChangeEventArgs e) => _label = e.Value?.ToString() ?? "";

    private void InsertFieldToken() => InsertToken("^F00");

    private void InsertCounterToken() => InsertToken("^C00");

    private void InsertVariableToken() => InsertToken("^V00");

    private void InsertToken(string token)
    {
        if (_data.Length + token.Length > MaxDataLength) return;
        _data += token;
        _ = PreviewAsync();
    }

    private void OnRotationChanged(ChangeEventArgs e)
    {
        if (int.TryParse(e.Value?.ToString(), out var degrees) && degrees is 0 or 90 or 180 or 270)
        {
            _rotation = degrees;
            _ = PreviewAsync();
        }
    }

    private void OnDataInput(ChangeEventArgs e)
    {
        _data = e.Value?.ToString() ?? "";
        if (_data.Length > MaxDataLength) _data = _data[..MaxDataLength];
        _ = PreviewAsync();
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

    private async Task PreviewAsync()
    {
        TryCancel(_preview);
        var request = new CancellationTokenSource();
        _preview = request;
        _checking = true;
        StateHasChanged();

        try
        {
            if (string.IsNullOrEmpty(_data))
            {
                _png = null;
                _isValid = false;
                _isError = true;
                _message = "Введите данные штрихкода.";
                return;
            }
            await Task.Delay(150, request.Token);
            var preview = await Editor.PreviewTwoDEditAsync(new TemplateTwoDPreviewInputDto(Target, CurrentDraft(), PreviewRecord));
            if (_disposed || request.IsCancellationRequested) return;

            _png = preview.Png;
            _width = preview.WidthDots;
            _height = preview.HeightDots;
            _printsNative = preview.PrintsNative;
            _isValid = preview.IsValid;
            _isError = !preview.IsValid;
            _message = preview.Message;
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
            // Устаревший запрос — его отменили более новым вводом.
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

    // Токены не dispose-им, пока ссылка на них может остаться в _preview или в уже отменённой задаче:
    // CTS без ручных таймеров управляется GC, а вызов Cancel() на завершённом запросе безвреден.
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
