using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GGA1C.Sync.Printing.GoLabel.Fonts;

/// <summary>
/// Формирование пакетов загрузки шрифтов принтера и их передача по TCP:9100 в точности
/// по протоколу GoLabel II (TTOTFontDialog, FontTableDialog, SoftFontDialog, DownloadDialog):
/// сырые байты .dat без обёрток, куски по 1024 байта, пауза 0 мс для TTF и 100 мс для остальных.
/// </summary>
public static class PrinterFontPackage
{
    public const int ChunkSize = 1024;
    public const int ConnectTimeoutMs = 10000;
    private const int WriteTimeoutMs = 30_000;

    public static string LetterOf(int letterIndex)
    {
        if (letterIndex < 1 || letterIndex > 26) throw new ArgumentOutOfRangeException(nameof(letterIndex));
        return ((char)('A' + letterIndex - 1)).ToString();
    }

    /// <summary>Подпись строки True Type в реестре: «Built-in» или «TA: Times New Roman».</summary>
    public static string TtotCaption(int index, string? name) => index switch
    {
        <= 0 => "Built-in",
        _ => $"T{LetterOf(index)}: {(name ?? "").Trim()}"
    };

    public static string CharSetCaption(int index, string? fileName) => index switch
    {
        <= 0 => "Built-in",
        _ => $"T{LetterOf(index)}: {(fileName ?? "").Trim()}"
    };

    public static string SoftCaption(int slotIndex, string face, int pointSize)
        => $"V{LetterOf(slotIndex + 1)}: {face} (Size: {pointSize})";

    public static string AsianCaption(int slotIndex, string face, int height)
        => $"AZ{slotIndex + 1}: {face} (Size: {height}x{height})";

    /// <summary>
    /// TTF-пакет: «~MDELC,&lt;L&gt;\r\n» + «~H,TTF,&lt;L&gt;&lt;имя&gt;,&lt;длина&gt;\r» + сырые байты .ttf.
    /// Индекс строки 1..26 (слот A..Z).
    /// </summary>
    public static (byte[] Data, string FontName, string Family) BuildTtfDat(int slotIndex, byte[] ttfBytes, string? customName)
    {
        if (slotIndex < 1 || slotIndex > 26) throw new ArgumentOutOfRangeException(nameof(slotIndex));
        if (!FontFamilyReader.HasFontMagic(ttfBytes))
            throw new InvalidDataException("Выбранный файл не является шрифтом TrueType/OpenType (.ttf/.otf).");
        string family = FontFamilyReader.TryReadFamily(ttfBytes) ?? "Font";
        string fontName = string.IsNullOrWhiteSpace(customName) ? family : customName.Trim();
        if (fontName.Length > 64) fontName = fontName[..64];
        string letter = LetterOf(slotIndex);
        string header = $"~MDELC,{letter}\r\n~H,TTF,{letter}{fontName},{ttfBytes.Length}\r";
        byte[] headBytes = Encoding.ASCII.GetBytes(header);
        byte[] result = new byte[headBytes.Length + ttfBytes.Length];
        Buffer.BlockCopy(headBytes, 0, result, 0, headBytes.Length);
        Buffer.BlockCopy(ttfBytes, 0, result, headBytes.Length, ttfBytes.Length);
        return (result, fontName, family);
    }

    /// <summary>
    /// Таблица кодировок (Character Set): «\r\n~MEDLB,&lt;L&gt;\r\n~H,TTF_TABLE,&lt;L&gt;&lt;файл&gt;,&lt;длина&gt;\r» + байты .bin.
    /// Индекс строки 1..26 (слот A..Z).
    /// </summary>
    public static byte[] BuildFontTableDat(int slotIndex, string fileName, byte[] binBytes)
    {
        if (slotIndex < 1 || slotIndex > 26) throw new ArgumentOutOfRangeException(nameof(slotIndex));
        if (binBytes == null || binBytes.Length == 0) throw new InvalidDataException("Файл таблицы кодировок пуст.");
        string clean = Path.GetFileName(string.IsNullOrWhiteSpace(fileName) ? "table.bin" : fileName.Trim());
        string letter = LetterOf(slotIndex);
        string header = $"\r\n~MEDLB,{letter}\r\n~H,TTF_TABLE,{letter}{clean},{binBytes.Length}\r";
        byte[] headBytes = Encoding.ASCII.GetBytes(header);
        byte[] result = new byte[headBytes.Length + binBytes.Length];
        Buffer.BlockCopy(headBytes, 0, result, 0, headBytes.Length);
        Buffer.BlockCopy(binBytes, 0, result, headBytes.Length, binBytes.Length);
        return result;
    }

    public static async Task SendToPrinterAsync(
        byte[] data, string host, int port, int interChunkDelayMs, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(host)) throw new ArgumentException("Не указан адрес принтера.", nameof(host));
        if (port is < 1 or > 65535) throw new ArgumentOutOfRangeException(nameof(port));

        using var client = new TcpClient();
        using var connectCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        connectCts.CancelAfter(ConnectTimeoutMs);
        try
        {
            await client.ConnectAsync(host.Trim(), port, connectCts.Token).ConfigureAwait(false);
            // Таймаут подключения действует только на ConnectAsync: дальше снимаем его,
            // иначе длительная передача (сотни КБ с паузой 100 мс на КБ) обрывалась бы через 10 с.
            connectCts.CancelAfter(Timeout.InfiniteTimeSpan);
            using var stream = client.GetStream();
            int delay = Math.Max(0, interChunkDelayMs);
            for (int offset = 0; offset < data.Length; offset += ChunkSize)
            {
                int count = Math.Min(ChunkSize, data.Length - offset);
                using var writeCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                writeCts.CancelAfter(WriteTimeoutMs);
                await stream.WriteAsync(data.AsMemory(offset, count), writeCts.Token).ConfigureAwait(false);
                if (delay > 0 && offset + count < data.Length)
                    await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
            }
            await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
            // Даём принтеру принять последний пакет перед закрытием сокета.
            client.Client.LingerState = new LingerOption(true, 5);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"Принтер {host}:{port} не ответил вовремя (таймаут подключения {ConnectTimeoutMs / 1000} с или передачи {WriteTimeoutMs / 1000} с на блок).");
        }
        catch (SocketException ex)
        {
            throw new IOException($"Не удалось передать данные на {host}:{port}: {ex.Message}", ex);
        }
    }
}
