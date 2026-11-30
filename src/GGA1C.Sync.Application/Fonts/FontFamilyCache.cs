// П17: кэш семейств шрифтов хранилища. После заливки системных шрифтов в хранилище сотни
// файлов, и читать PrivateFontCollection на каждый запрос списка нельзя. Ключ — имя файла,
// значение валидируется размером и временем записи: перезаписали файл — семейство перечитается.
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace GGA1C.Sync.Fonts;

public class FontFamilyCache : ISingletonDependency
{
    private readonly ConcurrentDictionary<string, (DateTime WriteUtc, long Size, string? Family)> _cache = new();

    /// <summary>Семейство файла из хранилища; не шрифт или не читается — null.</summary>
    public async Task<string?> GetFamilyAsync(IFontStore store, FontFileEntry entry)
    {
        if (_cache.TryGetValue(entry.FileName, out var cached)
            && cached.WriteUtc == entry.LastWriteUtc && cached.Size == entry.SizeBytes)
        {
            return cached.Family;
        }

        string? family = null;
        try
        {
            await using var stream = await store.OpenAsync(entry.FileName);
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory);
            family = Printing.GoLabel.Fonts.FontFamilyReader.TryReadFamily(memory.ToArray());
        }
        catch (FileNotFoundException)
        {
            // Файл исчез между списком и чтением — считаем «не шрифт», следующий список обновит.
        }
        _cache[entry.FileName] = (entry.LastWriteUtc, entry.SizeBytes, family);
        return family;
    }
}
