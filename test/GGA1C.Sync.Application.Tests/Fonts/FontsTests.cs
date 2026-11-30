using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GGA1C.Sync.Fonts;
using GGA1C.Sync.Printing.GoLabel.Fonts;
using GGA1C.Sync.Templates;
using Volo.Abp.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Modularity;
using Xunit;

namespace GGA1C.Sync.Fonts;

/// <summary>
/// П17: шрифты серверной части — загрузка с проверкой формата и дедупликацией по семейству,
/// защита удаления списком шаблонов и полей. Страница — всем зарегистрированным (просто [Authorize]).
/// Файл шрифта берём настоящий из папки Windows Fonts; нет — тесты ничего не проверяют и проходят
/// (как эталонные тесты печати без GGA1C_GOLDEN_DIR).
/// </summary>
public abstract class FontsTests<TStartupModule> : SyncApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly MemoryFontStore _fonts = new();
    private readonly MemoryFileStore _templateFiles = new();
    private readonly IFontsAppService _service;
    private readonly IPrintTemplatesAppService _templates;
    private readonly IPrintTemplateEditorAppService _editor;

    protected FontsTests()
    {
        _service = GetRequiredService<IFontsAppService>();
        _templates = GetRequiredService<IPrintTemplatesAppService>();
        _editor = GetRequiredService<IPrintTemplateEditorAppService>();
    }

    protected override void AfterAddApplication(IServiceCollection services)
    {
        services.Replace(ServiceDescriptor.Singleton<IFontStore>(_fonts));
        services.Replace(ServiceDescriptor.Singleton<ITemplateFileStore>(_templateFiles));
    }

    [Fact]
    public void Page_Is_For_All_Authenticated_Users()
    {
        // Решение П17 (п. 4): право — просто вход, без Sync.Admin.
        typeof(FontsAppService).GetCustomAttributes<AuthorizeAttribute>()
            .ShouldNotContain(a => a.Policy != null);
    }

    [Fact]
    public void Font_Magic_Accepts_Ttf_And_Otf_Headers()
    {
        // Нескипающий тест магии: настоящий TTF начинается с 00 01 00 00 — у файла тысячи байт.
        FontFamilyReader.HasFontMagic([0x00, 0x01, 0x00, 0x00, 0xFF, 0xFF]).ShouldBeTrue();
        FontFamilyReader.HasFontMagic([0x4F, 0x54, 0x54, 0x4F]).ShouldBeTrue(); // OTTO
        FontFamilyReader.HasFontMagic([0x74, 0x72, 0x75, 0x65]).ShouldBeTrue(); // true
        FontFamilyReader.HasFontMagic([0x00, 0x01]).ShouldBeFalse();
        FontFamilyReader.HasFontMagic("hello, это не шрифт"u8.ToArray()).ShouldBeFalse();
        FontFamilyReader.HasFontMagic(null).ShouldBeFalse();
    }

    [Fact]
    public async Task Upload_Rejects_Non_Font_File()
    {
        await Should.ThrowAsync<UserFriendlyException>(() => _service.UploadAsync(new FontUploadInput
        {
            FileName = "not-a-font.ttf",
            Content = Encoding.ASCII.GetBytes("hello, это не шрифт"),
        }));
        _fonts.Files.ShouldBeEmpty();
    }

    [Fact]
    public async Task Upload_List_Delete_Roundtrip()
    {
        var bytes = TestFontBytes();
        if (bytes == null)
        {
            return;
        }

        var uploaded = await _service.UploadAsync(new FontUploadInput { FileName = "font-one.ttf", Content = bytes });
        uploaded.AlreadyPresent.ShouldBeFalse();
        uploaded.Family.ShouldNotBeEmpty();
        uploaded.FileName.ShouldBe("font-one.ttf"); // имя файла сохраняется очищенным; дедупликация — по семейству

        var list = await _service.GetListAsync();
        list.ShouldHaveSingleItem();
        list[0].Family.ShouldBe(uploaded.Family);

        // Тот же шрифт под другим именем: семейство уже в хранилище — ничего не переносим.
        var again = await _service.UploadAsync(new FontUploadInput { FileName = "font-two.otf", Content = bytes });
        again.AlreadyPresent.ShouldBeTrue();
        again.ExistingFileName.ShouldBe(uploaded.FileName);
        (await _service.GetListAsync()).ShouldHaveSingleItem();

        await _service.DeleteAsync(uploaded.FileName);
        (await _service.GetListAsync()).ShouldBeEmpty();
    }

    [Fact]
    public async Task Font_Scale_Edit_Scales_Text_In_Ezpx()
    {
        // П17: масштаб мышью — у «Текста» умножается кегль (FontHeight ×2 при FontScale 2).
        var template = await _templates.UploadAsync(new PrintTemplateUploadDto
        {
            Name = "Шрифт-масштаб", Kind = PrintTemplateKind.ProductLabel, BasePlatformId = 4,
            FileName = "font-scale.ezpx", Content = TemplateWithFont("Arial"),
        });

        var saved = await _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id,
            Changes = [new TemplateEditorShapeChangeDto { Index = 0, FontScale = 2f }],
        });

        var text = saved.Shapes.ShouldHaveSingleItem();
        text.FontHeightPoints.ShouldBe(28f);
        text.FontIsTrueType.ShouldBeTrue();
    }

    [Fact]
    public async Task Delete_Is_Blocked_While_Template_Uses_The_Font()
    {
        var bytes = TestFontBytes();
        if (bytes == null)
        {
            return;
        }
        var family = FontFamilyReader.TryReadFamily(bytes);
        family.ShouldNotBeNull();

        var font = await _service.UploadAsync(new FontUploadInput { FileName = "used.ttf", Content = bytes });
        var template = await _templates.UploadAsync(new PrintTemplateUploadDto
        {
            Name = "Шрифт-тест", Kind = PrintTemplateKind.ProductLabel, BasePlatformId = 4,
            FileName = "font-test.ezpx", Content = TemplateWithFont(family!),
        });

        // Шаблон использует семейство: список с полем, удаление запрещено.
        var usages = await _service.CheckUsageAsync(font.FileName);
        usages.ShouldHaveSingleItem();
        usages[0].TemplateId.ShouldBe(template.Id);
        usages[0].TemplateName.ShouldBe("Шрифт-тест");
        usages[0].Fields.ShouldNotBeEmpty();
        await Should.ThrowAsync<UserFriendlyException>(() => _service.DeleteAsync(font.FileName));
        (await _service.GetListAsync()).ShouldHaveSingleItem();

        // Связей нет — удаляется.
        await _templates.DeleteAsync(template.Id);
        (await _service.CheckUsageAsync(font.FileName)).ShouldBeEmpty();
        await _service.DeleteAsync(font.FileName);
        (await _service.GetListAsync()).ShouldBeEmpty();
    }

    /// <summary>Минимальный EZPX с одним текстом Windows заданного семейства (как в реальном файле GoLabel).</summary>
    private static byte[] TemplateWithFont(string family) => Encoding.UTF8.GetBytes($"""
        <?xml version="1.0" encoding="utf-8"?>
        <PrintJob xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
        <FormatVersion>1</FormatVersion><GraphicMode>false</GraphicMode><PrinterLanguage>EZPL</PrinterLanguage>
        <Label><qlabel>
        <GraphicShape xsi:type="Text" Style="Cross" IsPrint="true" Direction="Angle0" X="16.5" Y="567.6"
         Alignment="Left" FontScript="Default" TextAlign="Left" FontCmd="{family},14,B" FontType="TrueType_Font"
         Encoding="A" FontId="A" FontHeight="14" FontWidth="14" IsUTF8="true" UsePrinterClock="true">
        <qHitOnCircumferance>false</qHitOnCircumferance><Id>1</Id><Name>Поле-шрифт</Name>
        <Data>проверка шрифта</Data>
        <BoundRect><Location><X>0</X><Y>0</Y></Location><Size><Width>100</Width><Height>30</Height></Size></BoundRect>
        </GraphicShape>
        </qlabel><EncryptPwd>true</EncryptPwd></Label>
        <Setup LabelWidth="104" LabelLength="30"><UnitType>Mm</UnitType><Dpi>203</Dpi></Setup></PrintJob>
        """);

    private static byte[]? TestFontBytes()
    {
        foreach (var dir in new[] { Environment.GetFolderPath(Environment.SpecialFolder.Fonts), @"C:\Windows\Fonts" })
        {
            if (string.IsNullOrWhiteSpace(dir))
            {
                continue;
            }
            foreach (var name in new[] { "arial.ttf", "times.ttf", "segoeui.ttf" })
            {
                var path = Path.Combine(dir, name);
                var bytes = File.Exists(path) ? File.ReadAllBytes(path) : null;
                if (bytes != null && FontFamilyReader.HasFontMagic(bytes))
                {
                    return bytes;
                }
            }
        }
        return null;
    }

    private sealed class MemoryFontStore : IFontStore
    {
        public readonly ConcurrentDictionary<string, byte[]> Files = new(StringComparer.OrdinalIgnoreCase);

        public Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
        {
            using var memory = new MemoryStream();
            content.CopyTo(memory);
            var name = Path.GetFileName(fileName);
            Files[name] = memory.ToArray();
            return Task.FromResult(name);
        }

        public Task<IReadOnlyList<FontFileEntry>> ListAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyList<FontFileEntry> entries = Files
                .Select(kv => new FontFileEntry(kv.Key, kv.Value.Length, DateTime.UtcNow))
                .OrderBy(e => e.FileName)
                .ToList();
            return Task.FromResult(entries);
        }

        public Task<Stream> OpenAsync(string fileName, CancellationToken cancellationToken = default)
        {
            if (!Files.TryGetValue(fileName, out var bytes))
            {
                throw new FileNotFoundException(fileName);
            }
            return Task.FromResult<Stream>(new MemoryStream(bytes, writable: false));
        }

        public Task<bool> ExistsAsync(string fileName, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Files.ContainsKey(fileName));
        }

        public Task DeleteAsync(string fileName, CancellationToken cancellationToken = default)
        {
            Files.TryRemove(fileName, out _);
            return Task.CompletedTask;
        }
    }

    private sealed class MemoryFileStore : ITemplateFileStore
    {
        public readonly ConcurrentDictionary<string, byte[]> Files = new();

        public Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
        {
            using var memory = new MemoryStream();
            content.CopyTo(memory);
            var fileRef = Guid.NewGuid().ToString("N") + Path.GetExtension(fileName);
            Files[fileRef] = memory.ToArray();
            return Task.FromResult(fileRef);
        }

        public Task<Stream> OpenAsync(string fileRef, CancellationToken cancellationToken = default)
        {
            if (!Files.TryGetValue(fileRef, out var bytes))
            {
                throw new FileNotFoundException(fileRef);
            }
            return Task.FromResult<Stream>(new MemoryStream(bytes, writable: false));
        }

        public Task DeleteAsync(string fileRef, CancellationToken cancellationToken = default)
        {
            Files.TryRemove(fileRef, out _);
            return Task.CompletedTask;
        }
    }
}
