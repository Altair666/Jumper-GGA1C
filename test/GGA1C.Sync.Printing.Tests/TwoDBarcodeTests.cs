// 2D-штрихкоды (вариант 1, 28.12.2026): фабрика, превью на канве и печать (нативные команды EZPL
// либо растр Q). Эталоны строк EZPL сняты с оригинальной x86 QLabelSDK.dll (qlabel-probe) —
// сверяются полностью с байтами задания EzplJob.
using System.Drawing;
using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public class TwoDBarcodeTests
{
    private static EzpxEditor OpenWithKind(EzpxShapeKind kind, float x = 4, float y = 4)
    {
        var el = EzpxShapeFactory.Create(kind, x, y, 7, 8f);
        var doc = new XDocument(new XElement("PrintJob",
            new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi.NamespaceName!),
            new XElement("FormatVersion", 1),
            new XElement("Label", new XElement("qlabel", el)),
            new XElement("Setup", new XAttribute("LabelWidth", 80), new XAttribute("LabelLength", 60),
                new XElement("Dpi", 203))));
        using var ms = new MemoryStream();
        doc.Save(ms);
        ms.Position = 0;
        return EzpxEditor.Load(ms);
    }

    private static string BuildEzpl(EzpxEditor editor)
    {
        var bytes = new EzplJob(editor.Template, new PrintValues(), new GdiRasterRenderer()).Build();
        return Encoding.UTF8.GetString(bytes);
    }

    [Theory]
    [InlineData("qrcode", EzpxShapeKind.QrCode)]
    [InlineData("datamatrix", EzpxShapeKind.DataMatrix)]
    [InlineData("aztec", EzpxShapeKind.Aztec)]
    [InlineData("pdf417", EzpxShapeKind.Pdf417)]
    [InlineData("micropdf417", EzpxShapeKind.MicroPdf417)]
    [InlineData("codablockf", EzpxShapeKind.CodaBlockF)]
    [InlineData("dotcode", EzpxShapeKind.DotCode)]
    [InlineData("hanxin", EzpxShapeKind.HanXin)]
    [InlineData("maxicode", EzpxShapeKind.MaxiCode)]
    [InlineData("gs1databar", EzpxShapeKind.Gs1DataBar)]
    [InlineData("gs1composite", EzpxShapeKind.Gs1Composite)]
    public void KindKeysParseAndFactoryProducesReadableGraphicShape(string key, EzpxShapeKind expectedKind)
    {
        EzpxShapeKinds.TryParse(key, out var parsed).ShouldBeTrue();
        parsed.ShouldBe(expectedKind);
        EzpxShapeKinds.IsTwoDKind(parsed).ShouldBeTrue();

        var editor = OpenWithKind(parsed, 40f, 60f);
        var shape = editor.Template.Label.Shapes.ShouldHaveSingleItem();
        var r = shape.ShouldBeOfType<EzpxRasterShape>();
        r.IsGraphic.ShouldBeTrue();
        r.TypeName.ShouldBe(EzpxShapeFactory.Create(parsed, 0, 0, 1, 8f).Attribute(XName.Get("type", "http://www.w3.org/2001/XMLSchema-instance"))!.Value);
        shape.X.ShouldBe(40f, 0.001f);
        shape.Y.ShouldBe(60f, 0.001f);
        r.BoundRect.Width.ShouldBeGreaterThan(0f);
        r.BoundRect.Height.ShouldBeGreaterThan(0f);
        shape.ItemLabel.ShouldNotBeNullOrEmpty();

        using var saved = new MemoryStream();
        editor.Save(saved);
        saved.Position = 0;
        var reloaded = EzpxReader.Load(saved);
        reloaded.Label.Shapes.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData("QRCode", "W4,4,5,1,M0,8,5,4,0\r\n1234\r\n")]
    [InlineData("DataMatrix", "XRB4,4,4,0,4\r\n1234\r\n")]
    [InlineData("Aztec", "Z4,4,0,4,N,0,N,4\r\n1234\r\n")]
    [InlineData("Pdf417", "P4,4,2,4,3,3,1,4,0\r\n1234\r\n")]
    [InlineData("MicroPdf417", "PM4,4,2,4,3,4,0\r\n1234\r\n")]
    [InlineData("MaxiCode", "M4,4,1,1,4,840,068107317,666,0,1234\r\n")]
    [InlineData("GS1DataBar", "B50,4,4,2,4,24,0,1,0061414199999\r\n")]
    [InlineData("GS1Composite", "B60,4,4,2,4,0,0,1,0061414199999|12\r\n")]
    [InlineData("DotCode", "B053,4,4,4,4,0\r\n1234\r\n")]
    [InlineData("CodaBlockF", "B052,4,4,2,2,24,0,0,4,2,F,0061414199999\r\n")]
    public void DefaultNativeEzplMatchesGoLabelReference(string xmlType, string expected)
    {
        var kind = AllKindByXml(xmlType);
        var editor = OpenWithKind(kind, 4f, 4f);
        if (xmlType == "DotCode")
        {
            // Новый DotCode по умолчанию идёт с bBuiltinFont=false (иначе GoLabel2 рисует на экране ❌);
            // нативная команда B053 включается при bBuiltinFont=true — её здесь и проверяем.
            editor.Template.Label.Shapes[0].Element!.SetAttributeValue("bBuiltinFont", "true");
        }
        var text = BuildEzpl(editor);
        text.ShouldContain(expected);
    }

    [Fact]
    public void NewDotCodeDefaultsToRasterSoGoLabelCanvasDoesNotDrawErrorCross()
    {
        var el = EzpxShapeFactory.Create(EzpxShapeKind.DotCode, 4f, 4f, 1, 12f);
        el.Attribute("bBuiltinFont")!.Value.ShouldBe("false");
        el.Attribute("AlignPointX")!.Value.ShouldBe("4");
    }

    private static EzpxShapeKind AllKindByXml(string xmlType) => xmlType switch
    {
        "QRCode" => EzpxShapeKind.QrCode,
        "DataMatrix" => EzpxShapeKind.DataMatrix,
        "Aztec" => EzpxShapeKind.Aztec,
        "Pdf417" => EzpxShapeKind.Pdf417,
        "MicroPdf417" => EzpxShapeKind.MicroPdf417,
        "MaxiCode" => EzpxShapeKind.MaxiCode,
        "GS1DataBar" => EzpxShapeKind.Gs1DataBar,
        "GS1Composite" => EzpxShapeKind.Gs1Composite,
        "DotCode" => EzpxShapeKind.DotCode,
        "CodaBlockF" => EzpxShapeKind.CodaBlockF,
        _ => throw new ArgumentOutOfRangeException(nameof(xmlType)),
    };

    [Fact]
    public void CompositeDefaultWithoutPipeAlsoMatchesGoLabelExactString()
    {
        var editor = OpenWithKind(EzpxShapeKind.Gs1Composite);
        editor.Apply([new EzpxShapeEdit(0, Data: "0061414199999")]);
        BuildEzpl(editor).ShouldContain("B60,4,4,2,4,0,0,1,0061414199999\r\n");
    }

    [Fact]
    public void HanXinPrintsRasterQNotNativeCommand()
    {
        var editor = OpenWithKind(EzpxShapeKind.HanXin);
        var bytes = new EzplJob(editor.Template, new PrintValues(), new GdiRasterRenderer()).Build();
        var head = Encoding.ASCII.GetString(bytes);
        head.ShouldContain("Q4,4,");
        var shape = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        var png = LabelPreview.RenderShapePng(shape, 203)!.Value;
        // Нативного «HanXin...» в потоке быть не должно (Q-байты двоичные, ищем заголовок команды строкой).
        head.ShouldNotContain("\nHanXin");
        head.ShouldContain($"Q4,4,{(png.WidthDots + 7) / 8},{png.HeightDots}\n");
    }

    [Theory]
    [InlineData("QRCode", "CaptionAlignment", "BottomAndLeft", null, null)]
    [InlineData("DataMatrix", "CaptionAlignment", "BottomAndLeft", null, null)]
    [InlineData("GS1Composite", "bBuiltinFont", "false", null, null)]
    [InlineData("DotCode", "bBuiltinFont", "false", null, null)]
    [InlineData("GS1DataBar", "bBuiltinFont", "false", null, null)]
    public void FallbackCasesPrintRasterQ(string xmlType, string attr, string? attrValue, string? childName, string? childValue)
    {
        var editor = OpenWithKind(AllKindByXml(xmlType));
        var el = editor.Template.Label.Shapes[0].Element!;
        if (attrValue != null) el.SetAttributeValue(attr, attrValue);
        if (childName != null) el.SetElementValue(childName, childValue);
        // Перечитываем документ через сохранение, чтобы модель EzpxGraphic.GraphicMode и атрибуты совпадали.
        using var ms = new MemoryStream();
        editor.Save(ms);
        ms.Position = 0;
        var reloaded = EzpxEditor.Load(ms);
        var text = Encoding.ASCII.GetString(new EzplJob(reloaded.Template, new PrintValues(), new GdiRasterRenderer()).Build());
        text.ShouldContain("Q4,4,");
        if (xmlType == "QRCode") text.ShouldNotContain("W4,4,");
        if (xmlType == "DataMatrix") text.ShouldNotContain("XRB4,4,");
        if (xmlType == "DotCode") text.ShouldNotContain("B053,4,4,");
        if (xmlType == "GS1DataBar") text.ShouldNotContain("B50,4,4,");
        if (xmlType == "GS1Composite") text.ShouldNotContain("B60,4,4,");
    }

    [Theory]
    [InlineData(EzpxShapeKind.QrCode)]
    [InlineData(EzpxShapeKind.DataMatrix)]
    [InlineData(EzpxShapeKind.Aztec)]
    [InlineData(EzpxShapeKind.Pdf417)]
    [InlineData(EzpxShapeKind.MicroPdf417)]
    [InlineData(EzpxShapeKind.DotCode)]
    [InlineData(EzpxShapeKind.HanXin)]
    [InlineData(EzpxShapeKind.MaxiCode)]
    [InlineData(EzpxShapeKind.Gs1DataBar)]
    [InlineData(EzpxShapeKind.Gs1Composite)]
    public void PreviewRendersNonEmptyMatrixAtAllRotations(EzpxShapeKind kind)
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = OpenWithKind(kind, 20f, 30f);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];

        var png0 = LabelPreview.RenderShapePng(r, 203)!;
        png0.ShouldNotBeNull();
        AssertHasBlackPixels(png0.Value.Png);

        foreach (var (direction, attr) in new[] { ("Angle90", 1), ("Angle180", 2), ("Angle270", 3) })
        {
            r.Element!.SetAttributeValue("Direction", direction);
            r.Direction = (Orientation)(attr);
            var png = LabelPreview.RenderShapePng(r, 203)!;
            png.ShouldNotBeNull();
            if (attr % 2 == 1)
            {
                png.Value.WidthDots.ShouldBe(png0.Value.HeightDots);
                png.Value.HeightDots.ShouldBe(png0.Value.WidthDots);
            }
            else
            {
                png.Value.WidthDots.ShouldBe(png0.Value.WidthDots);
                png.Value.HeightDots.ShouldBe(png0.Value.HeightDots);
            }
            using var bmp = new Bitmap(new MemoryStream(png.Value.Png));
            var (dx, dy) = BarcodeRaster.RasterOffset(r.Direction, bmp);
            png.Value.OffsetXDots.ShouldBe((double)dx);
            png.Value.OffsetYDots.ShouldBe((double)dy);
        }
    }

    private static void AssertHasBlackPixels(byte[] png)
    {
        using var bmp = new Bitmap(new MemoryStream(png));
        var dark = 0;
        for (int y = 0; y < bmp.Height; y += Math.Max(1, bmp.Height / 40))
            for (int x = 0; x < bmp.Width; x += Math.Max(1, bmp.Width / 40))
            {
                var c = bmp.GetPixel(x, y);
                if (c.R < 100 && c.A > 100) dark++;
            }
        dark.ShouldBeGreaterThan(0);
    }

    [Fact]
    public void CodaBlockFHasPreviewAndPrintsB052()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = OpenWithKind(EzpxShapeKind.CodaBlockF, 12f, 34f);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        var png = LabelPreview.RenderShapePng(r, 300, editor.Template);
        png.ShouldNotBeNull();
        AssertHasBlackPixels(png.Value.Png);
        png.Value.WidthDots.ShouldBe(TwoDBarcode.NaturalDotSize("CodaBlockF", r.Data, r.Element, 300)!.Value.Width);
        TwoDBarcode.HasPreview("CodaBlockF").ShouldBeTrue();
        TwoDBarcode.PrintsNative(r).ShouldBeTrue();
        BuildEzpl(editor).ShouldContain("B052,12,34,2,2,24,0,0,4,2,F,0061414199999\r\n");
    }

    [Fact]
    public void RotationThroughEditorPropertiesChangesPreviewAndNativeDirection()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = OpenWithKind(EzpxShapeKind.QrCode, 40f, 50f);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        var before = LabelPreview.RenderShapePng(r, 203)!.Value;

        EzpxTextProperties.SupportsRotation(r).ShouldBeTrue();
        editor.Apply([new EzpxShapeEdit(0, TextProperties: new Dictionary<string, string> { ["Direction"] = "90" })]);
        r.Direction.ShouldBe(Orientation.Angle90);
        r.Element!.Attribute("Direction")!.Value.ShouldBe("Angle90");

        var after = LabelPreview.RenderShapePng(r, 203)!.Value;
        after.WidthDots.ShouldBe(before.HeightDots);
        after.HeightDots.ShouldBe(before.WidthDots);
        after.OffsetXDots.ShouldBe(-after.WidthDots);

        var text = BuildEzpl(editor);
        text.ShouldContain("W40,50,5,1,M0,8,5,4,1\r\n");
    }

    [Fact]
    public void SizeEditScalesModuleAttributeAndKeepsBoundsInSyncWithPreview()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = OpenWithKind(EzpxShapeKind.QrCode, 10f, 10f);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        var before = LabelPreview.RenderShapePng(r, 203)!.Value;
        var beforeModule = TwoDBarcode.IntVal(r.Element, "Multiple", 4);

        editor.Apply([new EzpxShapeEdit(0, Width: before.WidthDots * 2f, Height: before.HeightDots * 2f)]);
        var after = LabelPreview.RenderShapePng(r, 203)!.Value;
        Assert.True(after.WidthDots > before.WidthDots * 1.5f);
        var afterModule = TwoDBarcode.IntVal(r.Element, "Multiple", 4);
        Assert.True(afterModule > beforeModule, $"module {afterModule} vs {beforeModule}");
        r.BoundRect.Width.ShouldBe(after.WidthDots, 1.5f);
        r.Element.Attribute("Multiple")!.ShouldNotBeNull();
        r.Element.Element("Multiple").ShouldBeNull(); // модуль — атрибут, не дочерний элемент
    }

    [Fact]
    public void InvalidDataAndPrinterVariablesReturnNullPreviewWithoutThrowing()
    {
        if (!OperatingSystem.IsWindows()) return;
        var bar = OpenWithKind(EzpxShapeKind.Gs1DataBar);
        var r = (EzpxRasterShape)bar.Template.Label.Shapes[0];
        r.Data = "abcdef";
        LabelPreview.RenderShapePng(r, 203).ShouldBeNull();

        var qr = OpenWithKind(EzpxShapeKind.QrCode);
        var q = (EzpxRasterShape)qr.Template.Label.Shapes[0];
        q.Data = "^F01";
        LabelPreview.RenderShapePng(q, 203).ShouldBeNull();
    }

    [Theory]
    [InlineData(EzpxShapeKind.Gs1DataBar, "GS1Expanded", "(01)00640000692891(10)ABC123")]
    [InlineData(EzpxShapeKind.Gs1DataBar, "GS1ExpandedStacked", "(01)00640000692891(10)ABC123")]
    [InlineData(EzpxShapeKind.Gs1DataBar, "GS1Limited", "1064000069289")]
    [InlineData(EzpxShapeKind.Gs1Composite, "GS1Expanded", "(01)00640000692891|12")]
    [InlineData(EzpxShapeKind.Gs1Composite, "GS1Ean13", "4006381333931|12")]
    [InlineData(EzpxShapeKind.QrCode, null, "Привет мир")]
    [InlineData(EzpxShapeKind.DataMatrix, null, "Привет мир")]
    [InlineData(EzpxShapeKind.Aztec, null, "Привет мир")]
    [InlineData(EzpxShapeKind.HanXin, null, "Привет мир")]
    public void AlternateSymbologiesAndCyrillicEncodeToPreview(EzpxShapeKind kind, string? subSym, string data)
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = OpenWithKind(kind);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        r.Data = data;
        if (subSym != null) r.Element!.SetAttributeValue("Symbology", subSym);
        var png = LabelPreview.RenderShapePng(r, 203)!;
        png.ShouldNotBeNull();
        AssertHasBlackPixels(png.Value.Png);
    }

    [Fact]
    public void MixedTemplateWithAllElevenTypesRendersWholeLabelAndFullEzplJob()
    {
        if (!OperatingSystem.IsWindows()) return;
        var kinds = new[]
        {
            EzpxShapeKind.QrCode, EzpxShapeKind.DataMatrix, EzpxShapeKind.Aztec,
            EzpxShapeKind.Pdf417, EzpxShapeKind.MicroPdf417, EzpxShapeKind.CodaBlockF,
            EzpxShapeKind.DotCode, EzpxShapeKind.HanXin, EzpxShapeKind.MaxiCode,
            EzpxShapeKind.Gs1DataBar, EzpxShapeKind.Gs1Composite,
        };
        var shapes = kinds.Select((k, i) =>
        {
            var el = EzpxShapeFactory.Create(k, 10 + (i % 4) * 170, 10 + (i / 4) * 180, i + 1, 8f);
            if (k == EzpxShapeKind.DotCode) el.SetAttributeValue("bBuiltinFont", "true"); // B053 в этом тесте нативной сборки
            return el;
        });
        var root = new XElement("qlabel", shapes.Cast<XElement>().Select(e => new XElement(e)));
        var doc = new XDocument(new XElement("PrintJob",
            new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi.NamespaceName!),
            new XElement("FormatVersion", 1),
            new XElement("Label", root),
            new XElement("Setup", new XAttribute("LabelWidth", 100), new XAttribute("LabelLength", 80),
                new XElement("Dpi", 203))));
        using var ms = new MemoryStream();
        doc.Save(ms);
        ms.Position = 0;
        var editor = EzpxEditor.Load(ms);
        editor.Template.Label.Shapes.Count.ShouldBe(11);

        using var preview = LabelPreview.Render(editor.Template);
        AssertHasBlackPixels(ImageToPng(preview));

        var bytes = new EzplJob(editor.Template, new PrintValues(), new GdiRasterRenderer()).Build();
        var ascii = Encoding.ASCII.GetString(bytes);
        foreach (var nativeHead in new[] { "W", "XRB", "Z", "P", "PM", "B052", "B053", "M", "B50", "B60" })
            ascii.ShouldContain(nativeHead);
        ascii.ShouldContain("Q"); // Han Xin — всегда растровый блок Q
    }

    private static byte[] ImageToPng(Bitmap bmp)
    {
        using var ms = new MemoryStream();
        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
        return ms.ToArray();
    }
}
