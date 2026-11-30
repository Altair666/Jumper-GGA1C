using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace GGA1C.Sync.Fonts;

public class FontInfoDto
{
    /// <summary>Имя файла в хранилище — ключ для отдачи и удаления.</summary>
    public string FileName { get; set; } = "";

    /// <summary>Семейство из файла; пусто, если файл не читается как шрифт.</summary>
    public string Family { get; set; } = "";

    public long SizeBytes { get; set; }

    public DateTime LastWriteUtc { get; set; }
}

public class FontUploadInput
{
    public string FileName { get; set; } = "";

    public byte[] Content { get; set; } = [];
}

public class FontUploadResult
{
    public string FileName { get; set; } = "";

    public string Family { get; set; } = "";

    /// <summary>
    /// Шрифт с таким семейством уже был в хранилище — файл не сохранён (по решению П17 для
    /// переноса из принтера: шрифт есть — переносить не нужно).
    /// </summary>
    public bool AlreadyPresent { get; set; }

    /// <summary>Имя уже лежащего файла с тем же семейством.</summary>
    public string? ExistingFileName { get; set; }
}

/// <summary>Шаблон и поля (объекты), в которых найден шрифт — защита удаления (П17, решение 3).</summary>
public class FontUsageDto
{
    public int TemplateId { get; set; }

    public string TemplateName { get; set; } = "";

    /// <summary>«Текст (Windows) «Text_33309843»: …» — что за поле и какие данные.</summary>
    public List<string> Fields { get; set; } = [];
}

/// <remarks>
/// П17, решение пользователя: страница «Шрифты» — для всех зарегистрированных пользователей,
/// поэтому право — просто вход, без Sync.Admin.
/// </remarks>
public interface IFontsAppService : IApplicationService
{
    Task<IReadOnlyList<FontInfoDto>> GetListAsync();

    /// <exception cref="Volo.Abp.UserFriendlyException">Не шрифт, слишком большой или дубликат семейства.</exception>
    Task<FontUploadResult> UploadAsync(FontUploadInput input);

    /// <summary>Где шрифт используется: список шаблонов и полей. Пусто — удалять можно.</summary>
    Task<IReadOnlyList<FontUsageDto>> CheckUsageAsync(string fileName);

    /// <summary>Удалить шрифт. Используется шаблонами — отказ со списком (решение П17: пока связи есть — нельзя).</summary>
    Task DeleteAsync(string fileName);
}
