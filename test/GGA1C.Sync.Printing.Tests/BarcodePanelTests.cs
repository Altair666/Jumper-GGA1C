using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

public sealed class BarcodePanelTests
{
    private static EzpxEditor Open(Action<XElement>? configure = null)
    {
        var shape = EzpxShapeFactory.Create(EzpxShapeKind.BarCode, 20, 30, 1, 8);
        configure?.Invoke(shape);
        var doc = new XDocument(new XElement("PrintJob", new XElement("FormatVersion", "1"),
            new XElement("Setup", new XAttribute("Dpi", 203)), new XElement("Label", new XElement("qlabel", shape))));
        return EzpxEditor.Load(new MemoryStream(Encoding.UTF8.GetBytes(doc.ToString())));
    }

    private static EzpxBarCode Code(EzpxEditor editor) => Assert.IsType<EzpxBarCode>(Assert.Single(editor.Template.Label.Shapes));

    private static EzpxBarCode Reopen(EzpxEditor editor)
    {
        using var stream = new MemoryStream();
        editor.Save(stream);
        return Code(EzpxEditor.Load(new MemoryStream(stream.ToArray())));
    }

    [Theory]
    [InlineData(203, 8)]
    [InlineData(300, 12)]
    [InlineData(600, 24)]
    public void Uses_native_panel_scale(float dpi, double dotsPerMm) =>
        Assert.Equal(dotsPerMm, EzpxBarcodeDimensions.DotsPerMillimetre(dpi));

    [Fact]
    public void Saves_three_native_attributes_and_leaves_existing_legacy_nodes_alone()
    {
        var editor = Open(e => e.SetElementValue("Width", "99"));
        var expected = new XElement(Code(editor).Element!);
        expected.SetAttributeValue("Width", "7.5");
        expected.SetAttributeValue("Narrow", "3");
        expected.SetAttributeValue("Height", "100");
        Assert.Equal(4f, Code(editor).Width);
        editor.Apply([new EzpxShapeEdit(0, Width: 7.5f, Height: 100, BarcodeNarrowDots: 3)]);
        var reopened = Reopen(editor);
        Assert.Equal((7.5f, 3f, 100f), (reopened.Width, reopened.Narrow, reopened.Height));
        Assert.True(XNode.DeepEquals(expected, reopened.Element));
    }

    [Theory]
    [InlineData(2, 1, 24)]
    [InlineData(60, 30, 1200)]
    public void Accepts_native_endpoints(float width, float narrow, float height)
    {
        var editor = Open();
        editor.Apply([new EzpxShapeEdit(0, Width: width, Height: height, BarcodeNarrowDots: narrow)]);
        var code = Reopen(editor);
        Assert.Equal((width, narrow, height), (code.Width, code.Narrow, code.Height));
        Assert.Null(code.Element!.Element("Width"));
        Assert.Null(code.Element.Element("Narrow"));
        Assert.Null(code.Element.Element("Height"));
    }

    [Theory]
    [InlineData(1.9f, 2, 60)]
    [InlineData(61, 2, 60)]
    [InlineData(5, 0.9f, 60)]
    [InlineData(5, 31, 60)]
    [InlineData(5, 2, 23.9f)]
    [InlineData(5, 2, 1201)]
    [InlineData(5, 2, float.NaN)]
    public void Rejects_out_of_range_patch_without_partially_writing_sizes(float width, float narrow, float height)
    {
        var editor = Open();
        Assert.Throws<InvalidOperationException>(() => editor.Apply(
            [new EzpxShapeEdit(0, Width: width, Height: height, BarcodeNarrowDots: narrow)]));
        Assert.False(editor.HasXmlChanges);
    }

    [Fact]
    public void Keeps_unedited_out_of_range_sizes()
    {
        var editor = Open(e => e.SetAttributeValue("Height", 20));
        editor.Apply([new EzpxShapeEdit(0, Width: 4, Height: 20, BarcodeNarrowDots: 2)]);
        Assert.False(editor.HasXmlChanges);
        editor.Apply([new EzpxShapeEdit(0, BarcodeNarrowDots: 3)]);
        Assert.Equal(20f, Reopen(editor).Height);
    }

    [Theory]
    [InlineData("Symbology", "Logmars")]
    [InlineData("Direction", "Angle90")]
    [InlineData("CaptionAlignment", "BottomAndLeft")]
    public void Keeps_unsupported_barcode_sizes_unchanged(string attribute, string value)
    {
        var editor = Open(e => e.SetAttributeValue(attribute, value));
        Assert.False(EzpxBarcodeDimensions.CanEdit(Code(editor)));
        editor.Apply([new EzpxShapeEdit(0)]);
        Assert.False(editor.HasXmlChanges);
        Assert.Throws<InvalidOperationException>(() => editor.Apply([new EzpxShapeEdit(0, BarcodeNarrowDots: 3)]));
        Assert.False(editor.HasXmlChanges);
    }

    [Fact]
    public void Command_job_in_memory_uses_reopened_dimensions_in_native_order()
    {
        var editor = Open();
        editor.Apply([new EzpxShapeEdit(0, Width: 7, Height: 100, BarcodeNarrowDots: 3)]);
        using var stream = new MemoryStream();
        editor.Save(stream);
        var template = EzpxEditor.Load(new MemoryStream(stream.ToArray())).Template;
        var command = Encoding.ASCII.GetString(new EzplJob(template, new PrintValues()).Build());
        Assert.Contains(",20,30,3,7,100,0,", command);
    }

    [Theory]
    [InlineData("TopAndLeft")]
    [InlineData("BottomAndCenter")]
    public void Preview_of_buffer_data_uses_all_three_dimensions_without_saving_buffer_data(string caption)
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open(e => { e.SetAttributeValue("CaptionAlignment", caption); e.SetElementValue("Data", "^F01"); });
        var preview = Open(e => { e.SetAttributeValue("CaptionAlignment", caption); e.SetElementValue("Data", "^F01"); });
        preview.Apply([new EzpxShapeEdit(0, Data: "A123")], previewData: true);
        var original = LabelPreview.RenderShapePng(Code(preview), 203)!.Value;
        var sizes = new EzpxShapeEdit(0, Width: 5, Height: 75, BarcodeNarrowDots: 3);
        preview.Apply([sizes], previewData: true);
        var changed = LabelPreview.RenderShapePng(Code(preview), 203)!.Value;
        Assert.Equal(original.WidthDots + 59, changed.WidthDots);
        Assert.Equal(original.HeightDots + 15, changed.HeightDots);
        Assert.False(original.Png.SequenceEqual(changed.Png));
        editor.Apply([sizes]);
        Assert.Equal("^F01", Reopen(editor).Data);
    }
}
