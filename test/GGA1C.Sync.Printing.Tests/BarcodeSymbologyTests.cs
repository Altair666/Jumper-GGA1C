using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

public sealed partial class BarcodePanelTests
{
    [Fact]
    public void Symbology_changes_only_the_native_attribute_and_keeps_linked_data()
    {
        var editor = Open(e => e.SetElementValue("Data", "^F01"));
        var original = new XElement(Code(editor).Element!);
        var before = EzpxBarcodeProperties.Read(Code(editor));
        var extended = before with { Symbology = nameof(BarCodeType.Code39Extended) };
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: extended)]);
        var reopened = Reopen(editor);
        var expected = new XElement(original);
        expected.SetAttributeValue("Symbology", "Code39Extended");
        Assert.True(XNode.DeepEquals(expected, reopened.Element));
        Assert.Equal(extended, EzpxBarcodeProperties.Read(reopened));
        Assert.True(EzpxBarcodeDimensions.CanEdit(reopened));
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: before)]);
        Assert.True(XNode.DeepEquals(original, Reopen(editor).Element));
    }

    [Theory]
    [InlineData("Logmars")]
    [InlineData("EAN13")]
    [InlineData("0")]
    [InlineData("code39extended")]
    public void Rejects_unknown_or_unimplemented_choices(string symbology)
    {
        var editor = Open();
        var request = EzpxBarcodeProperties.Read(Code(editor)) with { Symbology = symbology };
        Assert.Throws<InvalidOperationException>(() => editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: request)]));
        Assert.False(editor.HasXmlChanges);
    }

    [Theory]
    [InlineData("aZ$*?", "+AZ/D/J%J")]
    [InlineData("/.:@_[`{~", "/O./Z%V%O%K%W%P%S")]
    [InlineData("123 ABC", "123 ABC")]
    public void Extended_bars_match_the_standard_code39_shift_pairs(string data, string encoded)
    {
        if (!OperatingSystem.IsWindows()) return;
        var extended = Open(e =>
        {
            e.SetAttributeValue("Symbology", "Code39Extended");
            e.SetAttributeValue("CaptionAlignment", "None");
            e.SetElementValue("Data", data);
        });
        var standard = Open(e =>
        {
            e.SetAttributeValue("CaptionAlignment", "None");
            e.SetElementValue("Data", encoded);
        });
        Assert.Equal(LabelPreview.RenderShapePng(Code(standard), 203)!.Value.Png,
            LabelPreview.RenderShapePng(Code(extended), 203)!.Value.Png);
    }

    [Fact]
    public void Extended_renders_substituted_buffer_value_and_keeps_original_when_saved()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open(e =>
        {
            e.SetAttributeValue("Symbology", "Code39Extended");
            e.SetElementValue("Data", "^F01");
        });
        Assert.Null(LabelPreview.RenderShapePng(Code(editor), 203));
        Assert.False(editor.HasXmlChanges);
        editor.Apply([new EzpxShapeEdit(0, Data: "a123")], previewData: true);
        Assert.NotNull(LabelPreview.RenderShapePng(Code(editor), 203));
    }

    [Fact]
    public void Extended_uses_native_command_or_gdi_based_on_caption_mode()
    {
        var editor = Open(e =>
        {
            e.SetAttributeValue("Symbology", "Code39Extended");
            e.SetElementValue("Data", "a123");
        });
        var before = EzpxBarcodeProperties.Read(Code(editor));
        Assert.Contains("BA,20,30,2,4,60,0,3,a123", Print());
        if (!OperatingSystem.IsWindows()) return;
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: before with { BuiltinFont = false })]);
        Assert.Contains("Q20,30,", Print(new GdiRasterRenderer()));

        string Print(IRasterRenderer? renderer = null) => Encoding.ASCII.GetString(
            new EzplJob(editor.Template, new PrintValues(), renderer).Build());
    }
}
