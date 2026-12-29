using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace GGA1C.Sync.Templates;

/// <summary>
/// Веб-редактор наклеек (П12): рабочая область по модели GoLabel — канва в миллиметрах от
/// физического размера, линейки мм/см/дюймы/пиксели, мышь (перетаскивание, маркеры),
/// настройки страницы в трёх вкладках как в диалоге GoLabel (размер носителя, размещение,
/// тип бумаги), EZPL-текст задания для отладки П5, сохранение новой версией файла.
/// Только Sync.Admin. Свойства шрифтов — П12.2, счётчики — П12.3.
/// </summary>
[RemoteService(IsEnabled = false)]
public interface IPrintTemplateEditorAppService : IApplicationService
{
    /// <summary>Открыть шаблон: геометрия, растры объектов, настройки страницы, EZPL.</summary>
    Task<TemplateEditorDto> OpenAsync(int templateId);

    /// <summary>
    /// Пересобрать растры объектов после правки данных: правка текста «шрифтом Windows»
    /// меняет его картинку. Идентичность (X/Y/размер) канва считает сама — она векторная.
    /// </summary>
    Task<TemplatePreviewDto> RenderPreviewAsync(TemplateEditorChangesDto input);

    /// <summary>Применить правки и сохранить новую версией файла шаблона.</summary>
    Task<TemplateEditorDto> SaveAsync(TemplateEditorChangesDto input);

    /// <summary>
    /// Добавить объект кнопкой панели инструментов (П17.4) в точке клика (мм от начала
    /// подачи) и сохранить новой версией файла. Картинка — с содержимым файла; остальные
    /// виды создаются с данными по умолчанию, как в GoLabel. Возвращает обновлённую модель.
    /// </summary>
    Task<TemplateEditorDto> AddShapeAsync(TemplateEditorAddShapeDto input);

    /// <summary>Предпросмотр ещё не вставленного линейного штрихкода, без записи шаблона.</summary>
    Task<TemplateBarcodePreviewDto> PreviewNewBarcodeAsync(TemplateEditorAddShapeDto input);

    /// <summary>Прочитать нативные настройки и состав данных существующего 1D-объекта.</summary>
    Task<TemplateEditorNewBarcodeDto> OpenBarcodeAsync(TemplateEditorBarcodeTargetDto target);

    /// <summary>Предпросмотр правок существующего объекта без записи файла.</summary>
    Task<TemplateBarcodePreviewDto> PreviewBarcodeEditAsync(TemplateEditorBarcodePreviewDto input);

    /// <summary>Применить диалог к существующему объекту, не меняя его слой и позицию.</summary>
    Task<TemplateEditorDto> UpdateBarcodeAsync(TemplateEditorBarcodeTargetDto target, TemplateEditorNewBarcodeDto draft, string?[]? previewRecord = null);

    /// <summary>Прочитать настройки 2D-штрихкода для диалога по двойному клику.</summary>
    Task<TemplateEditorTwoDDraftDto> OpenTwoDAsync(TemplateEditorBarcodeTargetDto target);

    /// <summary>Предпросмотр правок 2D-штрихкода без записи файла шаблона.</summary>
    Task<TemplateTwoDPreviewDto> PreviewTwoDEditAsync(TemplateTwoDPreviewInputDto input);

    /// <summary>Применить диалог 2D и сохранить новой версией (по кнопке ОК), позицию не меняет.</summary>
    Task<TemplateEditorDto> UpdateTwoDAsync(TemplateEditorBarcodeTargetDto target, TemplateEditorTwoDDraftDto draft, string?[]? previewRecord = null);

    Task<TemplateEditorTextDraftDto> OpenTextAsync(TemplateEditorBarcodeTargetDto target);
    Task<TemplateTextPreviewDto> PreviewTextEditAsync(TemplateTextPreviewInputDto input);
    Task<TemplateEditorDto> UpdateTextAsync(TemplateEditorBarcodeTargetDto target, TemplateEditorTextDraftDto draft, string?[]? previewRecord = null);

    /// <summary>Содержимое текущего файла — для скачивания из редактора.</summary>
    Task<PrintTemplateFileDto> DownloadAsync(int templateId);
}

public class TemplateEditorDto
{
    public int TemplateId { get; set; }

    public string PrinterModel { get; set; } = "";
    public TemplateLanDto? EmbeddedLan { get; set; }
    public Dictionary<string, double> PrinterSettings { get; set; } = new();
    public string FileHash { get; set; } = "";

    public string Name { get; set; } = "";

    /// <summary>Ширина наклейки в миллиметрах (как хранится в шаблоне).</summary>
    public float WidthMm { get; set; }

    /// <summary>Высота наклейки в миллиметрах.</summary>
    public float HeightMm { get; set; }

    /// <summary>
    /// Сколько точек принтера в одном миллиметре — тот же коэффициент, которым порт собирает
    /// задание (у GoLabel при 200 dpi это 7.99, не ровно dpi/25.4). Координаты объектов в DTO —
    /// в этих точках; мм = точки / <see cref="DotsPerMm"/>.
    /// </summary>
    public float DotsPerMm { get; set; }

    /// <summary>DPI из шаблона — для показа.</summary>
    public float Dpi { get; set; }

    /// <summary>Настройки страницы (Setup) — как в диалоге GoLabel.</summary>
    public TemplateSetupDto Setup { get; set; } = new();

    public float MaxObjectXDots { get; set; }
    public float MaxObjectYDots { get; set; }
    public float MaxFigureWidthDots { get; set; }
    public float MaxFigureHeightDots { get; set; }

    public List<TemplateEditorShapeDto> Shapes { get; set; } = [];

    /// <summary>Шрифты хранилища (П17): канва подключает их через @font-face (/fonts/file/…).</summary>
    public List<EditorFontDto> Fonts { get; set; } = [];

    /// <summary>Счётчики (C00…) с непустым форматом — «C00», «C01» и т.д.</summary>
    public List<string> Counters { get; set; } = [];

    /// <summary>Переменные (V00…) с непустым форматом.</summary>
    public List<string> Variables { get; set; } = [];

    public bool HasRecordSource { get; set; }

    /// <summary>
    /// EZPL-текст задания, собранный портом (П5): команды принтера, растровые Q-блоки заменены
    /// метками. Не собралось — причина: это и есть отладка П5.
    /// </summary>
    public string EzplText { get; set; } = "";

    public bool EzplOk { get; set; }

    /// <summary>Имя файла шаблона и его размер после последнего сохранения.</summary>
    public string FileName { get; set; } = "";

    public long Size { get; set; }
}

/// <summary>
/// Настройки страницы — те же поля, что в диалоге GoLabel «Настройки страницы»:
/// размер носителя (вкладка 1), размещение на листе (вкладка 2), тип бумаги (вкладка 3).
/// Единицы хранения: размеры в мм, отступы и координаты объектов — точки принтера.
/// </summary>
public class TemplateSetupDto
{
    // ── Вкладка 1: размер носителя ────────────────────────────────────────────

    /// <summary>Ширина наклейки в мм.</summary>
    public float WidthMm { get; set; }

    /// <summary>Высота наклейки в мм.</summary>
    public float HeightMm { get; set; }

    /// <summary>Отступ слева, точек принтера.</summary>
    public int LeftMarginDots { get; set; }

    /// <summary>Отступ справа, точек принтера (Layout.RightMargin).</summary>
    public int RightMarginDots { get; set; }

    /// <summary>Отступ сверху, точек принтера.</summary>
    public int TopMarginDots { get; set; }

    /// <summary>Отступ снизу, точек принтера (Layout.BottomMargin).</summary>
    public int BottomMarginDots { get; set; }

    // ── Вкладка 2: размещение ─────────────────────────────────────────────────

    /// <summary>0 — печать по отдельным этикеткам, 1 — печать на целом листе (Layout.LabelMode).</summary>
    public int LabelMode { get; set; }

    /// <summary>Коэффициент перевода для измерений в настройках страницы.</summary>
    public float? DotsPerMm { get; set; }

    /// <summary>Сколько наклеек по горизонтали в выбранном режиме.</summary>
    public int HorAcross { get; set; } = 1;

    /// <summary>Сколько наклеек по вертикали на листе.</summary>
    public int VerAcross { get; set; } = 1;

    /// <summary>Зазор между наклейками по горизонтали, мм.</summary>
    public float HorGapMm { get; set; }

    /// <summary>Зазор между наклейками по вертикали, мм.</summary>
    public float VerGapMm { get; set; }

    /// <summary>Порядок печати: 0 — копировать, 1 — слева направо, 2 — сверху вниз
    /// (AcrossType из шаблона).</summary>
    public int AcrossType { get; set; }

    /// <summary>Форма этикетки на листе: 0 — квадрат, 1 — круг, 2 — скруглённый
    /// (Layout.Shape из шаблона).</summary>
    public int Shape { get; set; }

    // ── Вкладка 3: тип бумаги ─────────────────────────────────────────────────

    /// <summary>Тип носителя: 0 — этикетка с зазором, 1 — непрерывный, 2 — черная отметка
    /// (LabelType из шаблона).</summary>
    public int LabelType { get; set; }

    /// <summary>Ширина зазора в мм (носитель «с зазором»).</summary>
    public float GapMm { get; set; }

    /// <summary>Длина подачи в мм (непрерывный носитель).</summary>
    public float FeedMm { get; set; }

    /// <summary>Ширина черной отметки в мм.</summary>
    public float BlackMarkMm { get; set; }

    /// <summary>Положение черной отметки в мм.</summary>
    public float BlackMarkPositionMm { get; set; }

    /// <summary>Черная отметка за этикеткой (true, ZSign = +) или внутри этикетки
    /// (false, ZSign = −).</summary>
    public bool BlackMarkAfter { get; set; } = true;

    // ── Общие ─────────────────────────────────────────────────────────────────

    /// <summary>Скорость печати (единицы GoLabel, 1–6).</summary>
    public int Speed { get; set; } = 20;

    /// <summary>Плотность (темнота) печати, 0–19.</summary>
    public int Darkness { get; set; } = 5;

    /// <summary>Копий каждой наклейки.</summary>
    public int Copies { get; set; } = 1;

    /// <summary>Термоперенос (лента, ^AT) — true; прямая печать (^AD) — false.</summary>
    public bool DirectThermal { get; set; }
}

public sealed record TemplateEditorWindowsFormatDto(string Type, string P1 = "", string P2 = "", string P3 = "", string P4 = "");

public sealed record TemplateEditorBarcodeSettingsDto(int Rotation, string Alignment, bool BuiltinFont, float OffsetDots,
    string FontFamily, float FontPoints, int FontStyle, string? Symbology = null,
    string? Subset = null, string? CheckDigit = null, int? BearerStyle = null, int? BearerWidth = null,
    int? QuietZone = null, bool? CustomGuardBar = null, float? GuardHeight = null,
    bool? BuiltinFontSize = null, bool? IsbtAutoChecksum = null, int? BoxThickness = null,
    bool? CenterOnPrint = null, bool? RemoveSerialPadding = null);

public sealed record TemplateBarcodePreviewDto(string? Png, string?[] PartValues);

public sealed record TemplateEditorNewBarcodeDto(TemplateEditorBarcodeSettingsDto Settings, string Data,
    float HeightDots, float NarrowDots, float WideDots, bool Locked = false, bool IsPrint = true,
    string? ItemLabel = null, IReadOnlyList<TemplateBarcodeDataPartDto>? Parts = null, string? DateFormat = null,
    string? TimeFormat = null, bool UseDisplayedObjectValue = true);

public sealed record TemplateEditorBarcodeTargetDto(int TemplateId, int Index, string ExpectedFileHash);

public sealed record TemplateEditorBarcodePreviewDto(TemplateEditorBarcodeTargetDto Target, TemplateEditorNewBarcodeDto Draft,
    string?[]? PreviewRecord = null);

public sealed record TemplateBarcodeDataPartDto(int Kind, string Value, string? LinkItemLabel = null);

public sealed record TemplateEditorTwoDDraftDto(string Data, Dictionary<string, string> Properties,
    int Rotation, string ItemLabel, bool Locked, bool IsPrint, string? LogoBase64 = null,
    IReadOnlyList<TemplateBarcodeDataPartDto>? Parts = null, string? DateFormat = null,
    string? TimeFormat = null, bool UseDisplayedObjectValue = true);

public sealed record TemplateTwoDPreviewInputDto(TemplateEditorBarcodeTargetDto Target,
    TemplateEditorTwoDDraftDto Draft, string?[]? PreviewRecord = null);

public sealed record TemplateTwoDPreviewDto(string? Png, int WidthDots, int HeightDots, double OffsetXDots,
    double OffsetYDots, bool PrintsNative, bool IsValid, string Message, string?[]? PartValues = null);

public sealed record TemplateTextReplaceDto(string Find, string Replace);

public sealed record TemplateEditorTextDraftDto(string Data, string ItemLabel, bool Locked, bool IsPrint,
    Dictionary<string, string> Values, IReadOnlyList<TemplateTextReplaceDto>? Replacements = null,
    IReadOnlyList<TemplateBarcodeDataPartDto>? Parts = null, string? DateFormat = null,
    string? TimeFormat = null, bool UseDisplayedObjectValue = true);

public sealed record TemplateTextPreviewInputDto(TemplateEditorBarcodeTargetDto Target,
    TemplateEditorTextDraftDto Draft, string?[]? PreviewRecord = null);

public sealed record TemplateTextPreviewDto(string? Png, bool IsValid, string Message, string?[]? PartValues = null);

public class TemplateEditorShapeDto
{
    public int RootGroupId { get; set; }
    public float[] TableManualRows { get; set; } = [];
    public float[] TableManualColumns { get; set; } = [];
    public string? LineOrientation { get; set; }
    public Dictionary<string, string> FigureProperties { get; set; } = new();
    public Dictionary<string, string> ImageProperties { get; set; } = new();
    /// <summary>Точки расширения настроек 2D-штрихкода (ключи TwoDProperties, без большого логотипа).</summary>
    public Dictionary<string, string> TwoDProperties { get; set; } = new();

    public bool ImageFromDevice { get; set; }
    public int ImageSourceWidth { get; set; }
    public int ImageSourceHeight { get; set; }
    public string ItemLabel { get; set; } = "";
    public bool Locked { get; set; }
    public bool AllowsNegativePosition { get; set; }
    public bool ShowsData { get; set; }
    public bool HasLinkedData { get; set; }
    public string? LinkedDisplayData { get; set; }

    /// <summary>Позиция в списке объектов — ключ правок.</summary>
    public int Index { get; set; }

    /// <summary>xsi:type из шаблона — имя класса QLabelSDK (Text, WindowText, BarCode…).</summary>
    public string TypeName { get; set; } = "";

    /// <summary>Что за объект человеку: Текст (шрифт принтера) / Текст (Windows) / Штрихкод / …</summary>
    public string KindCaption { get; set; } = "";

    /// <summary>Положение в точках принтера (см. <see cref="TemplateEditorDto.DotsPerMm"/>).</summary>
    public float X { get; set; }

    public float Y { get; set; }

    /// <summary>Размер в точках; у «Текста» принтера размера нет — null.</summary>
    public float? Width { get; set; }

    public float? Height { get; set; }

    /// <summary>Ширина узкой полосы 1D-штрихкода в точках; null — не задана.</summary>
    public float? BarcodeNarrowDots { get; set; }

    public TemplateEditorBarcodeSettingsDto? BarcodeSettings { get; set; }

    public string Data { get; set; } = "";

    public bool IsPrint { get; set; }

    /// <summary>
    /// Объект печатается растром: картинка ниже — ровно то, что уйдёт на принтер. Векторные
    /// (текст принтера, рамки, штрихкод командой) канва рисует сама.
    /// </summary>
    public bool IsRaster { get; set; }

    /// <summary>Растр объекта в PNG (base64); размеры в точках — <see cref="RasterWidthDots"/> и высота.</summary>
    public string? RasterPngBase64 { get; set; }

    /// <summary>Векторный контур штрихкода (1D/2D) в локальных точках принтера (0..<see cref="RasterWidthDots"/>).
    /// Заполнен — канва рисует SVG path и не вставляет PNG. Растр остаётся у картинки и текстов Windows.</summary>
    public string? VectorPath { get; set; }

    public string? BarcodeSymbology { get; set; }

    public bool BarcodeDimensionsEditable { get; set; }

    public int RasterWidthDots { get; set; }

    public int RasterHeightDots { get; set; }

    /// <summary>Смещение левого верхнего угла PNG от точки X/Y EZPX.</summary>
    public double RasterOffsetXDots { get; set; }

    public double RasterOffsetYDots { get; set; }

    public string ResizeMode { get; set; } = "none";

    /// <summary>Физические толщины сторон QRectangle в точках, не размеры блока.</summary>
    public float RectangleHStrokeDots { get; set; }
    public float RectangleVStrokeDots { get; set; }

    /// <summary>Стиль эллипса для геометрического предпросмотра, не для записи EZPX.</summary>
    public TemplateEditorEllipsePaintDto? EllipsePaint { get; set; }

    /// <summary>
    /// Высота знака «текста принтера» в пунктах (FontHeight шаблона). В предпросмотре GoLabel
    /// она рисуется как FontHeight × Dpi/72 точек (Text.Draw, QLabelSDK/Text.cs:2860), в мм это
    /// FontHeight × 25.4/72.
    /// </summary>
    public float FontHeightPoints { get; set; } = 1f;

    /// <summary>Семейство из FontCmd — у текста Windows/TrueType; у остальных пусто (П17).</summary>
    public string FontFamily { get; set; } = "";

    /// <summary>Шрифт Windows (TrueType_Font) — на канве берёт семейство из хранилища шрифтов.</summary>
    public bool FontIsTrueType { get; set; }

    /// <summary>Подпись нативного типа и слота; только для текста принтера.</summary>
    public string? PrinterFontType { get; set; }

    /// <summary>
    /// Встроенный шрифт принтера (BuiltIn_Bitmap_Font): <see cref="FontHeightPoints"/> у него —
    /// множитель экранного растра, а не пункты; размер на канве —
    /// <see cref="BuiltInFontPixels"/> × FontHeight в точках файла.
    /// </summary>
    public bool FontIsBuiltIn { get; set; }

    /// <summary>Высота растра встроенного шрифта (IBfonts, таблица порта печати) в точках файла.</summary>
    public float BuiltInFontPixels { get; set; }

    /// <summary>
    /// Ширина самой длинной строки «текста принтера» в точках — замер тем же кодом, что печать
    /// (<c>PrinterTextWidth</c>: TrueType — шрифт из FontCmd, встроенный — экранный образ
    /// IBfonts). null — замер не удался (шрифта нет в Windows), канва рисует рамку по оценке.
    /// </summary>
    public float? TextFrameWidthDots { get; set; }

    /// <summary>Выравнивание строк в блоке (TextAlign GoLabel): Left/Center/Right/Distributed.</summary>
    public string TextAlign { get; set; } = "";

    /// <summary>
    /// Межстрочный шаг блока в точках на единицу FontHeight (П17.6): тот же замер, что у
    /// печати (высота строки Font.Height через GDI+): встроенный шрифт — экранного образа
    /// слота, TrueType — шрифта FontCmd на пункт кегля. Канва умножает на текущий кегль —
    /// шаг строк на канве совпадает с печатью и при масштабировании меняется ступенями
    /// кегля. null — печать шаг этого шрифта не переносит; канва рисует 1,2 кегля, как раньше.
    /// </summary>
    public float? LineAdvancePerFontUnitDots { get; set; }

    /// <summary>Метрики точного экранного блока «Текста» для канвы (TextCanvasLayout.Measure в точках):
    /// em (font-size до scale), базовая линия первой строки, межстрочный шаг и множители scale(sx, sy).
    /// Null — канва рисует запасной вариант прежней разметки.</summary>
    public float? TextEmDots { get; set; }
    public float? TextBaselineDots { get; set; }
    public float? TextLineStepDots { get; set; }
    public float? TextScaleX { get; set; }
    public float? TextScaleY { get; set; }

    /// <summary>
    /// Поворот объекта из Direction: 0/90/180/270 (вертикальные варианты Direction сводятся
    /// к тому же углу — на канве приближение). У растровых объектов поворот уже запечён в PNG,
    /// на канве его не рисуют.
    /// </summary>
    public int RotationDegrees { get; set; }

    public bool Bold { get; set; }

    public bool Italic { get; set; }

    public bool Underline { get; set; }

    /// <summary>
    /// Ширина знака «Текста» принтера (FontWidth): у встроенного шрифта — целочисленный
    /// множитель ширины растра (нативное «Horiz. Расширять»), у TrueType — ширина в пунктах.
    /// П17.10.
    /// </summary>
    public float FontWidth { get; set; } = 1f;

    /// <summary>
    /// TrueType-текст принтера с нормальным соотношением сторон (текущие FontWidth == FontHeightPoints,
    /// как в TextDialogProperties). Вычисляется от живых полей черновика, чтобы после правки высоты
    /// или ширины знака на панели режим ресайза менялся сразу.
    /// </summary>
    public bool NormalRatio => FontIsTrueType && Math.Abs(FontWidth - FontHeightPoints) < 0.001f;

    /// <summary>
    /// Соотношение сторон текста Windows (FontWidth к FontHeight, нативное «Соотношение
    /// сторон»); null — у объекта его нет. П17.10.
    /// </summary>
    public float? FontWidthRatio { get; set; }
    public string? WindowsDirection { get; set; }
    public float? WindowsAngle { get; set; }
    public string? BoxAlignment { get; set; }
    public bool? WindowsSpaceCropping { get; set; }
    public TemplateEditorWindowsFormatDto? WindowsFormat { get; set; }

    /// <summary>«Повернуть» доступно: plain-углы Direction у текста принтера и Windows (П17.10).</summary>
    public bool DirectionEditable { get; set; }

    /// <summary>Вертикальное выравнивание текстового поля (BoundingAlignment): Top/Center/Bottom.</summary>
    public string BoundingAlignment { get; set; } = "";

    /// <summary>Авто-подбор кегля под окно (AutoFontResize) у GdiWindowTextBox; null — поля нет.</summary>
    public bool? AutoFontResize { get; set; }

    /// <summary>Флаги «Текста» принтера (П17.10, блок «Управление объектами»): печать переносит
    /// все пять (флаги I/E/M команды, часы в данных, удаление пустых при заполнении).</summary>
    public bool IsCheckDigit { get; set; }

    public bool IsInverse { get; set; }

    public bool IsUTF8 { get; set; }

    public bool UsePrinterClock { get; set; }

    public bool RemoveEmpty { get; set; }
}

public class TemplateEditorEllipsePaintDto
{
    public float StrokeDots { get; set; }
    public bool DrawStroke { get; set; }
    public float[] DashPattern { get; set; } = [];
    public string? HatchPngBase64 { get; set; }
}

/// <summary>Шрифт хранилища для @font-face канвы (П17): семейство и имя файла в /fonts/file/…</summary>
public sealed record EditorFontDto(string Family, string FileName);

public sealed record TemplateLanDto(string IPv4, int Port);

public class TemplateEditorChangesDto
{
    public int TemplateId { get; set; }

    public List<TemplateEditorShapeChangeDto> Changes { get; set; } = [];

    public string?[]? PreviewRecord { get; set; }

    /// <summary>Порядок слоёв сверху вниз, по индексам исходного файла.</summary>
    public List<int>? ShapeOrder { get; set; }
    public List<int>? GroupSelection { get; set; }
    public bool Ungroup { get; set; }

    /// <summary>Правка настроек страницы; null — не менять.</summary>
    public TemplateSetupChangeDto? Setup { get; set; }

    public Dictionary<string, double> PrinterChanges { get; set; } = new();
    public string? BindPrinterModelId { get; set; }
    public string? ExpectedFileHash { get; set; }
    public bool PageOnly { get; set; }
}

/// <summary>Новый объект кнопкой панели инструментов (П17.4). Вид — имена EzpxShapeKinds:
/// text, windowtext, barcode, line, rect, image. Место клика — мм от начала подачи.</summary>
public class TemplateEditorAddShapeDto
{
    public int TemplateId { get; set; }

    public string Kind { get; set; } = "";

    /// <summary>Нативное имя 1D-символики для kind=barcode. Без выбора вставляется Code 39.</summary>
    public string? BarcodeSymbology { get; set; }

    public TemplateEditorNewBarcodeDto? BarcodeDraft { get; set; }

    public string?[]? PreviewRecord { get; set; }

    public float XMm { get; set; }

    public float YMm { get; set; }

    /// <summary>Размеры, заданные протяжкой. При обычном клике оба значения null.</summary>
    public float? WidthMm { get; set; }

    public float? HeightMm { get; set; }

    public bool VerticalLine { get; set; }

    /// <summary>Для картинки (kind=image): содержимое файла base64 и исходное имя;
    /// у остальных видов null.</summary>
    public string? FileContentBase64 { get; set; }

    public string? FileName { get; set; }

    public string? ExpectedFileHash { get; set; }
}

public class TemplateEditorShapeChangeDto
{
    public Dictionary<string, string>? FigureProperties { get; set; }
    public Dictionary<string, string>? ImageProperties { get; set; }
    /// <summary>Точечные правки настроек 2D; ключи и значения валидирует TwoDProperties.Apply.</summary>
    public IReadOnlyDictionary<string, string>? TwoDProperties { get; set; }

    /// <summary>Точечные правки текста; нативные ключи валидирует EzpxTextProperties.</summary>
    public IReadOnlyDictionary<string, string>? TextProperties { get; set; }
    public string? ItemLabel { get; set; }
    public bool? Locked { get; set; }
    public bool? IsPrint { get; set; }

    public int Index { get; set; }

    public float? X { get; set; }

    public float? Y { get; set; }

    public float? Width { get; set; }

    public float? Height { get; set; }

    /// <summary>Ширина узкой полосы 1D-штрихкода в точках; null — не задана.</summary>
    public float? BarcodeNarrowDots { get; set; }

    public TemplateEditorBarcodeSettingsDto? BarcodeSettings { get; set; }

    /// <summary>Данные объекта: текст, код переменной, подпись штрихкода. null — не менять.</summary>
    public string? Data { get; set; }

    /// <summary>Множитель кегля текста (FontHeight и FontWidth) при масштабировании мышью;
    /// null — не менять. Только для «Текста» — у него размеров нет, масштаб меняет шрифт.</summary>
    public float? FontScale { get; set; }

    /// <summary>Выравнивание строк блока: Left/Center/Right (П17.4, верхняя панель);
    /// null — не менять. Только для «Текста».</summary>
    public string? TextAlign { get; set; }

    /// <summary>Полужирный (флаг стиля FontCmd); null — не менять. Только для «Текста».</summary>
    public bool? Bold { get; set; }

    /// <summary>Курсив; null — не менять. Только для «Текста».</summary>
    public bool? Italic { get; set; }

    /// <summary>Подчёркнутый; null — не менять. Только для «Текста».</summary>
    public bool? Underline { get; set; }

    /// <summary>Семейство шрифта (FontCmd, тексты Windows); null — не менять. Только для «Текста».</summary>
    public string? FontFamily { get; set; }

    /// <summary>Высота шрифта в пунктах (FontHeight, тексты Windows); null — не менять.
    /// Только для «Текста».</summary>
    public float? FontHeightPoints { get; set; }

    /// <summary>Удалить объект. Индексы остальных сдвигаются — правки одного запроса
    /// применяются по порядку, поэтому удаление ставят последним.</summary>
    public bool Remove { get; set; }
}

/// <summary>Правка настроек страницы; null-поля не меняются.</summary>
public class TemplateSetupChangeDto
{
    public float? WidthMm { get; set; }

    public float? HeightMm { get; set; }

    public float? GapMm { get; set; }

    public int? LeftMarginDots { get; set; }

    public int? RightMarginDots { get; set; }

    public int? TopMarginDots { get; set; }

    public int? BottomMarginDots { get; set; }

    /// <summary>Режим размещения: 0 — отдельные этикетки, 1 — целый лист.</summary>
    public int? LabelMode { get; set; }

    public int? HorAcross { get; set; }

    public int? VerAcross { get; set; }

    public float? HorGapMm { get; set; }

    public float? VerGapMm { get; set; }

    /// <summary>Порядок печати: 0 — копировать, 1 — слева направо, 2 — сверху вниз.</summary>
    public int? AcrossType { get; set; }

    /// <summary>Форма этикетки: 0 — квадрат, 1 — круг, 2 — скруглённый.</summary>
    public int? Shape { get; set; }

    /// <summary>Тип носителя: 0 — с зазором, 1 — непрерывный, 2 — черная отметка.</summary>
    public int? LabelType { get; set; }

    public float? FeedMm { get; set; }

    public float? BlackMarkMm { get; set; }

    public float? BlackMarkPositionMm { get; set; }

    /// <summary>Черная отметка за этикеткой (+) — true; внутри этикетки (−) — false.</summary>
    public bool? BlackMarkAfter { get; set; }

    public int? Speed { get; set; }

    public int? Darkness { get; set; }

    public int? Copies { get; set; }

    public bool? DirectThermal { get; set; }
}

public class TemplatePreviewDto
{
    /// <summary>Свежие растры тех объектов, чьи данные правили: индекс → PNG base64.</summary>
    public Dictionary<int, string> Rasters { get; set; } = new();

    /// <summary>Свежие векторные контуры штрихкодов после правок: индекс → path d (в точках).</summary>
    public Dictionary<int, string> VectorPaths { get; set; } = new();

    /// <summary>Размер растра в точках принтера [ширина, высота] по индексу — для рамки на канве.</summary>
    public Dictionary<int, int[]> RasterSizes { get; set; } = new();

    /// <summary>Смещение начала растра от координат объекта [X, Y] в точках принтера.</summary>
    public Dictionary<int, double[]> RasterOffsets { get; set; } = new();

    /// <summary>Ширина самой длинной строки «Текста» принтера в точках после правок (П17.10).</summary>
    public Dictionary<int, float> TextFrames { get; set; } = new();

    /// <summary>Актуальный якорь объекта [X, Y] в точках после правок (пересчёт центра при повороте растров).</summary>
    public Dictionary<int, float[]> Positions { get; set; } = new();

    /// <summary>Метрики блока «Текста» после правок: [em, baseline0, lineStep, scaleX, scaleY].</summary>
    public Dictionary<int, float[]> TextMetrics { get; set; } = new();
}
