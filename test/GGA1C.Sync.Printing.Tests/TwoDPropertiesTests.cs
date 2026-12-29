// Настройки 2D (диалог по двойному клику и боковая панель): чтение дефолтов, запись в нужные узлы
// XML (атрибут или дочерний элемент — как у XmlSerializer GoLabel), связи между полями,
// обновление BoundRect и влияние на нативный EZPL / растр Q. Всё в памяти, без хранилища.
using System.Drawing;
using System.Drawing.Imaging;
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

public class TwoDPropertiesTests
{
    private static readonly (EzpxShapeKind Kind, string XmlType)[] All =
    [
        (EzpxShapeKind.QrCode, "QRCode"),
        (EzpxShapeKind.DataMatrix, "DataMatrix"),
        (EzpxShapeKind.Aztec, "Aztec"),
        (EzpxShapeKind.Pdf417, "Pdf417"),
        (EzpxShapeKind.MicroPdf417, "MicroPdf417"),
        (EzpxShapeKind.CodaBlockF, "CodaBlockF"),
        (EzpxShapeKind.DotCode, "DotCode"),
        (EzpxShapeKind.HanXin, "HanXin"),
        (EzpxShapeKind.MaxiCode, "MaxiCode"),
        (EzpxShapeKind.Gs1DataBar, "GS1DataBar"),
        (EzpxShapeKind.Gs1Composite, "GS1Composite"),
    ];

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

    private static string BuildEzpl(EzpxEditor editor) =>
        Encoding.UTF8.GetString(new EzplJob(editor.Template, new PrintValues(), new GdiRasterRenderer()).Build());

    private static void ShouldContainCmd(string job, string prefix, string expectedPrefix)
    {
        var lines = job.Split(new[] { (char)13, (char)10 }, StringSplitOptions.RemoveEmptyEntries);
        lines.ShouldContain(l => l.StartsWith(expectedPrefix, StringComparison.Ordinal),
            string.Join(" | ", lines.Where(l => l.StartsWith(prefix, StringComparison.Ordinal))));
    }

    private static void ApplyProps(EzpxEditor editor, params (string Key, string Value)[] pairs) =>
        editor.Apply([new EzpxShapeEdit(0, TwoDProperties: pairs.ToDictionary(p => p.Key, p => p.Value))]);

    [Fact]
    public void DefaultsReadCompleteForAllElevenTypes()
    {
        foreach (var (kind, xmlType) in All)
        {
            var editor = OpenWithKind(kind);
            var shape = (EzpxRasterShape)editor.Template.Label.Shapes[0];
            var fields = TwoDProperties.FieldsFor(xmlType);
            fields.Count.ShouldBeGreaterThan(0);
            fields.ShouldContain(f => f.InPanel);
            var values = TwoDProperties.Read(shape);
            values.Count.ShouldBe(fields.Count + 1); // + CaptionFontCmd (шрифт MultiLineCaption из панели)
            values["CaptionFontCmd"].ShouldNotBeNullOrWhiteSpace();
            foreach (var f in fields)
            {
                values.ContainsKey(f.Key).ShouldBeTrue($"{xmlType}.{f.Key}");
                if (f.Kind == TwoDFieldKind.Select)
                    f.EffectiveOptions(values).ShouldContain(o => o.Value == values[f.Key],
                        $"{xmlType}.{f.Key} value {values[f.Key]} must be an option");
            }
        }
    }

    [Fact]
    public void QrSettingsAndInvariantsWriteXmlAndNativeEzpl()
    {
        var editor = OpenWithKind(EzpxShapeKind.QrCode);
        var e = editor.Template.Label.Shapes[0].Element!;

        ApplyProps(editor, ("Multiple", "7"), ("ErrorCorrectionLevel", "Q"), ("TextEncoding", "1251"), ("Mask", "3"));
        e.Attribute("Multiple")!.Value.ShouldBe("7");
        e.Element("Multiple").ShouldBeNull();
        e.Attribute("ErrorCorrectionLevel")!.Value.ShouldBe(((int)'Q').ToString());
        e.Attribute("IsUTF8")!.Value.ShouldBe("false");
        e.Attribute("CodePage")!.Value.ShouldBe("1251");
        ShouldContainCmd(BuildEzpl(editor), "W", "W4,4,5,1,Q0,3,7,4");

        // Micro QR (Type=3): H запрещён (становится M -> 77), версия ограничена 0..4, маска игнорируется панелью.
        ApplyProps(editor, ("Type", "3"), ("ErrorCorrectionLevel", "H"), ("QrcodeVersion", "9"));
        e.Attribute("ErrorCorrectionLevel")!.Value.ShouldBe("77");
        e.Attribute("QrcodeVersion")!.Value.ShouldBe("4");

        // Digital Link и GS1 взаимоисключающиеся, как в GoLabel.
        ApplyProps(editor, ("DigitalLink", "true"));
        e.Attribute("bGS1")!.Value.ShouldBe("false");
        ApplyProps(editor, ("bGS1", "true"));
        e.Attribute("DigitalLink")!.Value.ShouldBe("false");
        TwoDProperties.WithValue("QRCode", TwoDProperties.Read((EzpxRasterShape)editor.Template.Label.Shapes[0]),
            "DigitalLink", "true")["bGS1"].ShouldBe("false");

        ApplyProps(editor, ("TextEncoding", "65001"));
        e.Attribute("IsUTF8")!.Value.ShouldBe("true");

        // Кириллица в CP1251: байты через ~hXX в превью/растре, превью строится (на Windows).
        if (OperatingSystem.IsWindows())
        {
            editor.Apply([new EzpxShapeEdit(0, Data: "Привет", TextProperties: new Dictionary<string, string> { ["Direction"] = "0" })]);
            var shape = (EzpxRasterShape)editor.Template.Label.Shapes[0];
            ApplyProps(editor, ("TextEncoding", "1251"));
            var png = LabelPreview.RenderShapePng(shape, 203)!;
            png.ShouldNotBeNull();
        }
    }

    [Fact]
    public void XmlNodeKindPreservedAttributeVersusChildElement()
    {
        // PDF417 Symbology — дочерний элемент.
        var pdf = OpenWithKind(EzpxShapeKind.Pdf417);
        var pe = pdf.Template.Label.Shapes[0].Element!;
        ApplyProps(pdf, ("Symbology", "MacroPdf417"), ("MacroOffsetX", "12"), ("Columns", "5"), ("Rows", "10"));
        pe.Element("Symbology")!.Value.ShouldBe("MacroPdf417");
        pe.Attribute("Symbology").ShouldBeNull();
        pe.Attribute("Columns")!.Value.ShouldBe("5");
        ShouldContainCmd(BuildEzpl(pdf), "PH", "PH4,4,2,4,10,5,1,4,0");

        // GS1 DataBar Symbology — атрибут.
        var bar = OpenWithKind(EzpxShapeKind.Gs1DataBar);
        var be = bar.Template.Label.Shapes[0].Element!;
        ApplyProps(bar, ("Symbology", "GS1Expanded"), ("Narrow", "3"), ("CaptionAlignment", "BottomAndCenter"));
        be.Attribute("Symbology")!.Value.ShouldBe("GS1Expanded");
        be.Element("Symbology").ShouldBeNull();
        ShouldContainCmd(BuildEzpl(bar), "B55", "B55,4,4,3,4,24,0,3,");

        // GS1 Composite: длинное имя enum GS1StackedOmnidirectional должно давать индекс 3 (B63), а не 0.
        var comp = OpenWithKind(EzpxShapeKind.Gs1Composite);
        var ce = comp.Template.Label.Shapes[0].Element!;
        ApplyProps(comp, ("Symbology", "GS1StackedOmnidirectional"));
        ce.Attribute("Symbology")!.Value.ShouldBe("GS1StackedOmnidirectional");
        ShouldContainCmd(BuildEzpl(comp), "B63", "B63,4,4,");

        // CaptionAlignment у DotCode — дочерний элемент, у QR — атрибут.
        var qr = OpenWithKind(EzpxShapeKind.QrCode);
        var qe = qr.Template.Label.Shapes[0].Element!;
        ApplyProps(qr, ("CaptionAlignment", "TopAndCenter"));
        qe.Attribute("CaptionAlignment")!.Value.ShouldBe("TopAndCenter");
        qe.Element("CaptionAlignment").ShouldBeNull();
    }

    [Fact]
    public void DataMatrixGraphicModeRemovedAndNativeFirstWithCaptionFallback()
    {
        var editor = OpenWithKind(EzpxShapeKind.DataMatrix);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        TwoDBarcode.PrintsNative(r).ShouldBeTrue();

        // «Печать картинкой» (GraphicMode) убрано из описания полей и диалога; старый XML-тег игнорируется в пользу нативной XRB.
        TwoDProperties.FieldsFor("DataMatrix").ShouldNotContain(f => f.Key == "GraphicMode");
        TwoDProperties.FieldsFor("GS1DataBar").ShouldNotContain(f => f.Key == "GraphicMode");
        r.Element!.SetElementValue("GraphicMode", "true");
        r.GraphicMode = true;
        TwoDProperties.Apply(r, new Dictionary<string, string> { ["GraphicMode"] = "true" });
        TwoDBarcode.PrintsNative(r).ShouldBeTrue();
        BuildEzpl(editor).ShouldContain("XRB4,4,");

        // Нативная команда возможна только без подписи; выбор подписи переводит на растр Q (где подпись рисуется).
        ApplyProps(editor, ("CaptionAlignment", "BottomAndLeft"));
        TwoDBarcode.PrintsNative(r).ShouldBeFalse();
        var head = Encoding.ASCII.GetString(new EzplJob(editor.Template, new PrintValues(), new GdiRasterRenderer()).Build());
        head.ShouldContain("Q4,4,");
        head.ShouldNotContain("XRB4,4,");

        ApplyProps(editor, ("CaptionAlignment", "None"));
        TwoDBarcode.PrintsNative(r).ShouldBeTrue();
        BuildEzpl(editor).ShouldContain("XRB4,4,");
    }

    [Fact]
    public void DotCodeAndCodaBlockSettingsAffectNativeCommands()
    {
        var dot = OpenWithKind(EzpxShapeKind.DotCode);
        dot.Apply([new EzpxShapeEdit(0, TwoDProperties: new Dictionary<string, string>
        {
            ["bBuiltinFont"] = "true", ["ModuleShape"] = "Circle",
        })]);
        BuildEzpl(dot).ShouldContain("B053,4,4,");

        var coda = OpenWithKind(EzpxShapeKind.CodaBlockF);
        ApplyProps(coda, ("Narrow", "3"), ("Height", "30"), ("ColsPerRow", "8"), ("Rows", "3"));
        var ce = coda.Template.Label.Shapes[0].Element!;
        ce.Attribute("Narrow")!.Value.ShouldBe("3");
        ce.Attribute("ColsPerRow")!.Value.ShouldBe("8");
        BuildEzpl(coda).ShouldContain("B052,4,4,3,2,30,0,0,8,3,F,");

        var maxi = OpenWithKind(EzpxShapeKind.MaxiCode);
        ApplyProps(maxi, ("Mode", "5"), ("CountryCode", "250"), ("PostalCode", "75001"), ("Class", "003"), ("SymbolCount", "2"), ("SymbolIndex", "2"));
        BuildEzpl(maxi).ShouldContain("M4,4,2,2,5,250,75001,003,0,1234");

        var han = OpenWithKind(EzpxShapeKind.HanXin);
        ApplyProps(han, ("Version", "V10"), ("ErrorCorrectionLevel", "L3"));
        TwoDProperties.Read(han.Template.Label.Shapes[0])["Version"].ShouldBe("V10");
        han.Template.Label.Shapes[0].Element!.Attribute("Version")!.Value.ShouldBe("V10");

        var micro = OpenWithKind(EzpxShapeKind.MicroPdf417);
        ApplyProps(micro, ("Mode", "12"));
        BuildEzpl(micro).ShouldContain("PM4,4,2,4,12,");

        var az = OpenWithKind(EzpxShapeKind.Aztec);
        ApplyProps(az, ("AztecEccMode", "Compact"), ("AztecEccValue", "2"), ("bMenu", "true"));
        ShouldContainCmd(BuildEzpl(az), "Z", "Z4,4,0,4,N,102,Y,4");
    }

    [Fact]
    public void BoundRectTracksModuleDataAndRotationWithoutMovingPosition()
    {
        var editor = OpenWithKind(EzpxShapeKind.QrCode, 40f, 60f);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        editor.Apply([new EzpxShapeEdit(0, Data: "123456789012345",
            TextProperties: new Dictionary<string, string> { ["Direction"] = "90" },
            TwoDProperties: new Dictionary<string, string> { ["Multiple"] = "6" })]);

        r.X.ShouldBe(40f, 0.01f);
        r.Y.ShouldBe(60f, 0.01f);
        var natural = TwoDBarcode.NaturalDotSize(r.TypeName, r.Data, r.Element, 203)!.Value;
        r.BoundRect.Width.ShouldBe(natural.Height, 1f);
        r.BoundRect.Height.ShouldBe(natural.Width, 1f);
        float.Parse(r.Element!.Element("BoundRect")!.Element("Width")!.Value, System.Globalization.CultureInfo.InvariantCulture)
            .ShouldBe(natural.Height, 1f);

        // Сохранение и повторная загрузка XML сохраняет настройки (совместимость сериализации).
        using var ms = new MemoryStream();
        editor.Save(ms);
        ms.Position = 0;
        var reloaded = EzpxReader.Load(ms);
        reloaded.Label.Shapes.Count.ShouldBe(1);
        var reloadedEditor = EzpxEditor.Load(new MemoryStream(ms.ToArray()));
        TwoDProperties.Read(reloadedEditor.Template.Label.Shapes[0])["Multiple"].ShouldBe("6");
    }

    [Fact]
    public void InvalidValuesThrowAndLeaveXmlUntouched()
    {
        var editor = OpenWithKind(EzpxShapeKind.QrCode);
        var e = editor.Template.Label.Shapes[0].Element!;
        Should.Throw<InvalidOperationException>(() => ApplyProps(editor, ("Multiple", "0")));
        Should.Throw<InvalidOperationException>(() => ApplyProps(editor, ("Multiple", "abc")));
        Should.Throw<InvalidOperationException>(() => ApplyProps(editor, ("ErrorCorrectionLevel", "Z")));
        e.Attribute("Multiple")!.Value.ShouldBe("5");

        var az = OpenWithKind(EzpxShapeKind.Aztec);
        ApplyProps(az, ("AztecEccMode", "Compact"));
        Should.Throw<InvalidOperationException>(() => ApplyProps(az, ("AztecEccValue", "9")));

        var maxi = OpenWithKind(EzpxShapeKind.MaxiCode);
        Should.Throw<InvalidOperationException>(() => ApplyProps(maxi, ("CountryCode", "ABCD")));
    }

    [Fact]
    public void LogoPatchRendersInPreviewAndForcesRasterQ()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = OpenWithKind(EzpxShapeKind.QrCode);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];

        string logoB64;
        using (var logo = new Bitmap(24, 24, PixelFormat.Format24bppRgb))
        {
            using (var g = Graphics.FromImage(logo)) g.Clear(Color.FromArgb(220, 30, 30));
            using var ms = new MemoryStream();
            logo.Save(ms, ImageFormat.Png);
            logoB64 = Convert.ToBase64String(ms.ToArray());
        }

        ApplyProps(editor, ("LogoBase64", logoB64));
        TwoDBarcode.PrintsNative(r).ShouldBeFalse();
        var png = LabelPreview.RenderShapePng(r, 203)!.Value;
        using var bmp = new Bitmap(new MemoryStream(png.Png));
        // Центр логотипа красный (белый стал прозрачным — R логотипа остаётся высоким).
        var c = bmp.GetPixel(bmp.Width / 2, bmp.Height / 2);
        ((int)c.R).ShouldBeGreaterThan(180);

        ApplyProps(editor, ("LogoBase64", ""));
        r.Element!.Attribute("LogoBase64").ShouldBeNull();
        TwoDBarcode.PrintsNative(r).ShouldBeTrue();
    }
}
