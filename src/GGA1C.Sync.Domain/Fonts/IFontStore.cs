using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace GGA1C.Sync.Fonts;

public sealed record FontFileEntry(string FileName, long SizeBytes, DateTime LastWriteUtc);

/// <summary>
/// Хранилище файлов шрифтов сервера (П17): TTF/OTF для канвы редактора (<c>@font-face</c> через
/// <c>/fonts/file/…</c>) и для GDI+-рендера. Ключ — очищенное имя файла; до FastAPI-сервиса
/// файлов на NAS (карточка «ФАЙЛ») папка — <c>Fonts:Folder</c>. Семейство шрифта хранилище не
/// знает: его читает <c>FontFamilyReader</c> из Printing.GoLabel.
/// </summary>
public interface IFontStore
{
    /// <summary>Сохранить содержимое; имя очищается, занятое — с числовым суффиксом. Возвращает имя.</summary>
    Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default);

    /// <summary>Все файлы хранилища, по имени.</summary>
    Task<IReadOnlyList<FontFileEntry>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Открыть файл на чтение. Нет файла — <see cref="FileNotFoundException"/>.</summary>
    Task<Stream> OpenAsync(string fileName, CancellationToken cancellationToken = default);

    /// <summary>Есть ли файл с таким именем.</summary>
    Task<bool> ExistsAsync(string fileName, CancellationToken cancellationToken = default);

    /// <summary>Удалить файл; нет файла — не ошибка.</summary>
    Task DeleteAsync(string fileName, CancellationToken cancellationToken = default);
}
