using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

/// <summary>1.0.46: «Кодировка текста» выше «Данные содержат…» в 2D и правка шрифта Windows-текста из тулбара.</summary>
public sealed class WindowsToolbarFontTests
{
    private static EzpxEditor OpenShape(XElement element)
    {
        var doc = new XDocument(new XElement("PrintJob",
            new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi.NamespaceName!),
            new XElement("FormatVersion", 1),
            new XElement("Label", new XElement("qlabel", element)),
            new XElement("Setup", new XAttribute("LabelWidth", 80), new XAttribute("LabelLength", 60),
                new XElement("Dpi", 203))));
        return EzpxEditor.Load(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(doc.ToString())));
    }

    private static EzpxEditor OpenWindows(string typeName)
    {
        var el = EzpxShapeFactory.Create(EzpxShapeKind.WindowText, 10, 10, 1, 12f);
        var xsi = XNamespace.Get(EzpxXml.Xsi.NamespaceName!);
        el.SetAttributeValue(xsi + "type", typeName);
        return OpenShape(el);
    }

    [Fact]
    public void TwoD_Aztec_TextEncodingRowIsAbove_DataContainsSwitches()
    {
        var page = TwoDProperties.SymbologyPage("Aztec");
        int codePageIdx = page.Rows.ToList().FindIndex(r => r.Keys.Contains("CodePage"));
        int ecicIdx = page.Rows.ToList().FindIndex(r => r.Keys.Contains("bECIC"));
        codePageIdx.ShouldBeGreaterThanOrEqualTo(0);
        ecicIdx.ShouldBeGreaterThan(codePageIdx);
    }

    [Theory]
    [InlineData("WindowText")]
    [InlineData("GdiWindowTextBox")]
    [InlineData("WindowTextBox")]
    public void WindowsText_FontPatch_UpdatesFontCmd_AndAlignment(string typeName)
    {
        var editor = OpenWindows(typeName);
        var shape = editor.Template.Label.Shapes.Single();
        shape.Element!.SetAttributeValue("FontCmd", "Arial,24,");
        EzpxTextProperties.Apply(shape, new Dictionary<string, string>
        {
            ["FontFamily"] = "Calibri",
            ["FontSize"] = "36",
            ["Bold"] = "true",
            ["Underline"] = "true",
            ["Alignment"] = "Center",
        });

        string cmd = shape.Element.Attribute("FontCmd")!.Value;
        cmd.Split(',')[0].ShouldBe("Calibri");
        float.Parse(cmd.Split(',')[1], System.Globalization.CultureInfo.InvariantCulture).ShouldBe(36f);
        cmd.Split(',')[2].ShouldContain("B");
        cmd.Split(',')[2].ShouldContain("U");
        cmd.Split(',')[2].ShouldNotContain("I");
        shape.Alignment.ShouldBe(TextAlignment.Center);
        shape.Element.Attribute("Alignment")!.Value.ShouldBe("Center");
        EzpxTextProperties.WindowsFontSizePoints(shape).ShouldBe(36f);
        EzpxTextProperties.WindowsFontFamily(shape).ShouldBe("Calibri");
    }

    [Fact]
    public void WindowsText_FontSize_RejectsOutOfRange()
    {
        var el = EzpxShapeFactory.Create(EzpxShapeKind.WindowText, 10, 10, 1, 12f);
        var editor = OpenShape(el);
        var shape = editor.Template.Label.Shapes.Single();
        Should.Throw<InvalidOperationException>(() => EzpxTextProperties.Apply(shape,
            new Dictionary<string, string> { ["FontSize"] = "0" }));
        Should.Throw<InvalidOperationException>(() => EzpxTextProperties.Apply(shape,
            new Dictionary<string, string> { ["FontFamily"] = "Bad,Name" }));
    }
}
