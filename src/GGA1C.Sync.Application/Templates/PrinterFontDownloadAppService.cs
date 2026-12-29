using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using GGA1C.Sync.Permissions;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Fonts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace GGA1C.Sync.Templates;

/// <summary>
/// Загрузка шрифтов и таблиц кодировок в принтер из окна «Текст шрифтами принтера».
/// Пакеты и передача — как в GoLabel II; мягкие и азиатские .dat генерируются через 32-битную
/// FontFile.dll из установки GoLabel II отдельным процессом x86 PowerShell в WinForms message loop
/// (CreateCTFontFile/… внутри вызывают ChooseFontW — системный диалог подтверждается автоматически).
/// </summary>
[RemoteService(IsEnabled = false)]
[Authorize(SyncPermissions.Admin)]
public class PrinterFontDownloadAppService : SyncAppService, IPrinterFontDownloadAppService
{
    private const string GoLabelDir = @"C:\Program Files (x86)\GoDEX\GoLabel II";
    private const string DownloadObjectXmlPath = GoLabelDir + @"\DownloadObject.XML";
    private const string PsHostPath = @"C:\Windows\SysWOW64\WindowsPowerShell\v1.0\powershell.exe";
    private const string ScriptLogicalName = "GGA1C.Sync.Templates.fontgen-x86.ps1";
    private const int MaxUploadBytes = 16 * 1024 * 1024;
    private const int NativeTimeoutMs = 100000;

    private static readonly SemaphoreSlim NativeLock = new(1, 1);
    private static readonly SemaphoreSlim StoreLock = new(1, 1);

    private static string StoreDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "GGA1C.Sync");

    private static string StoreFilePath => Path.Combine(StoreDir, "printer-font-slots.json");
    private static string ScriptPath => Path.Combine(StoreDir, "fontgen-x86.ps1");
    private static string TempDir => Path.Combine(StoreDir, "font-tmp");

    public async Task<List<PrinterFontSlotDto>> GetSlotsAsync()
    {
        await StoreLock.WaitAsync();
        try
        {
            return LoadOrCreateStore();
        }
        finally
        {
            StoreLock.Release();
        }
    }

    public async Task<PrinterFontDownloadResultDto> DownloadAsync(PrinterFontDownloadInputDto input)
    {
        if (input == null) return Fail("Пустой запрос загрузки.");
        string kind = (input.Kind ?? "").Trim().ToLowerInvariant();
        string host = (input.Host ?? "").Trim();
        int port = input.Port is >= 1 and <= 65535 ? input.Port : 0;
        if (host.Length == 0) return Fail("Укажите IP-адрес или имя принтера.");
        if (port == 0) return Fail("Укажите корректный TCP-порт принтера (1..65535).");

        byte[]? dat = null;
        string caption = "";
        string name = "";
        string family = "";
        int pointSize = 0, faceHeight = 0;
        int delayMs = 100;
        string targetDesc;

        switch (kind)
        {
            case "ttot":
            {
                if (input.SlotIndex < 1 || input.SlotIndex > 26)
                    return Fail("Для True Type выберите слот от TA до TZ.");
                if (input.FileBytes is not { Length: > 0 })
                    return Fail("Выберите файл шрифта (.ttf/.otf).");
                if (input.FileBytes.Length > MaxUploadBytes)
                    return Fail("Файл шрифта больше 16 МБ.");
                try
                {
                    var (data, fontName, fam) = PrinterFontPackage.BuildTtfDat(input.SlotIndex, input.FileBytes, input.CustomName);
                    dat = data;
                    name = fontName;
                    family = fam;
                    caption = PrinterFontPackage.TtotCaption(input.SlotIndex, fontName);
                    delayMs = 0; // GoLabel DownloadDialog: millionDelay = 0 для TTOTFontDialog
                }
                catch (Exception ex)
                {
                    return Fail(ex.Message);
                }
                targetDesc = caption;
                break;
            }
            case "charset":
            {
                if (input.SlotIndex < 1 || input.SlotIndex > 26)
                    return Fail("Для Character Set выберите слот от TA до TZ.");
                if (input.FileBytes is not { Length: > 0 })
                    return Fail("Выберите файл таблицы кодировок (.bin).");
                if (input.FileBytes.Length > MaxUploadBytes)
                    return Fail("Файл таблицы кодировок больше 16 МБ.");
                string fileName = Path.GetFileName(string.IsNullOrWhiteSpace(input.FileName) ? "table.bin" : input.FileName);
                try
                {
                    dat = PrinterFontPackage.BuildFontTableDat(input.SlotIndex, fileName, input.FileBytes);
                    name = fileName;
                    caption = PrinterFontPackage.CharSetCaption(input.SlotIndex, fileName);
                }
                catch (Exception ex)
                {
                    return Fail(ex.Message);
                }
                targetDesc = caption;
                break;
            }
            case "soft":
            {
                if (input.SlotIndex < 0 || input.SlotIndex > 25)
                    return Fail("Для мягкого шрифта выберите слот от VA до VZ.");
                string face = string.IsNullOrWhiteSpace(input.FontFamily) ? "Arial" : input.FontFamily.Trim();
                int pt = Math.Clamp(input.PointSize, 4, 120);
                var gen = await GenerateNativeAsync("soft", "", face, "", pt, ((char)('A' + input.SlotIndex)).ToString(), 400, input.Bold ? 1 : 0, 0);
                if (!gen.Ok) return Fail(gen.Error);
                dat = gen.Data;
                face = string.IsNullOrWhiteSpace(gen.Face) ? face : gen.Face;
                pointSize = gen.Height > 0 ? gen.Height : pt;
                family = face;
                name = face;
                caption = PrinterFontPackage.SoftCaption(input.SlotIndex, face, pointSize);
                targetDesc = caption;
                break;
            }
            case "asian":
            {
                if (input.SlotIndex < 0 || input.SlotIndex > 3)
                    return Fail("Для азиатского шрифта выберите слот от AZ1 до AZ4.");
                string lang = (input.Language ?? "CN").Trim().ToUpperInvariant();
                if (lang is not ("CT" or "CN" or "JP" or "KO"))
                    return Fail("Неизвестный язык азиатского шрифта.");
                int dotSize = input.DotSize == 24 ? 24 : 16;
                string candidates = lang switch
                {
                    "CT" => "MingLiU",
                    "CN" => "NSimSun|SimSun",
                    "JP" => "MS Mincho|MS Gothic|Yu Gothic",
                    _ => "GulimChe|Gulim"
                };
                string defaultCustom = lang switch
                {
                    "CT" => "Chinese_CT",
                    "CN" => "Chinese_CN",
                    "JP" => "Japan",
                    _ => "Korean"
                };
                string custom = string.IsNullOrWhiteSpace(input.CustomName) ? defaultCustom : input.CustomName.Trim();
                var gen = await GenerateNativeAsync("asian", lang, candidates, custom, dotSize, (input.SlotIndex + 1).ToString(CultureInfo.InvariantCulture), 400, 0, 0);
                if (!gen.Ok) return Fail(gen.Error);
                dat = gen.Data;
                faceHeight = gen.Height > 0 ? gen.Height : dotSize;
                name = faceOutOr(input, gen);
                family = gen.Face;
                caption = PrinterFontPackage.AsianCaption(input.SlotIndex, gen.Face, faceHeight);
                pointSize = faceHeight;
                targetDesc = caption;
                break;
            }
            default:
                return Fail($"Неизвестный тип шрифта «{input.Kind}».");
        }

        try
        {
            await PrinterFontPackage.SendToPrinterAsync(dat!, host, port, delayMs).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "Загрузка шрифта в принтер {Host}:{Port} не удалась ({Caption})", host, port, targetDesc);
            return Fail(ex.Message);
        }

        PrinterFontSlotDto updated;
        await StoreLock.WaitAsync();
        try
        {
            var slots = LoadOrCreateStore();
            updated = BuildUpdatedSlot(kind, input.SlotIndex, slots, caption, name, family, pointSize, faceHeight);
            SaveStore(slots);
        }
        finally
        {
            StoreLock.Release();
        }

        Logger.LogInformation("В принтер {Host}:{Port} загружен ресурс «{Caption}» ({Bytes} байт, вид {Kind})",
            host, port, targetDesc, dat!.Length, kind);

        return new PrinterFontDownloadResultDto
        {
            Ok = true,
            Message = $"Загружено на {host}:{port}: {targetDesc} ({dat.Length} байт).",
            BytesSent = dat.Length,
            Slot = updated
        };
    }

    private static string faceOutOr(PrinterFontDownloadInputDto input, NativeGenResult gen)
        => string.IsNullOrWhiteSpace(gen.Face) ? input.FontFamily : gen.Face;

    private static PrinterFontSlotDto BuildUpdatedSlot(
        string kind, int slotIndex, List<PrinterFontSlotDto> slots,
        string caption, string name, string family, int pointSize, int faceHeight)
    {
        var updated = slots.First(s => s.Kind == kind && s.Index == slotIndex);
        updated.Caption = caption;
        updated.Name = name;
        updated.FamilyName = family;
        updated.PointSize = pointSize;
        updated.FaceHeight = faceHeight;
        return updated;
    }

    private static PrinterFontDownloadResultDto Fail(string message) => new() { Ok = false, Message = message };

    // ── Нативный генератор .dat через x86 FontFile.dll ─────────────────────────

    private sealed record NativeGenResult(bool Ok, byte[] Data, string Face, int Height, string Error);

    private async Task<NativeGenResult> GenerateNativeAsync(
        string mode, string lang, string faceSpec, string custom, int pointSize, string slotChar, int weight, int italic, int dpi)
    {
        await NativeLock.WaitAsync();
        string? outFile = null;
        try
        {
            Directory.CreateDirectory(TempDir);
            EnsureScriptWritten();
            outFile = Path.Combine(TempDir, "gen-" + Guid.NewGuid().ToString("N") + ".dat");

            static string B64(string s) => Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
            string ps = PsHostPath;
            if (!File.Exists(ps)) ps = "powershell.exe";

            var psi = new ProcessStartInfo
            {
                FileName = ps,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = false,
                WindowStyle = ProcessWindowStyle.Hidden,
                WorkingDirectory = StoreDir,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
            psi.ArgumentList.Add("-NoProfile");
            psi.ArgumentList.Add("-NonInteractive");
            psi.ArgumentList.Add("-STA");
            psi.ArgumentList.Add("-File");
            psi.ArgumentList.Add(ScriptPath);
            void Arg(string k, string v) { psi.ArgumentList.Add(k); psi.ArgumentList.Add(v); }
            Arg("-Mode", mode);
            Arg("-Lang", lang);
            Arg("-FaceB64", B64(faceSpec));
            Arg("-CustomB64", B64(custom));
            Arg("-PointSize", pointSize.ToString(CultureInfo.InvariantCulture));
            Arg("-SlotChar", slotChar);
            Arg("-OutFile", outFile);
            Arg("-Weight", weight.ToString(CultureInfo.InvariantCulture));
            Arg("-Italic", italic.ToString(CultureInfo.InvariantCulture));
            Arg("-Dpi", dpi.ToString(CultureInfo.InvariantCulture));

            using var process = new Process { StartInfo = psi, EnableRaisingEvents = true };
            process.Start();
            Task<string> stdoutTask = process.StandardOutput.ReadToEndAsync();
            Task<string> stderrTask = process.StandardError.ReadToEndAsync();
            using var timeoutCts = new CancellationTokenSource(NativeTimeoutMs);
            try
            {
                await process.WaitForExitAsync(timeoutCts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
            {
                try { process.Kill(entireProcessTree: true); } catch { /* уже завершился */ }
                return new NativeGenResult(false, Array.Empty<byte>(), "", 0,
                    "Превышено время создания шрифта в Windows. Процесс генерации остановлен.");
            }
            string stdout = await stdoutTask.ConfigureAwait(false);
            await stderrTask.ConfigureAwait(false);

            string jsonLine = stdout.Split('\n').Select(l => l.Trim()).LastOrDefault(l => l.StartsWith("{", StringComparison.Ordinal)) ?? "";
            if (jsonLine.Length == 0)
                return new NativeGenResult(false, Array.Empty<byte>(), "", 0,
                    "Помощник FontFile.dll завершился с ошибкой (код " + process.ExitCode + ").");

            using var doc = JsonDocument.Parse(jsonLine);
            var root = doc.RootElement;
            int rc = root.GetProperty("rc").GetInt32();
            string face = DecodeB64(root.GetProperty("face").GetString());
            string err = DecodeB64(root.GetProperty("err").GetString());
            string diag = root.TryGetProperty("diag", out var diagEl) ? DecodeB64(diagEl.GetString()) : "";
            int height = root.GetProperty("height").GetInt32();

            if (rc != 0 || !File.Exists(outFile))
            {
                string msg = err.StartsWith("FontNotInstalled", StringComparison.Ordinal)
                    ? "Подходящий шрифт для выбранного языка не установлен в Windows на сервере. Укажите установленный CJK-шрифт."
                    : $"FontFile.dll вернула код {rc}" + (string.IsNullOrWhiteSpace(err) ? "." : ": " + err);
                if (!string.IsNullOrWhiteSpace(diag)) msg += $" ({diag})";
                Logger.LogWarning("FontFile.dll helper failed: rc={Rc}, diag={Diag}", rc, diag);
                return new NativeGenResult(false, Array.Empty<byte>(), face, height, msg);
            }

            if (!string.IsNullOrWhiteSpace(diag)) Logger.LogInformation("FontFile.dll helper OK: {Diag}", diag);
            byte[] bytes = await File.ReadAllBytesAsync(outFile).ConfigureAwait(false);
            return new NativeGenResult(true, bytes, face, height, "");
        }
        catch (Exception ex)
        {
            return new NativeGenResult(false, Array.Empty<byte>(), "", 0, "Ошибка генерации .dat: " + ex.Message);
        }
        finally
        {
            if (outFile != null)
            {
                try { if (File.Exists(outFile)) File.Delete(outFile); } catch { /* временный файл */ }
            }
            NativeLock.Release();
        }
    }

    private static string DecodeB64(string? s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        try { return Encoding.UTF8.GetString(Convert.FromBase64String(s)); }
        catch { return s; }
    }

    private static void EnsureScriptWritten()
    {
        Directory.CreateDirectory(StoreDir);
        var asm = Assembly.GetExecutingAssembly();
        using var stream = asm.GetManifestResourceStream(ScriptLogicalName)
            ?? throw new InvalidOperationException("Встроенный скрипт генерации шрифтов не найден.");
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        byte[] expected = ms.ToArray();
        if (!File.Exists(ScriptPath) || !File.ReadAllBytes(ScriptPath).SequenceEqual(expected))
            File.WriteAllBytes(ScriptPath, expected);
    }

    // ── Хранилище строк реестра ──────────────────────────────────────────────

    private static List<PrinterFontSlotDto> LoadOrCreateStore()
    {
        try
        {
            if (File.Exists(StoreFilePath))
            {
                var saved = JsonSerializer.Deserialize<List<PrinterFontSlotDto>>(File.ReadAllText(StoreFilePath));
                if (saved is { Count: > 0 } && ValidateShape(saved)) return saved;
            }
        }
        catch
        {
            // повреждённый JSON — пересоберём по умолчанию и запишем заново
        }
        var fresh = CreateDefaultSlots();
        try { SaveStore(fresh); } catch { /* каталог может быть недоступен — вернём в памяти */ }
        return fresh;
    }

    private static bool ValidateShape(List<PrinterFontSlotDto> slots) =>
        slots.Count(s => s.Kind == "ttot") == 27
        && slots.Count(s => s.Kind == "charset") == 27
        && slots.Count(s => s.Kind == "soft") == 26
        && slots.Count(s => s.Kind == "asian") == 4;

    private static void SaveStore(List<PrinterFontSlotDto> slots)
    {
        Directory.CreateDirectory(StoreDir);
        string tmp = StoreFilePath + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(slots, new JsonSerializerOptions { WriteIndented = true }), new UTF8Encoding(false));
        File.Move(tmp, StoreFilePath, overwrite: true);
    }

    private static List<PrinterFontSlotDto> CreateDefaultSlots()
    {
        List<string>? xmlTtot = ReadXmlNames("TrueTypeFont");
        List<string>? xmlTable = ReadXmlNames("TrueTypeFontTable");
        List<string>? xmlSoft = ReadXmlNames("DownloadFont");
        List<string>? xmlAsian = ReadXmlNames("AsianFont");

        var list = new List<PrinterFontSlotDto>();
        for (int i = 0; i <= 26; i++)
        {
            string name = xmlTtot != null && i < xmlTtot.Count ? xmlTtot[i] : "";
            list.Add(new PrinterFontSlotDto
            {
                Kind = "ttot",
                Index = i,
                SlotId = i == 0 ? "" : PrinterFontPackage.LetterOf(i),
                Caption = PrinterFontPackage.TtotCaption(i, name),
                Name = i == 0 ? "" : name.Trim(),
                FontType = FontSource.TrueType_Font.ToString(),
                FontId = ((FontIDs)i).ToString(),
                Encoding = ((FontEncodings)i).ToString()
            });
        }
        for (int i = 0; i <= 26; i++)
        {
            string name = xmlTable != null && i < xmlTable.Count ? xmlTable[i] : "";
            list.Add(new PrinterFontSlotDto
            {
                Kind = "charset",
                Index = i,
                SlotId = i == 0 ? "" : PrinterFontPackage.LetterOf(i),
                Caption = PrinterFontPackage.CharSetCaption(i, name),
                Name = i == 0 ? "" : name.Trim(),
                FontType = FontSource.TrueType_Font.ToString(),
                FontId = ((FontIDs)i).ToString(),
                Encoding = ((FontEncodings)i).ToString()
            });
        }
        for (int i = 0; i < 26; i++)
        {
            string name = xmlSoft != null && i < xmlSoft.Count ? xmlSoft[i] : "";
            string caption = string.IsNullOrWhiteSpace(name) ? $"V{(char)('A' + i)}: " : $"V{(char)('A' + i)}: {name.Trim()}";
            list.Add(new PrinterFontSlotDto
            {
                Kind = "soft",
                Index = i,
                SlotId = ((char)('A' + i)).ToString(),
                Caption = caption,
                Name = name.Trim(),
                FontType = FontSource.DownLoad_Bitmap_Font.ToString(),
                FontId = ((FontIDs)(i + 1)).ToString(),
                Encoding = "Default"
            });
        }
        for (int i = 0; i < 4; i++)
        {
            string name = xmlAsian != null && i < xmlAsian.Count ? xmlAsian[i] : "";
            list.Add(new PrinterFontSlotDto
            {
                Kind = "asian",
                Index = i,
                SlotId = (i + 1).ToString(CultureInfo.InvariantCulture),
                Caption = $"AZ{i + 1}: {name.Trim()}",
                Name = name.Trim(),
                FontType = ((FontSource)((int)FontSource.DownLoad_Asia_Font_1 + i)).ToString(),
                FontId = "Default",
                Encoding = "Default"
            });
        }
        return list;
    }

    private static List<string>? ReadXmlNames(string elementLocalName)
    {
        if (!File.Exists(DownloadObjectXmlPath)) return null;
        try
        {
            var doc = XDocument.Load(DownloadObjectXmlPath);
            var rows = doc.Descendants().Where(e => e.Name.LocalName == elementLocalName).ToList();
            if (rows.Count == 0) return null;
            return rows.Select(r => r.Elements().FirstOrDefault(x => x.Name.LocalName == "Name")?.Value ?? "").ToList();
        }
        catch
        {
            return null;
        }
    }
}
