using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Templates;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;

namespace GGA1C.Sync.Blazor.Components.Pages;

public partial class TextObjectDetailsDialog : IDisposable
{
    private const int MaxDataLength = 4096;
    private static readonly string[] PartIcons = ["", "text", "serial", "variable", "linkdata", "database", "date", "time"];
    private static readonly int[] InsertOrder = [1, 2, 3, 7, 6, 4, 5];

    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = null!;
    [Inject] private IPrintTemplateEditorAppService Editor { get; set; } = null!;
    [Inject] private IDialogService DialogService { get; set; } = null!;
    [Inject] private IPrinterFontDownloadAppService FontDownloads { get; set; } = null!;

    [Parameter, EditorRequired] public TemplateEditorDto Template { get; set; } = null!;
    [Parameter, EditorRequired] public TemplateEditorBarcodeTargetDto Target { get; set; } = null!;
    [Parameter, EditorRequired] public TemplateEditorTextDraftDto InitialDraft { get; set; } = null!;
    [Parameter, EditorRequired] public string TypeName { get; set; } = "";
    [Parameter] public string?[]? PreviewRecord { get; set; }
    [Parameter] public IReadOnlyList<TestPrintSourceDto> Sources { get; set; } = [];
    [Parameter] public int? BufferId { get; set; }
    [Parameter] public int RecordIndex { get; set; }
    [Parameter] public double UnitsPerDot { get; set; } = 1;
    [Parameter] public string Unit { get; set; } = "точ.";

    private Dictionary<string, string> _values = new(StringComparer.Ordinal);
    private readonly List<TemplateBarcodeDataPartDto> _parts = [];
    private List<TemplateTextReplaceDto> _replacements = [];
    private string _findText = "";
    private string _replaceText = "";
    private int _replaceIndex = -1;

    private string?[]? _partValues;
    private string?[]? _record;
    private int? _bufferId;
    private int _recordIndex;
    private string _label = "";
    private bool _locked;
    private bool _print = true;
    private string? _dateFormat;
    private string? _timeFormat;
    private bool _useDisplayedValue = true;
    private string _tab = "base";
    private int _selected = -1;
    private int _sourceMenu;
    private bool _focusPart;
    private ElementReference _partInput;

    private string? _png;
    private bool _isValid;
    private bool _isError;
    private bool _checking;
    private string _message = "";
    private bool _disposed;
    private CancellationTokenSource? _preview;

    private const string ErrorColor = "var(--barcode-error)";
    private const string InfoColor = "var(--barcode-ink)";

    private bool CanApply => !_checking && _isValid && !_disposed;
    private IReadOnlyList<TextDialogTab> Tabs => TextDialogProperties.DialogTabs(TypeName);
    private float Dpi => Template.Dpi > 0 ? Template.Dpi : 203f;
    private TemplateBarcodeDataPartDto? SelectedPart => _selected >= 0 && _selected < _parts.Count ? _parts[_selected] : null;
    private TestPrintSourceDto? CurrentBuffer => Sources.FirstOrDefault(b => b.ClientId == _bufferId);
    private bool IsTtf => V("FontType") == FontSource.TrueType_Font.ToString();
    private bool NormalRatio => B("NormalRatio");
    private string WholeData => string.Concat(_parts.Select(p => p.Value));

    private IEnumerable<TemplateEditorShapeDto> Objects => Template.Shapes
        .Where(s => s.Index != Target.Index && s.ShowsData && !string.IsNullOrEmpty(s.ItemLabel));

    private IEnumerable<string> FamilyOptions
    {
        get
        {
            var list = Template.Fonts.Select(f => f.Family).Where(f => !string.IsNullOrWhiteSpace(f)).ToList();
            if (list.Count == 0)
                list.AddRange(["Arial", "Microsoft Sans Serif", "Courier New", "Times New Roman"]);
            string cur = V("FontFamily");
            if (!string.IsNullOrWhiteSpace(cur) && !list.Contains(cur, StringComparer.Ordinal))
                list.Insert(0, cur);
            return list.Distinct().OrderBy(x => x, StringComparer.OrdinalIgnoreCase);
        }
    }

    protected override async Task OnInitializedAsync()
    {
        _parts.Clear();
        var initialParts = InitialDraft.Parts is { Count: > 0 } list
            ? list
            : BarcodeDataParts.Split(InitialDraft.Data ?? "").Select(p => new TemplateBarcodeDataPartDto(p.Kind, p.Value, p.LinkItemLabel)).ToArray();
        _parts.AddRange(initialParts);
        if (_parts.Count == 0) _parts.Add(new TemplateBarcodeDataPartDto(1, InitialDraft.Data ?? ""));

        _values = new Dictionary<string, string>(InitialDraft.Values ?? new Dictionary<string, string>(), StringComparer.Ordinal);
        _replacements = InitialDraft.Replacements?.ToList() ?? [];
        _label = InitialDraft.ItemLabel ?? "";
        _locked = InitialDraft.Locked;
        _print = InitialDraft.IsPrint;
        _dateFormat = InitialDraft.DateFormat;
        _timeFormat = InitialDraft.TimeFormat;
        _useDisplayedValue = InitialDraft.UseDisplayedObjectValue;
        _tab = Tabs[0].Id;

        _bufferId = BufferId;
        _recordIndex = RecordIndex;
        _record = CurrentBuffer?.Rows.ElementAtOrDefault(_recordIndex)?.PreviewRecord() ?? PreviewRecord;

        try { _fontSlots = await FontDownloads.GetSlotsAsync(); } catch { _fontSlots = new List<PrinterFontSlotDto>(); }

        await PreviewAsync();
    }

    // ── Доступ к значениям и событиям полей ─────────────────────────────────

    private string V(string key) => _values.TryGetValue(key, out var s) ? s : "";
    private bool B(string key) => V(key) is "true" or "1";
    private static string AriaBool(bool v) => v ? "true" : "false";
    private static string Text(ChangeEventArgs e) => e.Value?.ToString() ?? "";
    private static int? Integer(ChangeEventArgs e) =>
        int.TryParse(Text(e), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : null;

    private Task SetValAsync(string key, string value)
    {
        _values[key] = value;
        return PreviewAsync();
    }

    private Task OnValChange(string key, ChangeEventArgs e) => SetValAsync(key, Text(e));

    private Task OnBoolValChanged(string key, bool value) => SetValAsync(key, value ? "true" : "false");

    private Task OnBoolCheck(string key, ChangeEventArgs e) => OnBoolValChanged(key, e.Value is true);

    private Task OnIntChange(string key, ChangeEventArgs e, int min, int max)
    {
        if (!int.TryParse(Text(e), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)
            || n < min || n > max)
        {
            StateHasChanged();
            return Task.CompletedTask;
        }
        return SetValAsync(key, n.ToString(CultureInfo.InvariantCulture));
    }

    private Task OnFloatChange(string key, ChangeEventArgs e, float min, float max, string format = "0.###")
    {
        if (!float.TryParse(Text(e).Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var n)
            || n < min || n > max)
        {
            StateHasChanged();
            return Task.CompletedTask;
        }
        return SetValAsync(key, n.ToString(format, CultureInfo.InvariantCulture));
    }

    private Task OnLabelInput(ChangeEventArgs e)
    {
        _label = Text(e);
        return Task.CompletedTask;
    }

    // ── Вкладки ──────────────────────────────────────────────────────────────

    private void SelectTab(string id)
    {
        _tab = id;
        CloseSourceMenu();
    }

    private void CloseSourceMenu() => _sourceMenu = 0;

    // ── Шрифты (Text) ────────────────────────────────────────────────────────

    private string DialogClass => TypeName == "Text"
        ? "sync-linear-barcode-dialog twod-barcode-dialog text-object-dialog text-printer-font-dialog"
        : "sync-linear-barcode-dialog twod-barcode-dialog text-object-dialog";

    private string FontTab => TextDialogProperties.FontTabOf(IsTtf
        ? FontSource.TrueType_Font
        : Enum.TryParse<FontSource>(V("FontType"), out var ft) ? ft : FontSource.BuiltIn_Bitmap_Font);

    private List<PrinterFontSlotDto> _fontSlots = new();

    private static IReadOnlyList<(string Value, string Caption)> TextAlignOptionsRu => TextDialogProperties.TextAlignOptions;

    private static string Letter(int i) => ((char)('A' + i)).ToString();

    private string SlotCaption(string kind, int index, string fallback)
        => _fontSlots.FirstOrDefault(s => s.Kind == kind && s.Index == index)?.Caption is { Length: > 0 } cap ? cap : fallback;

    private string? SlotFamily(string kind, int index)
        => _fontSlots.FirstOrDefault(s => s.Kind == kind && s.Index == index)?.FamilyName;

    private IEnumerable<(string FontType, string Caption)> AsianFontOptions =>
        Enumerable.Range(0, 4).Select(i =>
        {
            string ft = ((FontSource)((int)FontSource.DownLoad_Asia_Font_1 + i)).ToString();
            string cap = SlotCaption("asian", i, $"AZ{i + 1}: ");
            return (ft, cap);
        });

    private string AsianSelectedFontType
    {
        get
        {
            string ft = V("FontType");
            return Enumerable.Range(0, 4).Any(i => ((FontSource)((int)FontSource.DownLoad_Asia_Font_1 + i)).ToString() == ft)
                ? ft : FontSource.DownLoad_Asia_Font_1.ToString();
        }
    }

    private string SoftSelectedFontId
        => Enum.TryParse<FontIDs>(V("FontId"), out var fid) && (int)fid >= 1 && (int)fid <= 26 ? fid.ToString() : FontIDs.A.ToString();

    private string TtotSelectedFontId
        => Enum.TryParse<FontIDs>(V("FontId"), out var fid) && (int)fid >= 0 && (int)fid <= 26 ? fid.ToString() : "Default";

    private string CharsetSelectedEncoding
        => Enum.TryParse<FontEncodings>(V("Encoding"), out var enc) && (int)enc >= 0 && (int)enc <= 26 ? enc.ToString() : "Default";

    private IEnumerable<(string Value, string Caption)> SoftFontOptions =>
        Enumerable.Range(0, 26).Select(i => (((FontIDs)(i + 1)).ToString(), SlotCaption("soft", i, $"V{Letter(i)}: ")));

    private IEnumerable<(string Value, string Caption)> TtotFontOptions =>
        Enumerable.Range(0, 27).Select(i => (((FontIDs)i).ToString(), SlotCaption("ttot", i, i == 0 ? "Built-in" : $"T{Letter(i - 1)}: ")));

    private IEnumerable<(string Value, string Caption)> CharsetOptions =>
        Enumerable.Range(0, 27).Select(i => (((FontEncodings)i).ToString(), SlotCaption("charset", i, i == 0 ? "Built-in" : $"T{Letter(i - 1)}: ")));

    private Task SelectFontTabAsync(string tab)
    {
        var before = V("FontType");
        string type = tab == "asian" && Enum.TryParse<FontSource>(V("FontType"), out var curFt)
            && (int)curFt >= (int)FontSource.DownLoad_Asia_Font_1 && (int)curFt < (int)FontSource.DownLoad_Asia_Font_1 + 4
            ? curFt.ToString()
            : TextDialogProperties.FontTypeOfTab(tab);
        _values["FontType"] = type;
        if (tab == "internal")
        {
            var ids = TextDialogProperties.BuiltInFontOptions(Dpi).Select(o => o.FontId).ToList();
            if (!ids.Contains(V("FontId"))) _values["FontId"] = "Default";
        }
        else if (tab == "soft")
        {
            if (!Enum.TryParse<FontIDs>(V("FontId"), out var sfid) || (int)sfid < 1 || (int)sfid > 26) _values["FontId"] = "A";
        }
        else if (tab == "ttot")
        {
            if (!Enum.TryParse<FontIDs>(V("FontId"), out var tfid) || (int)tfid < 0 || (int)tfid > 26) _values["FontId"] = "Default";
            if (!Enum.TryParse<FontEncodings>(V("Encoding"), out var enc) || (int)enc < 0 || (int)enc > 26) _values["Encoding"] = "Default";
            if (before != FontSource.TrueType_Font.ToString())
            {
                _values["FontHeight"] = "32";
                _values["FontWidth"] = "32";
                _values["NormalRatio"] = "true";
            }
        }

        // Вне TrueType зум — множитель 1..10 (как customTabControl_SelectedIndexChanged).
        if (type != FontSource.TrueType_Font.ToString())
        {
            float fw = float.TryParse(V("FontWidth"), out var a) ? a : 1f;
            float fh = float.TryParse(V("FontHeight"), out var b) ? b : 1f;
            if (fw < 1f || fw > 10f) _values["FontWidth"] = "1";
            if (fh < 1f || fh > 10f) _values["FontHeight"] = "1";
        }
        return PreviewAsync();
    }

    // Выбор строки списка — логика CheckedListBox_ItemCheck из GoLabel PrinterText.
    private Task OnInternalFontSelect(ChangeEventArgs e)
    {
        _values["FontType"] = FontSource.BuiltIn_Bitmap_Font.ToString();
        _values["FontId"] = Text(e);
        return PreviewAsync();
    }

    private Task OnAsianFontSelect(ChangeEventArgs e)
    {
        string ft = Text(e);
        if (Enum.TryParse<FontSource>(ft, out var f) && (int)f >= (int)FontSource.DownLoad_Asia_Font_1 && (int)f < (int)FontSource.DownLoad_Asia_Font_1 + 4)
        {
            _values["FontType"] = ft;
        }
        return PreviewAsync();
    }

    private Task OnSoftFontSelect(ChangeEventArgs e)
    {
        _values["FontType"] = FontSource.DownLoad_Bitmap_Font.ToString();
        if (Enum.TryParse<FontIDs>(Text(e), out var fid) && (int)fid >= 1 && (int)fid <= 26)
            _values["FontId"] = fid.ToString();
        return PreviewAsync();
    }

    private Task OnTtotFontSelect(ChangeEventArgs e)
    {
        if (!Enum.TryParse<FontIDs>(Text(e), out var fid) || (int)fid < 0 || (int)fid > 26) return Task.CompletedTask;
        int index = (int)fid;
        _values["FontType"] = FontSource.TrueType_Font.ToString();
        _values["FontId"] = fid.ToString();
        // В GoLabel выбор шрифта TTOT синхронно выбирает ту же строку в Character Set (Encoding).
        _values["Encoding"] = ((FontEncodings)index).ToString();
        if (index > 0 && SlotFamily("ttot", index) is { Length: > 0 } fam)
            _values["FontFamily"] = fam;
        _values["NormalRatio"] = Math.Abs(ParseFloatInv(V("FontWidth")) - ParseFloatInv(V("FontHeight"))) < 0.001f ? "true" : "false";
        return PreviewAsync();
    }

    private Task OnTtotCharsetSelect(ChangeEventArgs e)
    {
        if (!Enum.TryParse<FontEncodings>(Text(e), out var enc) || (int)enc < 0 || (int)enc > 26) return Task.CompletedTask;
        // ChkListTables_ItemCheck в GoLabel меняет только Encoding.
        _values["Encoding"] = enc.ToString();
        return PreviewAsync();
    }

    private static float ParseFloatInv(string s)
        => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0f;

    private float MinZoomUnit => 576f / Dpi / 32f;
    private float MaxZoomUnit => 144000f / Dpi / 32f;
    private string ZoomMin => IsTtf ? MinZoomUnit.ToString("0.###", CultureInfo.InvariantCulture) : "1";
    private string ZoomMax => IsTtf ? MaxZoomUnit.ToString("0.###", CultureInfo.InvariantCulture) : "10";
    private string ZoomStep => IsTtf ? "0.001" : "1";
    private bool ZoomDisabled => IsTtf && NormalRatio;

    private string ZoomValue(string key)
        => IsTtf ? (ParseFloatInv(V(key)) / 32f).ToString("0.###", CultureInfo.InvariantCulture) : V(key);

    private Task OnZoomChange(string key, ChangeEventArgs e)
    {
        if (!IsTtf) return OnIntChange(key, e, 1, 10);
        string raw = Text(e).Replace(',', '.');
        if (!float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var units)
            || units < MinZoomUnit - 0.0005f || units > MaxZoomUnit + 0.0005f)
        {
            StateHasChanged();
            return Task.CompletedTask;
        }
        _values[key] = (units * 32f).ToString("0.###", CultureInfo.InvariantCulture);
        float fw = ParseFloatInv(V("FontWidth")), fh = ParseFloatInv(V("FontHeight"));
        _values["NormalRatio"] = Math.Abs(fw - fh) < 0.001f ? "true" : "false";
        return PreviewAsync();
    }

    private Task SetNormalRatioAsync(bool normal)
    {
        _values["NormalRatio"] = normal ? "true" : "false";
        if (normal) _values["FontWidth"] = V("FontHeight");
        return PreviewAsync();
    }

    private static string DownloadDialogTitle(string kind) => kind switch
    {
        "ttot" => "Загрузка TrueType шрифта в принтер",
        "charset" => "Загрузка таблицы кодировок в принтер",
        "soft" => "Загрузка мягкого шрифта в принтер",
        "asian" => "Загрузка азиатского шрифта в принтер",
        _ => "Загрузка шрифта в принтер"
    };

    private async Task OpenFontDownloadDialogAsync(string kind)
    {
        int initial = kind switch
        {
            "ttot" => Math.Clamp((int)(Enum.TryParse<FontIDs>(V("FontId"), out var fid) ? fid : FontIDs.A), 1, 26),
            "charset" => Math.Clamp((int)(Enum.TryParse<FontEncodings>(V("Encoding"), out var enc) ? enc : FontEncodings.A), 1, 26),
            "soft" => Math.Clamp((int)(Enum.TryParse<FontIDs>(SoftSelectedFontId, out var sfid) ? sfid : FontIDs.A) - 1, 0, 25),
            "asian" => Math.Clamp(Enumerable.Range(0, 4).FirstOrDefault(i => ((FontSource)((int)FontSource.DownLoad_Asia_Font_1 + i)).ToString() == V("FontType")), 0, 3),
            _ => 0
        };

        var parameters = new DialogParameters<PrinterFontDownloadDialog>
        {
            { d => d.Kind, kind },
            { d => d.InitialSlotIndex, initial },
            { d => d.FamilyOptions, FamilyOptions.ToList() }
        };
        var options = new DialogOptions { MaxWidth = MaxWidth.Small, FullWidth = true, CloseOnEscapeKey = true, BackdropClick = false };
        var dlg = await DialogService.ShowAsync<PrinterFontDownloadDialog>(DownloadDialogTitle(kind), parameters, options);
        var result = await dlg.Result;
        if (result is { Canceled: false, Data: PrinterFontDownloadResultDto res } && res.Slot is { } slot)
        {
            _fontSlots.RemoveAll(s => s.Kind == slot.Kind && s.Index == slot.Index);
            _fontSlots.Add(slot);
            ApplyPostDownloadSelection(slot);
            await PreviewAsync();
            StateHasChanged();
        }
    }

    private void ApplyPostDownloadSelection(PrinterFontSlotDto slot)
    {
        switch (slot.Kind)
        {
            case "ttot":
                _values["FontType"] = FontSource.TrueType_Font.ToString();
                _values["FontId"] = slot.FontId;
                _values["Encoding"] = slot.Encoding;
                if (!string.IsNullOrWhiteSpace(slot.FamilyName)) _values["FontFamily"] = slot.FamilyName;
                break;
            case "charset":
                _values["Encoding"] = slot.Encoding;
                break;
            case "soft":
                _values["FontType"] = FontSource.DownLoad_Bitmap_Font.ToString();
                _values["FontId"] = slot.FontId;
                break;
            case "asian":
                _values["FontType"] = slot.FontType;
                break;
        }
    }

    private Task OnPointSizeChange(ChangeEventArgs e)
    {
        if (!int.TryParse(Text(e), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) || n is < 1 or > 500)
        {
            StateHasChanged();
            return Task.CompletedTask;
        }
        _values["FontHeight"] = n.ToString(CultureInfo.InvariantCulture);
        if (NormalRatio) _values["FontWidth"] = n.ToString(CultureInfo.InvariantCulture);
        return PreviewAsync();
    }

    private Task OnFontStyleChange(ChangeEventArgs e)
    {
        string style = Text(e);
        _values["FontStyle"] = style;
        _values["Bold"] = style is "Bold" or "Bold Italic" ? "true" : "false";
        _values["Italic"] = style is "Italic" or "Bold Italic" ? "true" : "false";
        return PreviewAsync();
    }

    private IEnumerable<string> FontSizeOptions
    {
        get
        {
            var list = TextDialogProperties.FontSizes.ToList();
            string cur = V("FontSize");
            if (cur.Length > 0 && float.TryParse(cur, out var f) && !list.Contains(f.ToString("0.#", CultureInfo.InvariantCulture)))
                list.Insert(0, cur);
            return list;
        }
    }

    // ── Форматировать настройки вывода ──────────────────────────────────────

    private string Fmt => V("FormatType");
    private bool FmtIs(string type) => Fmt == type;

    private Task SetFormatTypeAsync(string type)
    {
        _values["FormatType"] = type;
        switch (type)
        {
            case "None":
                _values["P1"] = _values["P2"] = _values["P3"] = _values["P4"] = "";
                break;
            case "Numeric":
                if (V("P1") is not ("1" or "")) _values["P1"] = "";
                if (V("P2") is not ("1" or "")) _values["P2"] = "";
                if (string.IsNullOrEmpty(V("P3"))) _values["P3"] = "0";
                break;
            case "Percent":
                if (string.IsNullOrEmpty(V("P1"))) _values["P1"] = "0";
                break;
            case "Date":
                if (string.IsNullOrEmpty(V("P1"))) _values["P1"] = "yy/MM/dd";
                break;
            case "Time":
                if (string.IsNullOrEmpty(V("P1"))) _values["P1"] = "HH:mm";
                break;
            case "DateTime":
                if (string.IsNullOrEmpty(V("P1"))) _values["P1"] = "yy/MM/dd HH:mm";
                break;
            case "InsertStr":
                if (!V("P2").Contains(',')) _values["P2"] = "0,0";
                if (string.IsNullOrEmpty(V("P3"))) _values["P3"] = "1";
                if (!V("P4").Contains(',')) _values["P4"] = "0,0";
                break;
        }
        return PreviewAsync();
    }

    private (string A, string B) P2Parts
    {
        get
        {
            var p = V("P2").Split(',');
            return (p.ElementAtOrDefault(0) ?? "0", p.ElementAtOrDefault(1) ?? "0");
        }
    }

    private (string A, string B) P4Parts
    {
        get
        {
            var p = V("P4").Split(',');
            return (p.ElementAtOrDefault(0) ?? "0", p.ElementAtOrDefault(1) ?? "0");
        }
    }

    private Task SetInsertDirAsync(ChangeEventArgs e)
    {
        string dir = Text(e) == "Right" ? "1" : "0";
        _values["P2"] = $"{dir},{P2Parts.B}";
        return PreviewAsync();
    }

    private Task SetInsertEndAsync(ChangeEventArgs e)
    {
        string end = e.Value is true ? "1" : "0";
        _values["P2"] = $"{P2Parts.A},{end}";
        return PreviewAsync();
    }

    private Task SetInsertLimitAsync(ChangeEventArgs e)
    {
        if (Integer(e) is not { } n || n is < 0 or > 10) { StateHasChanged(); return Task.CompletedTask; }
        _values["P4"] = $"{n},{P4Parts.B}";
        return PreviewAsync();
    }

    private Task SetInsertHexAsync(string hex)
    {
        _values["P4"] = $"{P4Parts.A},{hex}";
        return PreviewAsync();
    }

    // ── Настройки текстового поля ───────────────────────────────────────────

    private static readonly (string Tag, string Caption)[] AlignGridCells =
    [
        ("LeftTop", "LT"), ("CenterTop", "CT"), ("RightTop", "RT"), ("DistributedTop", "DT"),
        ("LeftCenter", "LC"), ("CenterCenter", "CC"), ("RightCenter", "RC"), ("DistributedCenter", "DC"),
        ("LeftBottom", "LB"), ("CenterBottom", "CB"), ("RightBottom", "RB"), ("DistributedBottom", "DB"),
    ];

    private Task SetAlignmentGridAsync(string tag)
    {
        string align = tag switch
        {
            _ when tag.StartsWith("Left", StringComparison.Ordinal) => "Left",
            _ when tag.StartsWith("Right", StringComparison.Ordinal) => "Right",
            _ when tag.StartsWith("Center", StringComparison.Ordinal) => "Center",
            _ => "Distributed",
        };
        string bounding = tag[align.Length..];
        _values["Alignment"] = align;
        _values["Bounding"] = bounding;
        return PreviewAsync();
    }

    private Task OnMultipleChange(ChangeEventArgs e)
    {
        if (!float.TryParse(Text(e).Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var n)
            || n is < 1f or > 10f)
        {
            StateHasChanged();
            return Task.CompletedTask;
        }
        _values["Multiple"] = Math.Clamp((int)Math.Round(n * 10, MidpointRounding.AwayFromZero), 10, 100)
            .ToString(CultureInfo.InvariantCulture);
        return PreviewAsync();
    }

    // ── Filter and Replace ──────────────────────────────────────────────────

    private Task AddReplaceAsync()
    {
        if (string.IsNullOrEmpty(_findText)) return Task.CompletedTask;
        _replacements.Add(new TemplateTextReplaceDto(_findText, _replaceText));
        _replaceIndex = _replacements.Count - 1;
        return PreviewAsync();
    }

    private Task DeleteReplaceAsync()
    {
        if (_replaceIndex < 0 || _replaceIndex >= _replacements.Count) return Task.CompletedTask;
        _replacements.RemoveAt(_replaceIndex);
        _replaceIndex = Math.Min(_replaceIndex, _replacements.Count - 1);
        return PreviewAsync();
    }

    private void SelectReplace(int index)
    {
        if (index < 0 || index >= _replacements.Count) return;
        _replaceIndex = index;
        _findText = _replacements[index].Find;
        _replaceText = _replacements[index].Replace;
    }

    // ── Дерево «Содержание данных» ──────────────────────────────────────────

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

    private void EditPart() => _focusPart = SelectedPart is { Kind: >= 1 and <= 7 };

    private Task EditPartAsync() { EditPart(); return Task.CompletedTask; }
    private Task BackToTabsAsync() { LeavePart(); return Task.CompletedTask; }
    private void CancelDialog() => Dialog.Cancel();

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
        if (_parts.Count == 1 && _parts[0].Kind == 1 && _parts[0].Value == "") _parts.Clear();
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

    private string ClockPattern(int kind) => (kind == 6 ? _dateFormat : _timeFormat) ?? "";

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

    private void SelectFieldPart(TemplateBarcodeDataPartDto part, string field) => _ = UpdateSelectedAsync(part with { Value = field });
    private void OnUseDisplayedChange(ChangeEventArgs e)
    {
        _useDisplayedValue = e.Value is true;
        _ = PreviewAsync();
    }

    // ── Предпросмотр и сохранение ───────────────────────────────────────────

    private TemplateEditorTextDraftDto CurrentDraft() => new(
        WholeData, _label, _locked, _print, new Dictionary<string, string>(_values, StringComparer.Ordinal),
        _replacements.ToArray(), _parts.ToArray(), _dateFormat, _timeFormat, _useDisplayedValue);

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
                _isError = false;
                _message = "";
                return;
            }
            await Task.Delay(150, request.Token);
            var preview = await Editor.PreviewTextEditAsync(new TemplateTextPreviewInputDto(Target, CurrentDraft(), _record));
            if (_disposed || request.IsCancellationRequested) return;

            _png = preview.Png;
            _partValues = preview.PartValues;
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

    private IEnumerable<string> PatternOptions
    {
        get
        {
            var list = EzpxWindowsTextFormat.Patterns(Fmt).ToList();
            string cur = V("P1");
            if (cur.Length > 0 && !list.Contains(cur)) list.Insert(0, cur);
            return list;
        }
    }

    // ── RenderFragments общих блоков ────────────────────────────────────────
}
