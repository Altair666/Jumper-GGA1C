using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Volo.Abp.DependencyInjection;

namespace GGA1C.Sync.Fonts;

/// <summary>
/// Файлы шрифтов в папке данных вне репозитория (П17). Папка — настройка <c>Fonts:Folder</c>
/// (по умолчанию <c>C:\GGA1C\fonts</c>). Ключ — очищенное имя файла; путь наружу не выходит.
/// </summary>
public class FolderFontStore : IFontStore, ITransientDependency
{
    public const string DefaultFolder = @"C:\GGA1C\fonts";

    private readonly IConfiguration _configuration;

    public FolderFontStore(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string Folder
    {
        get
        {
            var folder = _configuration["Fonts:Folder"];
            return string.IsNullOrWhiteSpace(folder) ? DefaultFolder : folder;
        }
    }

    public async Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Folder);
        var name = UniqueName(Sanitize(fileName));
        var path = Path.Combine(Folder, name);
        var temp = path + ".tmp";
        await using (var file = File.Create(temp))
        {
            await content.CopyToAsync(file, cancellationToken);
        }
        File.Move(temp, path);
        return name;
    }

    public Task<IReadOnlyList<FontFileEntry>> ListAsync(CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Folder);
        List<FontFileEntry> entries = new();
        foreach (var path in Directory.EnumerateFiles(Folder, "*", SearchOption.TopDirectoryOnly))
        {
            var info = new FileInfo(path);
            if (info.Extension != ".tmp")
            {
                entries.Add(new FontFileEntry(info.Name, info.Length, info.LastWriteTimeUtc));
            }
        }
        return Task.FromResult<IReadOnlyList<FontFileEntry>>(entries.OrderBy(e => e.FileName).ToList());
    }

    public Task<Stream> OpenAsync(string fileName, CancellationToken cancellationToken = default)
    {
        var path = PathOf(fileName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Файла шрифта {fileName} нет в хранилище.", fileName);
        }
        return Task.FromResult<Stream>(File.OpenRead(path));
    }

    public Task<bool> ExistsAsync(string fileName, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(File.Exists(PathOf(fileName)));
    }

    public Task DeleteAsync(string fileName, CancellationToken cancellationToken = default)
    {
        var path = PathOf(fileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        return Task.CompletedTask;
    }

    /// <summary>Имя файла — только [0-9a-zA-Z._-], не длиннее 64; иначе «..\..» увела бы за папку.</summary>
    private static string Sanitize(string? fileName)
    {
        var name = string.Join("", (fileName ?? "font.ttf").Where(c =>
            char.IsAsciiLetterOrDigit(c) || c == '.' || c == '_' || c == '-'));
        if (name.Length > 64)
        {
            name = name[^64..];
        }
        if (name.StartsWith('.') || name.Length == 0)
        {
            name = "font.ttf";
        }
        var extension = Path.GetExtension(name).ToLowerInvariant();
        if (extension is not (".ttf" or ".otf"))
        {
            name += ".ttf";
        }
        return name;
    }

    /// <summary>Занятое имя — «имя(1).ext», «имя(2).ext», …</summary>
    private string UniqueName(string name)
    {
        if (!File.Exists(Path.Combine(Folder, name)))
        {
            return name;
        }
        var stem = Path.GetFileNameWithoutExtension(name);
        var extension = Path.GetExtension(name);
        for (var i = 1; ; i++)
        {
            var candidate = $"{stem}({i}){extension}";
            if (!File.Exists(Path.Combine(Folder, candidate)))
            {
                return candidate;
            }
        }
    }

    private string PathOf(string fileName)
    {
        if (string.IsNullOrEmpty(fileName) || fileName.Length > 80
            || !fileName.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' or '(' or ')')
            || fileName.StartsWith('.') || fileName.Contains(".."))
        {
            throw new ArgumentException("Неверное имя файла шрифта.", nameof(fileName));
        }
        return Path.Combine(Folder, fileName);
    }
}
