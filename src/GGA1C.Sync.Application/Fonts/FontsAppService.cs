// П17: шрифты серверной части. Хранилище — папка Fonts:Folder; страница «Шрифты» во вкладке
// GoLabel — для всех зарегистрированных пользователей (решение 4). Загруженный шрифт попадает в
// канву редактора через /fonts/file/… (@font-face) и в печать — подключением GDI+ (следующий
// шаг П17). Удаление защищено: пока шрифт используется шаблонами, хаб отказывает со списком
// шаблонов и полей (решение 3).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Fonts;
using GGA1C.Sync.Templates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace GGA1C.Sync.Fonts;

[RemoteService(IsEnabled = false)]
[Authorize]
public class FontsAppService : SyncAppService, IFontsAppService
{
    /// <summary>Лимит файла шрифта: 10 МБ хватает с запасом на большие кириллические семейства.</summary>
    public const int MaxSizeBytes = 10 * 1024 * 1024;

    private readonly IFontStore _fonts;
    private readonly ITemplateFileStore _templateFiles;
    private readonly IRepository<PrintTemplate, int> _templates;
    private readonly FontFamilyCache _familyCache;

    public FontsAppService(IFontStore fonts, ITemplateFileStore templateFiles, IRepository<PrintTemplate, int> templates,
        FontFamilyCache familyCache)
    {
        _fonts = fonts;
        _templateFiles = templateFiles;
        _templates = templates;
        _familyCache = familyCache;
    }

    public async Task<IReadOnlyList<FontInfoDto>> GetListAsync()
    {
        var entries = await _fonts.ListAsync();
        var list = new List<FontInfoDto>();
        foreach (var entry in entries)
        {
            list.Add(new FontInfoDto
            {
                FileName = entry.FileName,
                Family = await _familyCache.GetFamilyAsync(_fonts, entry) ?? "",
                SizeBytes = entry.SizeBytes,
                LastWriteUtc = entry.LastWriteUtc,
            });
        }
        return list;
    }

    public async Task<FontUploadResult> UploadAsync(FontUploadInput input)
    {
        if (input.Content is not { Length: > 0 })
        {
            throw new UserFriendlyException("Файл шрифта пуст.");
        }
        if (input.Content.Length > MaxSizeBytes)
        {
            throw new UserFriendlyException($"Файл шрифта больше {MaxSizeBytes / (1024 * 1024)} МБ.");
        }
        if (!FontFamilyReader.HasFontMagic(input.Content))
        {
            throw new UserFriendlyException("Это не файл шрифта: жду TTF или OTF (TrueType/OpenType).");
        }
        var family = FontFamilyReader.TryReadFamily(input.Content);
        if (string.IsNullOrWhiteSpace(family))
        {
            throw new UserFriendlyException("Файл не читается как шрифт: Windows не смог определить семейство.");
        }

        // Решение П17 (п. 2): шрифт с таким семейством уже в хранилище — ничего не переносим.
        foreach (var entry in await _fonts.ListAsync())
        {
            var existingFamily = await _familyCache.GetFamilyAsync(_fonts, entry);
            if (!string.Equals(existingFamily, family, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            return new FontUploadResult
            {
                FileName = entry.FileName,
                Family = family,
                AlreadyPresent = true,
                ExistingFileName = entry.FileName,
            };
        }

        await using var stream = new MemoryStream(input.Content, writable: false);
        var fileName = await _fonts.SaveAsync(stream, input.FileName);
        Logger.LogInformation("Шрифт загружен: «{Family}» ({File}, {Size} байт)", family, fileName, input.Content.Length);
        return new FontUploadResult { FileName = fileName, Family = family };
    }

    public async Task<IReadOnlyList<FontUsageDto>> CheckUsageAsync(string fileName)
    {
        var family = await FamilyOfAsync(fileName);
        var usages = new List<FontUsageDto>();
        if (string.IsNullOrWhiteSpace(family))
        {
            return usages;
        }

        foreach (var template in await _templates.GetListAsync())
        {
            List<string> fields = new();
            try
            {
                await using var stream = await _templateFiles.OpenAsync(template.FileRef);
                using var memory = new MemoryStream();
                await stream.CopyToAsync(memory);
                var editor = EzpxEditor.Load(new MemoryStream(memory.ToArray(), writable: false));
                foreach (var shape in editor.Template.Label.Shapes)
                {
                    switch (shape)
                    {
                        case EzpxText text when text.FontType == FontSource.TrueType_Font
                            && string.Equals(text.FontFamily, family, StringComparison.OrdinalIgnoreCase):
                            fields.Add($"Текст (Windows) «{shape.Name}»: {Snippet(text.Data)}");
                            break;
                        case EzpxBarCode barcode when string.Equals(
                            barcode.CaptionFont.Family, family, StringComparison.OrdinalIgnoreCase):
                            fields.Add($"Штрихкод «{shape.Name}»: подпись {Snippet(barcode.Data)}");
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                // Нечитаемый шаблон не должен блокировать чужие удаления: пишем в журнал и зовём поле битым.
                Logger.LogWarning("Не удалось разобрать шаблон {Id} при поиске шрифта «{Family}»: {Error}",
                    template.Id, family, e.Message);
                fields.Add("(шаблон не читается — разберитесь отдельно)");
            }

            if (fields.Count != 0)
            {
                usages.Add(new FontUsageDto
                {
                    TemplateId = template.Id,
                    TemplateName = template.Name,
                    Fields = fields,
                });
            }
        }
        return usages;
    }

    public async Task DeleteAsync(string fileName)
    {
        var usages = await CheckUsageAsync(fileName);
        if (usages.Count != 0)
        {
            var listing = string.Join(", ", usages.Select(u => $"«{u.TemplateName}»"));
            throw new UserFriendlyException(
                "Шрифт используется шаблонами, удалить нельзя: " + listing +
                ". Снимите шрифт со всех полей этих шаблонов (см. список на странице «Шрифты»).");
        }
        await _fonts.DeleteAsync(fileName);
        Logger.LogInformation("Шрифт удалён из хранилища: {File}", fileName);
    }

    /// <summary>Семейство файла хранилища; файл не читается — null.</summary>
    private async Task<string?> FamilyOfAsync(string fileName)
    {
        try
        {
            await using var stream = await _fonts.OpenAsync(fileName);
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory);
            return FontFamilyReader.TryReadFamily(memory.ToArray());
        }
        catch (FileNotFoundException)
        {
            return null;
        }
    }    private static string Snippet(string data)
    {
        var oneLine = (data ?? "").Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ').Trim();
        return oneLine.Length <= 40 ? "«" + oneLine + "»" : "«" + oneLine[..40] + "…»";
    }
}
