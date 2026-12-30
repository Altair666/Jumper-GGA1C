namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Текст, видимый в GoLabel, и безопасные последовательности EZPL вместо управляющих байтов.</summary>
public static class EzpxBarcodeText
{
    // 31 управляющий знак ASCII 0x01–0x1F в порядке GoLabel InsertText, затем знаки функций Code 128.
    // Хранение — печатные последовательности &S(код) и &G/&B/&A/&F: сырые байты в поток EZPL не попадают,
    // а превью и принтер раскодируют их как коды 1–31.
    private static readonly (string Display, string Stored, int Code, string Label, string ToolTip)[] Mapping =
    [
        ("<SOH>", "&S(1)", 1, "Начало заголовка (0x01)", "Start of Heading — ASCII 0x01"),
        ("<STX>", "&S(2)", 2, "Начало текста (0x02)", "Start of Text — ASCII 0x02"),
        ("<ETX>", "&S(3)", 3, "Конец текста (0x03)", "End of Text — ASCII 0x03"),
        ("<EOT>", "&S(4)", 4, "Конец передачи (0x04)", "End of Transmission — ASCII 0x04"),
        ("<ENQ>", "&S(5)", 5, "Запрос связи (0x05)", "Enquiry — ASCII 0x05"),
        ("<ACK>", "&S(6)", 6, "Подтверждение (0x06)", "Acknowledge — ASCII 0x06"),
        ("<BEL>", "&S(7)", 7, "Звуковой сигнал (0x07)", "Bell — ASCII 0x07"),
        ("<BS>", "&S(8)", 8, "Шаг назад (0x08)", "Backspace — ASCII 0x08"),
        ("<HT>", "&S(9)", 9, "Табуляция (0x09)", "Horizontal Tab — ASCII 0x09"),
        ("<LF>", "&S(10)", 10, "Перевод строки (0x0A)", "Line Feed — ASCII 0x0A"),
        ("<VT>", "&S(11)", 11, "Верт. табуляция (0x0B)", "Vertical Tab — ASCII 0x0B"),
        ("<FF>", "&S(12)", 12, "Перевод формата (0x0C)", "Form Feed — ASCII 0x0C"),
        ("<CR>", "&S(13)", 13, "Возврат каретки (0x0D)", "Carriage Return — ASCII 0x0D"),
        ("<SO>", "&S(14)", 14, "Сдвиг наружу (0x0E)", "Shift Out — ASCII 0x0E"),
        ("<SI>", "&S(15)", 15, "Сдвиг внутрь (0x0F)", "Shift In — ASCII 0x0F"),
        ("<DLE>", "&S(16)", 16, "Управление каналом (0x10)", "Data Link Escape — ASCII 0x10"),
        ("<DC1>", "&S(17)", 17, "Упр. устройством 1 (0x11)", "Device Control 1 — ASCII 0x11"),
        ("<DC2>", "&S(18)", 18, "Упр. устройством 2 (0x12)", "Device Control 2 — ASCII 0x12"),
        ("<DC3>", "&S(19)", 19, "Упр. устройством 3 (0x13)", "Device Control 3 — ASCII 0x13"),
        ("<DC4>", "&S(20)", 20, "Упр. устройством 4 (0x14)", "Device Control 4 — ASCII 0x14"),
        ("<NAK>", "&S(21)", 21, "Неподтверждение (0x15)", "Negative Acknowledge — ASCII 0x15"),
        ("<SYN>", "&S(22)", 22, "Синхронизация (0x16)", "Synchronous Idle — ASCII 0x16"),
        ("<ETB>", "&S(23)", 23, "Конец блока (0x17)", "End of Transmission Block — ASCII 0x17"),
        ("<CAN>", "&S(24)", 24, "Отмена (0x18)", "Cancel — ASCII 0x18"),
        ("<EM>", "&S(25)", 25, "Конец носителя (0x19)", "End of Medium — ASCII 0x19"),
        ("<SUB>", "&S(26)", 26, "Подстановка (0x1A)", "Substitute — ASCII 0x1A"),
        ("<ESC>", "&S(27)", 27, "Управление Esc (0x1B)", "Escape — ASCII 0x1B"),
        ("<FS>", "&S(28)", 28, "Разделитель файлов (0x1C)", "File Separator — ASCII 0x1C"),
        ("<GS>", "&S(29)", 29, "Разделитель групп (0x1D)", "Group Separator — ASCII 0x1D"),
        ("<RS>", "&S(30)", 30, "Разделитель записей (0x1E)", "Record Separator — ASCII 0x1E"),
        ("<US>", "&S(31)", 31, "Разделитель блоков (0x1F)", "Unit Separator — ASCII 0x1F"),
        ("<FNC1>", "&G", 0, "Знак функции 1", "Function 1 — знак функции 1 Code 128"),
        ("<FNC2>", "&B", 0, "Знак функции 2", "Function 2 — знак функции 2 Code 128"),
        ("<FNC3>", "&A", 0, "Знак функции 3", "Function 3 — знак функции 3 Code 128"),
        ("<FNC4>", "&F", 0, "Знак функции 4", "Function 4 — знак функции 4 Code 128"),
    ];

    private static readonly (string Display, string Stored, int Code)[] AsciiMapping =
        Mapping.Where(p => p.Code > 0).Select(p => (p.Display, p.Stored, p.Code)).ToArray();

    public static IReadOnlyList<string> ControlTokens { get; } =
        Array.AsReadOnly(Mapping.Select(p => p.Display).ToArray());

    public static bool UsesControlTokens(BarCodeType type) => type is BarCodeType.Code128Auto or BarCodeType.Code128Subset
        or BarCodeType.Code128CheckDigit or BarCodeType.EAN128;

    public static IEnumerable<string> TokensFor(BarCodeType type) =>
        type == BarCodeType.EAN128 ? ["<FNC1>"] : ControlTokens;

    public static string CommandLabel(string token) =>
        Mapping.FirstOrDefault(p => p.Display == token) is { Display: not null } item ? item.Label : token;

    public static string CommandToolTip(string token) =>
        Mapping.FirstOrDefault(p => p.Display == token) is { Display: not null } item ? item.ToolTip : token;

    public static string ToDisplay(BarCodeType type, string data) => Translate(type, data, display: true);
    public static string FromDisplay(BarCodeType type, string data) => Translate(type, data, display: false);

    private static string Translate(BarCodeType type, string data, bool display)
    {
        if (!UsesControlTokens(type) || string.IsNullOrEmpty(data)) return data;
        if (type == BarCodeType.EAN128)
        {
            return display
                ? data.Replace("&G", "<FNC1>", StringComparison.Ordinal)
                : data.Replace("<FNC1>", "&G", StringComparison.Ordinal);
        }

        if (display)
        {
            data = data.Replace("<<US>", "<US>", StringComparison.Ordinal);
            // Совместимость с файлами GoLabel, где управляющие байты (кроме LF/CR) записаны сырыми символами.
            foreach (var (ui, _, code) in AsciiMapping)
            {
                if (code is 10 or 13) continue;
                data = data.Replace(((char)code).ToString(), ui, StringComparison.Ordinal);
            }
            foreach (var (ui, stored, _) in AsciiMapping)
                data = data.Replace(stored, ui, StringComparison.Ordinal);
            foreach (var (ui, stored, _, _, _) in Mapping.Where(p => p.Code == 0))
                data = data.Replace(stored, ui, StringComparison.Ordinal);
            return data;
        }

        // Сырые управляющие символы (вставка/перенос строки) тоже приводим к печатным токенам.
        foreach (var (ui, _, code) in AsciiMapping)
            data = data.Replace(((char)code).ToString(), ui, StringComparison.Ordinal);
        foreach (var (ui, stored, _) in AsciiMapping)
            data = data.Replace(ui, stored, StringComparison.Ordinal);
        foreach (var (ui, stored, _, _, _) in Mapping.Where(p => p.Code == 0))
            data = data.Replace(ui, stored, StringComparison.Ordinal);
        return data;
    }
}
