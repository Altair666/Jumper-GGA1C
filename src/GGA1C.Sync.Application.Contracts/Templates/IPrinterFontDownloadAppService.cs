using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace GGA1C.Sync.Templates;

/// <summary>Строка реестра загруженных в принтер шрифтов (внутренние / азиатские / мягкие / TTOT / таблицы).</summary>
[Serializable]
public class PrinterFontSlotDto
{
    public string Kind { get; set; } = ""; // ttot, charset, soft, asian
    /// <summary>0..26 (ttot/charset, 0 = Built-in), 0..25 (soft), 0..3 (asian).</summary>
    public int Index { get; set; }
    /// <summary>ID слота: "A".."Z", "" для Built-in, "1".."4" для азиатских.</summary>
    public string SlotId { get; set; } = "";
    public string Caption { get; set; } = "";
    public string Name { get; set; } = "";
    public string FamilyName { get; set; } = "";
    public int PointSize { get; set; }
    public int FaceHeight { get; set; }
    public string FontType { get; set; } = "";
    public string FontId { get; set; } = "";
    public string Encoding { get; set; } = "";
}

[Serializable]
public class PrinterFontDownloadInputDto
{
    public string Kind { get; set; } = "";
    public int SlotIndex { get; set; }
    public string Host { get; set; } = TestPrintDefaults.Host;
    public int Port { get; set; } = TestPrintDefaults.Port;

    /// <summary>Байты .ttf (ttot) или .bin (charset).</summary>
    public byte[]? FileBytes { get; set; }
    public string FileName { get; set; } = "";
    public string? CustomName { get; set; }

    /// <summary>Мягкий шрифт: семейство, размер в пунктах, начертание.</summary>
    public string FontFamily { get; set; } = "Arial";
    public int PointSize { get; set; } = 12;
    public bool Bold { get; set; }

    /// <summary>Азиатский шрифт: CT / CN / JP / KO и размер матрицы 16 или 24.</summary>
    public string Language { get; set; } = "CN";
    public int DotSize { get; set; } = 16;
}

[Serializable]
public class PrinterFontDownloadResultDto
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    public long BytesSent { get; set; }
    public PrinterFontSlotDto? Slot { get; set; }
}

public interface IPrinterFontDownloadAppService : IApplicationService
{
    Task<List<PrinterFontSlotDto>> GetSlotsAsync();
    Task<PrinterFontDownloadResultDto> DownloadAsync(PrinterFontDownloadInputDto input);
}
