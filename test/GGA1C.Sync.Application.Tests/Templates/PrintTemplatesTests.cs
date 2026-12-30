using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GGA1C.Sync.Labels;
using GGA1C.Sync.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Modularity;
using Xunit;

namespace GGA1C.Sync.Templates;

/// <summary>
/// П9: шаблоны печати и временная отладочная печать. Файлы — в подменённом хранилище в
/// памяти. Сборка и печать сверяются с эталоном test-print (C:\GGA1C\golden, GGA1C_GOLDEN_DIR) —
/// без эталона эти два теста ничего не проверяют и проходят.
/// </summary>
public abstract class PrintTemplatesTests<TStartupModule> : SyncApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly MemoryFileStore _files = new();
    private readonly IPrintTemplatesAppService _templates;
    private readonly IPrintTemplateEditorAppService _editor;
    private readonly ITemplateTestPrintAppService _testPrint;
    private readonly ILabelClientStore _clients;
    private readonly IRepository<LabelRow, long> _rows;

    protected PrintTemplatesTests()
    {
        _templates = GetRequiredService<IPrintTemplatesAppService>();
        _editor = GetRequiredService<IPrintTemplateEditorAppService>();
        _testPrint = GetRequiredService<ITemplateTestPrintAppService>();
        _clients = GetRequiredService<ILabelClientStore>();
        _rows = GetRequiredService<IRepository<LabelRow, long>>();
    }

    protected override void AfterAddApplication(IServiceCollection services)
    {
        services.Replace(ServiceDescriptor.Singleton<ITemplateFileStore>(_files));
    }

    private static string? GoldenDir(string name)
    {
        var root = Environment.GetEnvironmentVariable("GGA1C_GOLDEN_DIR");
        var dir = string.IsNullOrEmpty(root) ? null : Path.Combine(root, name);
        return dir != null && File.Exists(Path.Combine(dir, "template.ezpx")) ? dir : null;
    }

    private static readonly byte[] Pdf = Encoding.ASCII.GetBytes("%PDF-1.4\n%%EOF\n");

    [Fact]
    public async Task Pdf_Upload_List_Delete()
    {
        var dto = await _templates.UploadAsync(new PrintTemplateUploadDto
        {
            Name = "Паспорт", Kind = PrintTemplateKind.Pdf, BasePlatformId = 4, ModificationId = 7,
            FileName = "passport.pdf", Content = Pdf,
        });
        dto.Size.ShouldBe(Pdf.Length);
        _files.Files.Count.ShouldBe(1);

        (await _templates.GetListAsync(4)).Select(t => t.Id).ShouldContain(dto.Id);
        (await _templates.GetListAsync(5)).ShouldBeEmpty();
        (await _templates.GetListAsync(4, 7)).ShouldHaveSingleItem();

        (await _templates.DownloadAsync(dto.Id)).Content.ShouldBe(Pdf);

        await _templates.DeleteAsync(dto.Id);
        (await _templates.GetListAsync()).ShouldNotContain(t => t.Id == dto.Id);
        _files.Files.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(PrintTemplateKind.Pdf, "a.ezpx")]
    [InlineData(PrintTemplateKind.ProductLabel, "a.pdf")]
    [InlineData(PrintTemplateKind.BoxLabel, "a.ezpx")] // не XML GoLabel
    public async Task Wrong_File_Is_Rejected(PrintTemplateKind kind, string fileName)
    {
        await Should.ThrowAsync<UserFriendlyException>(() => _templates.UploadAsync(new PrintTemplateUploadDto
        {
            Name = "x", Kind = kind, BasePlatformId = 1, FileName = fileName, Content = Pdf,
        }));
        _files.Files.ShouldBeEmpty();
    }

    [Fact]
    public async Task Platform_Is_Required()
    {
        await Should.ThrowAsync<UserFriendlyException>(() => _templates.UploadAsync(new PrintTemplateUploadDto
        {
            Name = "x", Kind = PrintTemplateKind.Pdf, BasePlatformId = 0, FileName = "a.pdf", Content = Pdf,
        }));
    }

    [Fact]
    public void Database_Credentials_Are_Not_Stored()
    {
        var xml = "\uFEFF<PrintJob><DataBase><UserID>a.morozov@test.local</UserID><Password>secret</Password><EncryptPwd>xx</EncryptPwd></DataBase></PrintJob>";
        var cleaned = Encoding.UTF8.GetString(PrintTemplatesAppService.StripDatabaseCredentials(Encoding.UTF8.GetBytes(xml)));
        cleaned.ShouldNotContain("secret");
        cleaned.ShouldNotContain("a.morozov");
        cleaned.ShouldContain("<UserID />");
        cleaned.ShouldContain("<EncryptPwd>false</EncryptPwd>");
        cleaned.ShouldStartWith("\uFEFF");
    }

    [Fact]
    public async Task Legacy_Empty_EncryptPwd_Is_Repaired_In_Exports_And_New_Versions()
    {
        var template = await UploadEditableLabelAsync();
        var stored = _files.Files.ShouldHaveSingleItem();
        var invalid = Encoding.UTF8.GetString(stored.Value).Replace("<EncryptPwd>false</EncryptPwd>", "<EncryptPwd />");
        _files.Files[stored.Key] = Encoding.UTF8.GetBytes(invalid);

        var normalDownload = await _templates.DownloadAsync(template.Id);
        var editorDownload = await _editor.DownloadAsync(template.Id);
        Encoding.UTF8.GetString(normalDownload.Content).ShouldContain("<EncryptPwd>false</EncryptPwd>");
        editorDownload.Content.ShouldBe(normalDownload.Content);
        Encoding.UTF8.GetString(_files.Files[stored.Key]).ShouldBe(invalid);

        await _editor.SaveAsync(new TemplateEditorChangesDto { TemplateId = template.Id });
        _files.Files.Count.ShouldBe(1);
        _files.Files[stored.Key].ShouldBe(Encoding.UTF8.GetBytes(invalid));
        await _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id, Setup = new TemplateSetupChangeDto { WidthMm = 103 },
        });
        var revision = _files.Files.Single(p => p.Key != stored.Key);
        Encoding.UTF8.GetString(revision.Value).ShouldContain("<EncryptPwd>false</EncryptPwd>");
        Encoding.UTF8.GetString(_files.Files[stored.Key]).ShouldBe(invalid);
    }

    [Fact]
    public async Task Width_Is_Limited_To_106Mm_Without_Limiting_Height()
    {
        var template = await UploadEditableLabelAsync();
        var input = new TemplateEditorChangesDto
        {
            TemplateId = template.Id,
            Setup = new TemplateSetupChangeDto { WidthMm = 106.01f, HeightMm = 420 },
        };
        await Should.ThrowAsync<UserFriendlyException>(() => _editor.SaveAsync(input));
        _files.Files.Count.ShouldBe(1);
        (await _editor.OpenAsync(template.Id)).WidthMm.ShouldBe(104);

        input.Setup.WidthMm = 106;
        await _editor.SaveAsync(input);
        var reopened = await _editor.OpenAsync(template.Id);
        reopened.WidthMm.ShouldBe(106);
        reopened.HeightMm.ShouldBe(420);
    }

    [Fact]
    public async Task PageOnlySaveDoesNotCreateEmptyVersionOrAcceptObjectChanges()
    {
        var template = await UploadEditableLabelAsync();
        var original = await _editor.OpenAsync(template.Id);
        var request = new TemplateEditorChangesDto
        {
            TemplateId = template.Id, PageOnly = true, ExpectedFileHash = original.FileHash,
        };
        (await _editor.SaveAsync(request)).FileHash.ShouldBe(original.FileHash);
        _files.Files.Count.ShouldBe(1);
        request.Changes.Add(new TemplateEditorShapeChangeDto { Index = 0, Data = "не сохранять" });
        await Should.ThrowAsync<UserFriendlyException>(() => _editor.SaveAsync(request));
        request.Changes.Clear();
        request.Setup = new TemplateSetupChangeDto { WidthMm = 105 };
        (await _editor.SaveAsync(request)).WidthMm.ShouldBe(105);
        _files.Files.Count.ShouldBe(2);
        await Should.ThrowAsync<UserFriendlyException>(() => _editor.SaveAsync(request));
    }

    [Theory]
    [InlineData("gkv1-oem-box")]
    [InlineData("gkv-avto-box")]
    [InlineData("gkv3-box")]
    [InlineData("gkv3-vm-box")]
    [InlineData("test-print-2")]
    public async Task ObjectSaveWithoutEditsKeepsOriginalBytesAndHash(string sample)
    {
        var root = Environment.GetEnvironmentVariable("GGA1C_GOLDEN_DIR") ?? @"C:\GGA1C\golden";
        var path = Path.Combine(root, sample, "template.ezpx");
        if (!File.Exists(path)) return;
        var template = await _templates.UploadAsync(new PrintTemplateUploadDto
        {
            Name = "Регрессия исходного формата", Kind = PrintTemplateKind.ProductLabel, BasePlatformId = 4,
            FileName = "read-only.ezpx", Content = await File.ReadAllBytesAsync(path),
        });
        var entry = _files.Files.ShouldHaveSingleItem();
        var before = entry.Value.ToArray();
        var editor = await _editor.OpenAsync(template.Id);
        var saved = await _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id, ExpectedFileHash = editor.FileHash,
        });
        (await _editor.OpenAsync(template.Id)).FileHash.ShouldBe(editor.FileHash);
        saved.FileHash.ShouldBe(editor.FileHash);
        _files.Files.Count.ShouldBe(1);
        _files.Files[entry.Key].ShouldBe(before);
    }

    [Fact]
    public async Task CommonPropertiesSurviveReopenAndLockedPositionCannotBeOverridden()
    {
        var template = await UploadEditableLabelAsync();
        var added = await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, Kind = "rect", XMm = 8, YMm = 12,
        });
        await _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id, ExpectedFileHash = added.FileHash,
            Changes = [new TemplateEditorShapeChangeDto { Index = 0, ItemLabel = "Рамка для проверки", X = 100.125f, Y = 40,
                Locked = true, IsPrint = false }],
        });
        var editor = await _editor.OpenAsync(template.Id);
        var shape = editor.Shapes.ShouldHaveSingleItem();
        shape.ItemLabel.ShouldBe("Рамка для проверки");
        shape.X.ShouldBe(100.125f);
        shape.Y.ShouldBe(40);
        shape.Locked.ShouldBeTrue();
        shape.IsPrint.ShouldBeFalse();
        editor.EzplText.ShouldNotContain("R100,40,");
        await Should.ThrowAsync<UserFriendlyException>(() => _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id, ExpectedFileHash = editor.FileHash,
            Changes = [new TemplateEditorShapeChangeDto { Index = 0, X = 110 }],
        }));
        (await _editor.OpenAsync(template.Id)).FileHash.ShouldBe(editor.FileHash);
    }

    [Fact]
    public async Task NewObjectsCanBeGroupedMovedReorderedAndReopened()
    {
        var template = await UploadEditableLabelAsync();
        var editor = await _editor.OpenAsync(template.Id);
        foreach (var kind in new[] { "triangle", "diamond", "table", "barcode" })
            editor = await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
            {
                TemplateId = template.Id, ExpectedFileHash = editor.FileHash, Kind = kind, XMm = 5, YMm = 5,
                BarcodeSymbology = kind == "barcode" ? "EAN13" : null,
            });
        editor.Shapes.Select(s => s.TypeName).ShouldBe(["BarCode", "TableForm", "VarShape", "VarShape"]);
        editor.Shapes[0].BarcodeSettings!.Symbology.ShouldBe("EAN13");
        editor.Shapes[0].RasterPngBase64.ShouldNotBeNullOrEmpty();
        editor.EzplOk.ShouldBeTrue(editor.EzplText);
        editor = await _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id, ExpectedFileHash = editor.FileHash, GroupSelection = [2, 3], ShapeOrder = [3, 0, 2, 1],
        });
        editor = await _editor.OpenAsync(template.Id);
        editor.Shapes.Select(s => s.RootGroupId).ShouldBe([1, 0, 1, 0]);
        editor.Shapes[0].KindCaption.ShouldBe("Треугольник вверх");
        editor.Shapes[2].KindCaption.ShouldBe("Ромб");
        editor = await _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id, ExpectedFileHash = editor.FileHash, GroupSelection = [0], Ungroup = true,
            Changes = [new() { Index = 0, X = 60 }, new() { Index = 2, X = 60 }],
        });
        editor = await _editor.OpenAsync(template.Id);
        editor.Shapes.Select(s => s.RootGroupId).ShouldBe([0, 0, 0, 0]);
        editor.Shapes[0].X.ShouldBe(60);
        editor.Shapes[2].X.ShouldBe(60);
        editor.EzplOk.ShouldBeTrue(editor.EzplText);
    }

    [Fact]
    public async Task BarcodeInsertionPreviewsWithoutSavingAndPersistsTheDraftOnce()
    {
        if (!OperatingSystem.IsWindows()) return;
        var template = await UploadEditableLabelAsync();
        var before = await _editor.OpenAsync(template.Id);
        var count = _files.Files.Count;
        var settings = new TemplateEditorBarcodeSettingsDto(90, "BottomAndJustify", true, 1,
            "Microsoft Sans Serif", 17, 0, "EAN13", CustomGuardBar: true, GuardHeight: 8);
        var input = new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, ExpectedFileHash = before.FileHash, Kind = "barcode", XMm = 40, YMm = 10,
            BarcodeDraft = new(settings, "123456789000", 72, 3, 5),
        };
        (await _editor.PreviewNewBarcodeAsync(input)).Png.ShouldNotBeNullOrEmpty();
        (await _editor.OpenAsync(template.Id)).FileHash.ShouldBe(before.FileHash);
        _files.Files.Count.ShouldBe(count);
        var saved = await _editor.AddShapeAsync(input);
        saved.FileHash.ShouldNotBe(before.FileHash);
        var code = (await _editor.OpenAsync(template.Id)).Shapes[0];
        code.Data.ShouldBe("123456789000");
        code.Height.ShouldBe(72);
        code.BarcodeNarrowDots.ShouldBe(3);
        code.BarcodeSettings!.Rotation.ShouldBe(90);
        code.BarcodeSettings!.GuardHeight.ShouldBe(8);
        code.RasterPngBase64.ShouldNotBeNullOrEmpty();
        await Should.ThrowAsync<UserFriendlyException>(() => _editor.AddShapeAsync(input));
    }

    [Fact]
    public async Task CaptionedBarcodeCanvasDtoIsSupersampledRasterInLogicalBounds()
    {
        if (!OperatingSystem.IsWindows()) return;
        var template = await UploadEditableLabelAsync();
        var before = await _editor.OpenAsync(template.Id);
        var settings = new TemplateEditorBarcodeSettingsDto(90, "BottomAndJustify", true, 1,
            "Microsoft Sans Serif", 17, 0, "EAN13", CustomGuardBar: true, GuardHeight: 8);
        var input = new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, ExpectedFileHash = before.FileHash, Kind = "barcode", XMm = 40, YMm = 10,
            BarcodeDraft = new(settings, "123456789000", 72, 3, 5),
        };
        var added = await _editor.AddShapeAsync(input);
        var code = added.Shapes[0];

        // С подписью — супермасштабированный PNG без векторной трассировки пикселей, но с логическими размерами/смещениями.
        code.VectorPath.ShouldBeNull();
        code.IsRaster.ShouldBeTrue();
        code.RasterPngBase64.ShouldNotBeNullOrEmpty();
        using var stream = new MemoryStream(Convert.FromBase64String(code.RasterPngBase64!));
        using var png = System.Drawing.Image.FromStream(stream);
        png.Width.ShouldBeGreaterThan(code.RasterWidthDots * 2);
        png.Height.ShouldBeGreaterThan(code.RasterHeightDots);
        code.RasterWidthDots.ShouldBeInRange(100, 600);
        code.RasterHeightDots.ShouldBeInRange(100, 600);
    }

    [Fact]
    public async Task ComposedBarcodeUsesTemplateSourcesAndSavesNativeParts()
    {
        if (!OperatingSystem.IsWindows()) return;
        var template = await UploadEditableLabelAsync();
        var source = await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
        {
            Kind = "text", TemplateId = template.Id, XMm = 1, YMm = 1,
        });
        var linked = source.Shapes[0].ItemLabel;
        var settings = new TemplateEditorBarcodeSettingsDto(0, "BottomAndLeft", false, 1, "Arial", 12, 0, "Code128Auto");
        var input = new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, ExpectedFileHash = source.FileHash, Kind = "barcode", XMm = 40, YMm = 10,
            BarcodeDraft = new(settings, "discarded", 80, 2, 6, ItemLabel: "Composed barcode",
                Parts: [new(1, "A"), new(4, "untrusted snapshot", linked), new(7, "^T%H")], TimeFormat: "h:m:s"),
        };
        int before = _files.Files.Count;
        (await _editor.PreviewNewBarcodeAsync(input)).Png.ShouldNotBeNullOrEmpty();
        _files.Files.Count.ShouldBe(before);
        var saved = await _editor.AddShapeAsync(input);
        saved.Shapes[0].HasLinkedData.ShouldBeTrue();
        saved.Shapes[0].Data.ShouldBe("AQLabel^T%H");
        _files.Files.Count.ShouldBe(before + 1);
        var parsed = _files.Files.Values.Select(bytes => System.Xml.Linq.XDocument.Load(new MemoryStream(bytes)))
            .SelectMany(d => d.Descendants("GraphicShape")).Single(e => (string?)e.Element("ItemLabel") == "Composed barcode");
        parsed.Element("LinkMode")!.Value.ShouldBe("DisplayData");
        parsed.Element("TimeFormat")!.Value.ShouldBe("h:m:s");
        parsed.Element("ItemInfoList")!.Elements("Item").Select(e => e.Element("ItemData")!.Value)
            .ShouldBe(new[] { "A", "QLabel", "^T%H" });
    }

    [Fact]
    public async Task BarcodeFieldsReadHubRowsWithoutStoringTheirValuesOrDatabaseCredentials()
    {
        if (!OperatingSystem.IsWindows()) return;
        var template = await UploadEditableLabelAsync();
        var before = await _editor.OpenAsync(template.Id);
        var slug = "test" + Guid.NewGuid().ToString("N")[..8];
        int clientId = 0;
        await WithUnitOfWorkAsync(async () =>
        {
            var (client, _) = await _clients.CreateAsync("Поля штрихкода", slug);
            clientId = client.Id;
            foreach (var value in new[] { "124567", "765432" })
                await _rows.InsertAsync(new LabelRow
                {
                    Slug = slug, ExternalId = value, Barcode = value, Article = "A" + value,
                    UpdatedAt = new DateTime(2026, 12, 24),
                }, autoSave: true);
        });
        var rows = (await _testPrint.GetSourcesAsync()).Single(c => c.ClientId == clientId).Rows;
        rows.Count.ShouldBe(2);
        var record = rows[0].PreviewRecord();
        record.Length.ShouldBe(TestPrintRowDto.Columns.Count);
        record[6].ShouldBe("124567");
        record[12].ShouldBe("2026/12/24");
        var draft = new TemplateEditorNewBarcodeDto(new(0, "BottomAndLeft", true, 1, "Arial", 12, 0, "Code128Auto"),
            "", 60, 2, 4, Parts: [new(1, "X"), new(5, "^F06"), new(5, "^F12")]);
        var input = new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, ExpectedFileHash = before.FileHash, Kind = "barcode", XMm = 1, YMm = 1,
            BarcodeDraft = draft, PreviewRecord = record,
        };
        var first = await _editor.PreviewNewBarcodeAsync(input);
        first.Png.ShouldNotBeNullOrEmpty();
        first.PartValues[1].ShouldBe("124567");
        first.PartValues[2].ShouldBe("2026/12/24");
        input.PreviewRecord = null;
        (await _editor.PreviewNewBarcodeAsync(input)).Png.ShouldBeNull();
        input.BarcodeDraft = draft with { Parts = [new(5, "^F13")] };
        await Should.ThrowAsync<UserFriendlyException>(() => _editor.PreviewNewBarcodeAsync(input));
        input.BarcodeDraft = draft;
        var saved = await _editor.AddShapeAsync(input);
        saved.Shapes[0].Data.ShouldBe("X^F06^F12");
        var xml = Encoding.UTF8.GetString((await _editor.DownloadAsync(template.Id)).Content);
        xml.ShouldNotContain("124567");
        xml.ShouldNotContain("2026/12/24");
        var target = new TemplateEditorBarcodeTargetDto(template.Id, 0, saved.FileHash);
        var opened = await _editor.OpenBarcodeAsync(target);
        var second = await _editor.PreviewBarcodeEditAsync(new(target, opened, rows[1].PreviewRecord()));
        second.PartValues[1].ShouldBe("765432");
        second.Png.ShouldNotBeNullOrEmpty();
        second.Png.ShouldNotBe(first.Png);
        (await _editor.UpdateBarcodeAsync(target, opened)).FileHash.ShouldBe(saved.FileHash);
        await Should.ThrowAsync<UserFriendlyException>(() => _testPrint.BuildAsync(new TestPrintInput { TemplateId = template.Id }));
        var job = await _testPrint.BuildAsync(new TestPrintInput
        {
            TemplateId = template.Id, ClientId = clientId, RowIds = rows.Select(r => r.Id).ToList(),
        });
        job.Ok.ShouldBeTrue(job.Error);
        job.UsesDatabase.ShouldBeTrue();
        job.Labels.ShouldBe(2);
        await _editor.UpdateBarcodeAsync(target, opened with { Parts = [new(1, "STATIC")] });
        (await _testPrint.BuildAsync(new TestPrintInput { TemplateId = template.Id })).UsesDatabase.ShouldBeFalse();
    }

    [Fact]
    public async Task ExistingBarcodeOpensAndEditsInPlaceWithoutWritingOnPreview()
    {
        if (!OperatingSystem.IsWindows()) return;
        var template = await UploadEditableLabelAsync();
        var source = await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
        {
            Kind = "text", TemplateId = template.Id, XMm = 1, YMm = 1,
        });
        var label = source.Shapes[0].ItemLabel;
        var initial = await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, ExpectedFileHash = source.FileHash, Kind = "barcode", XMm = 40, YMm = 10,
            BarcodeDraft = new(new(0, "BottomAndLeft", false, 1, "Arial", 12, 0, "Code128Auto"), "", 80, 2, 6,
                ItemLabel: "Edit me", Parts: [new(1, "A"), new(4, "", label), new(7, "^T%H")], TimeFormat: "h:m:s"),
        });
        initial = await _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id, ExpectedFileHash = initial.FileHash,
            ShapeOrder = [1, 0, .. Enumerable.Range(2, initial.Shapes.Count - 2)], GroupSelection = [0, 1],
        });
        var original = initial.Shapes[1];
        var target = new TemplateEditorBarcodeTargetDto(template.Id, 1, initial.FileHash);
        var draft = await _editor.OpenBarcodeAsync(target);
        draft.Settings.Symbology.ShouldBe("Code128Auto");
        draft.Parts!.Select(p => p.Kind).ShouldBe(new[] { 1, 4, 7 });
        draft.Parts[1].LinkItemLabel.ShouldBe(label);
        draft.TimeFormat.ShouldBe("h:m:s");
        int versions = _files.Files.Count;
        var settings = draft.Settings with { CenterOnPrint = true, Alignment = "None" };
        var changed = draft with { Settings = settings, Parts = [new(1, "REV-"), draft.Parts[1], draft.Parts[2]], TimeFormat = null };
        (await _editor.PreviewBarcodeEditAsync(new(target, changed))).Png.ShouldNotBeNullOrEmpty();
        (await _editor.OpenAsync(template.Id)).FileHash.ShouldBe(initial.FileHash);
        (await _editor.UpdateBarcodeAsync(target, draft)).FileHash.ShouldBe(initial.FileHash);
        _files.Files.Count.ShouldBe(versions);
        var saved = await _editor.UpdateBarcodeAsync(target, changed);
        _files.Files.Count.ShouldBe(versions + 1);
        saved.Shapes.Select(s => s.TypeName).ShouldBe(initial.Shapes.Select(s => s.TypeName));
        saved.Shapes[1].RootGroupId.ShouldBe(original.RootGroupId);
        saved.Shapes[1].X.ShouldBe(original.X);
        saved.Shapes[1].Y.ShouldBe(original.Y);
        saved.Shapes[1].Data.ShouldBe("REV-QLabel^T%H");
        var reopened = await _editor.OpenBarcodeAsync(target with { ExpectedFileHash = saved.FileHash });
        reopened.Settings.CenterOnPrint.ShouldBe(true);
        reopened.Settings.Alignment.ShouldBe("None");
        reopened.Parts!.ShouldBe(changed.Parts);
        reopened.TimeFormat.ShouldBeNull();
        await Should.ThrowAsync<UserFriendlyException>(() => _editor.UpdateBarcodeAsync(target, changed));
        await Should.ThrowAsync<UserFriendlyException>(() => _editor.OpenBarcodeAsync(target with { Index = 0, ExpectedFileHash = saved.FileHash }));
    }

    [Fact]
    public async Task TrialPrintSendsCroppedImageAndOmitsHiddenFrame()
    {
        var template = await UploadEditableLabelAsync();
        var frame = await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, Kind = "rect", XMm = 8, YMm = 12,
        });
        var image = await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, Kind = "image", XMm = 2, YMm = 3,
            FileContentBase64 = TinyPng(), FileName = "crop.png", ExpectedFileHash = frame.FileHash,
        });
        await _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id, ExpectedFileHash = image.FileHash,
            Changes =
            [
                new TemplateEditorShapeChangeDto { Index = 0, X = -3, Y = -1 },
                new TemplateEditorShapeChangeDto { Index = 1, IsPrint = false },
            ],
        });
        var reopened = await _editor.OpenAsync(template.Id);
        reopened.Shapes[0].X.ShouldBe(-3);
        reopened.Shapes[0].Y.ShouldBe(-1);
        reopened.Shapes[1].IsPrint.ShouldBeFalse();

        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        async Task<byte[]> ReceiveAsync()
        {
            using var client = await listener.AcceptTcpClientAsync(deadline.Token);
            using var buffer = new MemoryStream();
            await client.GetStream().CopyToAsync(buffer, deadline.Token);
            return buffer.ToArray();
        }
        var received = ReceiveAsync();
        var printed = await _testPrint.PrintAsync(new TestPrintInput
        {
            TemplateId = template.Id, PrinterHost = "127.0.0.1",
            PrinterPort = ((IPEndPoint)listener.LocalEndpoint).Port,
        });
        printed.Sent.ShouldBeTrue(printed.Error);
        var bytes = await received;
        TemplateTestPrintAppService.CountLabels(bytes).ShouldBe(1);
        string printable = Encoding.Latin1.GetString(bytes);
        printable.ShouldNotContain("\nR");
        const string header = "Q0,0,3,9\n";
        int offset = printable.IndexOf(header, StringComparison.Ordinal);
        offset.ShouldBeGreaterThanOrEqualTo(0);
        var raster = bytes.Skip(offset + header.Length).Take(27).ToArray();
        raster.ShouldBe(new byte[]
        {
            0xff, 0xff, 0x80, 0xff, 0xff, 0x80, 0xff, 0xff, 0x80,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        });
    }

    private Task<PrintTemplateDto> UploadEditableLabelAsync() => _templates.UploadAsync(new PrintTemplateUploadDto
    {
        Name = "Проверка редактора", Kind = PrintTemplateKind.ProductLabel, BasePlatformId = 4,
        FileName = "test.ezpx",
        Content = Encoding.UTF8.GetBytes("""
            <PrintJob><FormatVersion>1</FormatVersion><GraphicMode>true</GraphicMode><PrinterLanguage>EZPL</PrinterLanguage>
            <Label><qlabel /><EncryptPwd>true</EncryptPwd></Label>
            <Setup LabelWidth="104" LabelLength="30"><UnitType>Mm</UnitType><Dpi>203</Dpi></Setup></PrintJob>
            """),
    });

    // ── П17.4: новый шаблон с нуля и кнопки добавления объектов ───────────────

    [Fact]
    public async Task CreateLabel_Starts_Empty_And_Opens_In_Editor()
    {
        var created = await _templates.CreateLabelAsync(new PrintTemplateCreateDto
        {
            Name = "Новая с нуля", Kind = PrintTemplateKind.ProductLabel, BasePlatformId = 4,
            WidthMm = 60f, HeightMm = 40f,
        });

        created.FileName.ShouldBe("Новая с нуля.ezpx");
        _files.Files.Count.ShouldBe(1);
        var opened = await _editor.OpenAsync(created.Id);
        opened.WidthMm.ShouldBe(60f);
        opened.HeightMm.ShouldBe(40f);
        opened.Shapes.ShouldBeEmpty();
        // Пустой шаблон собирает задание (шапка EZPL без объектов) — панель отладки не врёт.
        opened.EzplOk.ShouldBeTrue(opened.EzplText);

        await Should.ThrowAsync<UserFriendlyException>(() => _templates.CreateLabelAsync(
            new PrintTemplateCreateDto { Name = "PDF", Kind = PrintTemplateKind.Pdf, BasePlatformId = 4 }));
    }

    [Theory]
    [InlineData(false, 48f, 48f)]
    [InlineData(true, 13f, 8f)]
    public async Task RectangleSizeAndStrokeRoundTripThroughEditorService(bool drawn, float width, float height)
    {
        var template = await UploadEditableLabelAsync();
        var opened = await _editor.OpenAsync(template.Id);
        var dpm = opened.DotsPerMm;
        await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, Kind = "rect", ExpectedFileHash = opened.FileHash,
            XMm = 8f, YMm = 6f, WidthMm = drawn ? width : null, HeightMm = drawn ? height : null,
        });

        var shape = (await _editor.OpenAsync(template.Id)).Shapes.ShouldHaveSingleItem();
        shape.TypeName.ShouldBe("QRectangle");
        shape.Width!.Value.ShouldBe(drawn ? width * dpm : width, 0.0001f);
        shape.Height!.Value.ShouldBe(drawn ? height * dpm : height, 0.0001f);
        (shape.RectangleHStrokeDots / dpm).ShouldBe(0.333f, 0.00001f);
        (shape.RectangleVStrokeDots / dpm).ShouldBe(0.333f, 0.00001f);
    }

    [Fact]
    public async Task DrawnEllipseRoundTripsThroughEditorService()
    {
        var template = await _templates.CreateLabelAsync(new PrintTemplateCreateDto
        {
            Name = "Drawn ellipse", Kind = PrintTemplateKind.ProductLabel, BasePlatformId = 4,
            WidthMm = 60f, HeightMm = 40f,
        });
        var original = await _editor.OpenAsync(template.Id);
        var dpm = original.DotsPerMm;
        var added = await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, Kind = "ellipse", ExpectedFileHash = original.FileHash,
            XMm = 63.5f, YMm = 8.25f, WidthMm = 15.25f, HeightMm = 7.5f,
        });
        var ellipse = added.Shapes.ShouldHaveSingleItem();
        ellipse.ResizeMode.ShouldBe("free");
        ellipse.IsRaster.ShouldBeTrue();
        (ellipse.EllipsePaint!.StrokeDots / dpm).ShouldBe(0.333f, 0.00001f);
        ellipse.X.ShouldBe(63.5f * dpm, 0.001f);
        ellipse.Width!.Value.ShouldBe(15.25f * dpm, 0.001f);
        ellipse.Height!.Value.ShouldBe(7.5f * dpm, 0.001f);

        await _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id, ExpectedFileHash = added.FileHash,
            Changes = [new TemplateEditorShapeChangeDto
            {
                Index = ellipse.Index, X = ellipse.X - 12.5f,
                Y = ellipse.Y, Width = ellipse.Width + 12.5f, Height = ellipse.Height,
            }],
        });
        var reopened = (await _editor.OpenAsync(template.Id)).Shapes.ShouldHaveSingleItem();
        (reopened.X + reopened.Width!.Value).ShouldBe(ellipse.X + ellipse.Width.Value, 0.001f);
        reopened.Width.Value.ShouldBe(ellipse.Width.Value + 12.5f, 0.001f);
        reopened.Height!.Value.ShouldBe(ellipse.Height.Value, 0.001f);
        reopened.EllipsePaint!.StrokeDots.ShouldBe(ellipse.EllipsePaint!.StrokeDots);
    }

    [Fact]
    public async Task AddShape_Places_At_Click_And_Saves_New_Version()
    {
        var template = await UploadEditableLabelAsync();
        var opened = await _editor.OpenAsync(template.Id);
        var dpm = opened.DotsPerMm;

        var added = await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, Kind = "text", XMm = 8f, YMm = 6f,
            ExpectedFileHash = opened.FileHash,
        });

        var shape = added.Shapes.ShouldHaveSingleItem();
        shape.Index.ShouldBe(0, "новый объект — верхний слой, в начале списка (как QLabel.Add)");
        shape.TypeName.ShouldBe("Text");
        shape.Data.ShouldBe("QLabel");
        shape.X.ShouldBe(8f * dpm, 0.5f);
        shape.Y.ShouldBe(6f * dpm, 0.5f);
        // П17.6: межстрочный шаг блока на единицу кегля — замер печати, для нового текста есть.
        shape.LineAdvancePerFontUnitDots.ShouldNotBeNull();
        shape.LineAdvancePerFontUnitDots.Value.ShouldBeGreaterThan(0f);
        added.FileHash.ShouldNotBe(opened.FileHash, "сохранена новая версия файла");
        _files.Files.Count.ShouldBe(2);

        // Чужая версия файла — отказ, как у правок.
        await Should.ThrowAsync<UserFriendlyException>(() => _editor.AddShapeAsync(
            new TemplateEditorAddShapeDto { TemplateId = template.Id, Kind = "text", ExpectedFileHash = opened.FileHash }));

        // Картинка: файл уходит в BitmapCmd, рамка — натуральный размер, растр собирается.
        var png = TinyPng();
        var withImage = await _editor.AddShapeAsync(new TemplateEditorAddShapeDto
        {
            TemplateId = template.Id, Kind = "image", XMm = 3f, YMm = 3f,
            FileContentBase64 = png, ExpectedFileHash = added.FileHash,
        });
        var image = withImage.Shapes.First(s => s.TypeName == "Image");
        image.IsRaster.ShouldBeTrue();
        image.RasterWidthDots.ShouldBe(20);
        image.RasterHeightDots.ShouldBe(10);

        await Should.ThrowAsync<UserFriendlyException>(() => _editor.AddShapeAsync(
            new TemplateEditorAddShapeDto { TemplateId = template.Id, Kind = "nonsense", ExpectedFileHash = withImage.FileHash }));

        // Свойства текста из верхней панели (П17.4): выравнивание и стиль доступны и для
        // встроенного шрифта (шрифт/кегль — только у текстов Windows, серые здесь).
        // Вставки шли в начало: image — №0, text — №1.
        await _editor.SaveAsync(new TemplateEditorChangesDto
        {
            TemplateId = template.Id,
            ExpectedFileHash = withImage.FileHash,
            Changes =
            [
                new TemplateEditorShapeChangeDto { Index = 1, TextAlign = "Center", Bold = true },
            ],
        });
        var reopened = await _editor.OpenAsync(template.Id);
        var styled = reopened.Shapes.Single(s => s.TypeName == "Text");
        styled.TextAlign.ShouldBe("Center");
        styled.Bold.ShouldBeTrue();
    }

    private static string TinyPng()
    {
        using var bitmap = new System.Drawing.Bitmap(20, 10, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
        using var g = System.Drawing.Graphics.FromImage(bitmap);
        g.Clear(System.Drawing.Color.White);
        g.FillRectangle(System.Drawing.Brushes.Black, 0, 0, 20, 4);
        using var stream = new MemoryStream();
        bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
        return Convert.ToBase64String(stream.ToArray());
    }

    [Fact]
    public void Admin_Only()
    {
        typeof(PrintTemplatesAppService).GetCustomAttributes<AuthorizeAttribute>().Select(a => a.Policy).ShouldContain(SyncPermissions.Admin);
        typeof(TemplateTestPrintAppService).GetCustomAttributes<AuthorizeAttribute>().Select(a => a.Policy).ShouldContain(SyncPermissions.Admin);
    }

    [Fact]
    public void Labels_Are_Counted_By_Print_Command_Skipping_Rasters()
    {
        // Растр, внутри которого байты «\nE\r\n», — не наклейка.
        byte[] job = [.. Encoding.ASCII.GetBytes("^L\r\nQ0,0,1,4\n"), 10, (byte)'E', 13, 10, .. Encoding.ASCII.GetBytes("\r\nE\r\n^L\r\nE\r\n")];
        TemplateTestPrintAppService.CountLabels(job).ShouldBe(2);
    }

    /// <summary>
    /// Отладочная печать «тестовой печати» по 4 строкам буфера a.morozov (data.csv эталона) даёт
    /// ровно байты GoLabel (golabel.bin): строки буфера → поля ^F00, ^F01 в порядке my_labels.
    /// </summary>
    [Fact]
    public async Task Test_Print_Matches_GoLabel_Golden()
    {
        var dir = GoldenDir("test-print-2");
        if (dir == null)
        {
            return;
        }
        var (template, clientId, rowIds) = await SeedGoldenAsync(dir);

        // Байт в байт с GoLabel — в режиме «принтер понимает P2/P3».
        var built = await _testPrint.BuildAsync(new TestPrintInput { TemplateId = template.Id, ClientId = clientId, RowIds = rowIds, PrinterAlignsText = true });
        built.Ok.ShouldBeTrue(built.Error);
        built.UsesDatabase.ShouldBeTrue();
        built.Labels.ShouldBe(4);
        var golden = File.ReadAllBytes(Path.Combine(dir, "golabel.bin"));
        built.Bytes.ShouldBe(golden.Length);

        // Печать — на свой слушатель TCP вместо принтера.
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var received = Task.Run(async () =>
        {
            using var client = await listener.AcceptTcpClientAsync();
            using var memory = new MemoryStream();
            await client.GetStream().CopyToAsync(memory);
            return memory.ToArray();
        });
        var printed = await _testPrint.PrintAsync(new TestPrintInput
        {
            TemplateId = template.Id, ClientId = clientId, RowIds = rowIds, PrinterHost = "127.0.0.1", PrinterPort = port,
            PrinterAlignsText = true,
        });
        printed.Sent.ShouldBeTrue(printed.Error);
        var bytes = await received.WaitAsync(TimeSpan.FromSeconds(30));
        bytes.SequenceEqual(golden).ShouldBeTrue("отправленные байты не равны эталону GoLabel");
    }

    [Fact]
    public async Task Database_Template_Needs_Rows_And_Unreachable_Printer_Is_Reported()
    {
        var dir = GoldenDir("test-print-2");
        if (dir == null)
        {
            return;
        }
        var (template, clientId, rowIds) = await SeedGoldenAsync(dir);

        await Should.ThrowAsync<UserFriendlyException>(() => _testPrint.BuildAsync(new TestPrintInput { TemplateId = template.Id }));

        // Порт, на котором никто не слушает.
        using var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        int deadPort = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        var result = await _testPrint.PrintAsync(new TestPrintInput
        {
            TemplateId = template.Id, ClientId = clientId, RowIds = rowIds, PrinterHost = "127.0.0.1", PrinterPort = deadPort,
        });
        result.Sent.ShouldBeFalse();
        result.Ok.ShouldBeFalse();
        result.Error.ShouldNotBeNullOrEmpty();
    }

    private async Task<(PrintTemplateDto Template, int ClientId, List<long> RowIds)> SeedGoldenAsync(string dir)
    {
        var template = await _templates.UploadAsync(new PrintTemplateUploadDto
        {
            Name = "Тестовая печать", Kind = PrintTemplateKind.BoxLabel, BasePlatformId = 4,
            FileName = "тестовая печать.ezpx", Content = File.ReadAllBytes(Path.Combine(dir, "template.ezpx")),
        });

        int clientId = 0;
        var rowIds = new List<long>();
        await WithUnitOfWorkAsync(async () =>
        {
            var slug = "golden" + Guid.NewGuid().ToString("N")[..6];
            var (client, _) = await _clients.CreateAsync("Эталон", slug);
            clientId = client.Id;
            foreach (var line in File.ReadLines(Path.Combine(dir, "data.csv"), Encoding.UTF8).Skip(1).Where(l => l.Length > 0))
            {
                var v = line.Split(',');
                var row = await _rows.InsertAsync(new LabelRow
                {
                    Slug = slug, Date = v[0], ProductCode = v[1], ModeCode = v[2], Article = v[3], Name = v[4],
                    Manufacturer = v[5], Barcode = v[6], Qty = v[7], Extra1 = v[8], Extra2 = v[9], Extra3 = v[10],
                    ExternalId = v[11], UpdatedAt = DateTime.Parse(v[12], System.Globalization.CultureInfo.InvariantCulture),
                }, autoSave: true);
                rowIds.Add(row.Id);
            }
        });
        return (template, clientId, rowIds);
    }

    private sealed class MemoryFileStore : ITemplateFileStore
    {
        public ConcurrentDictionary<string, byte[]> Files { get; } = new();

        public async Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
        {
            using var memory = new MemoryStream();
            await content.CopyToAsync(memory, cancellationToken);
            var key = Guid.NewGuid().ToString("N") + Path.GetExtension(fileName);
            Files[key] = memory.ToArray();
            return key;
        }

        public Task<Stream> OpenAsync(string fileRef, CancellationToken cancellationToken = default) =>
            Files.TryGetValue(fileRef, out var bytes)
                ? Task.FromResult<Stream>(new MemoryStream(bytes, writable: false))
                : throw new FileNotFoundException(fileRef);

        public Task DeleteAsync(string fileRef, CancellationToken cancellationToken = default)
        {
            Files.TryRemove(fileRef, out _);
            return Task.CompletedTask;
        }
    }
}
