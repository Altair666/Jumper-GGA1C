using System.Drawing;
using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

public sealed class WindowsTextPanelTests
{
    private static EzpxEditor Open(string type)
    {
        XElement shape = EzpxShapeFactory.Create(EzpxShapeKind.WindowText, 150, 200, 1, 12);
        shape.SetAttributeValue(EzpxXml.Xsi + "type", type);
        shape.SetAttributeValue("FontCmd", "Arial,16");
        shape.SetAttributeValue("Alignment", "Left");
        shape.SetElementValue("Data", "AB CD EF");
        shape.Element("BoundRect")!.SetElementValue("Width", 160);
        shape.Element("BoundRect")!.SetElementValue("Height", 90);
        var doc = new XDocument(new XElement("PrintJob", new XElement("FormatVersion", "1"),
            new XElement("Setup", new XAttribute("Dpi", 203)), new XElement("Label", new XElement("qlabel", shape))));
        return EzpxEditor.Load(new MemoryStream(Encoding.UTF8.GetBytes(doc.ToString())));
    }

    private static EzpxShape Shape(EzpxEditor editor) => Assert.Single(editor.Template.Label.Shapes);

    private static void Patch(EzpxEditor editor, Dictionary<string, string> properties) =>
        editor.Apply([new EzpxShapeEdit(0) { TextProperties = properties }]);

    private static EzpxShape Reopen(EzpxEditor editor)
    {
        using var stream = new MemoryStream();
        editor.Save(stream);
        return Shape(EzpxEditor.Load(new MemoryStream(stream.ToArray())));
    }

    [Theory]
    [InlineData("WindowText")]
    [InlineData("GdiWindowTextBox")]
    [InlineData("WindowTextBox")]
    public void Windows_font_label_reads_native_family(string type)
    {
        var shape = Shape(Open(type));
        Assert.Equal("Arial", EzpxTextProperties.WindowsFontFamily(shape));
        shape.Element!.SetAttributeValue("FontCmd", "Times New Roman,12,BI");
        Assert.Equal("Times New Roman", EzpxTextProperties.WindowsFontFamily(shape));
        shape.Element.SetAttributeValue("FontCmd", null);
        Assert.Equal("Microsoft Sans Serif", EzpxTextProperties.WindowsFontFamily(shape));
    }

    [Theory]
    [InlineData(FontSource.BuiltIn_Bitmap_Font, FontIDs.A, "Внутренний шрифт (A)")]
    [InlineData(FontSource.TrueType_Font, FontIDs.Default, "True Type / Open Type Font (Built-in)")]
    [InlineData(FontSource.TrueType_Font, FontIDs.B, "True Type / Open Type Font (TB)")]
    [InlineData(FontSource.DownLoad_Bitmap_Font, FontIDs.C, "Мягкий шрифт (VC)")]
    [InlineData(FontSource.DownLoad_Asia_Font_8, FontIDs.Default, "Азиатский шрифт (AZ8)")]
    public void Printer_font_label_preserves_native_slot(FontSource source, FontIDs slot, string label) =>
        Assert.Equal(label, EzpxTextProperties.PrinterFontType(new EzpxText { FontType = source, FontId = slot }));

    [Fact]
    public void WindowsText_round_trips_native_orientation_angle_and_flags()
    {
        var editor = Open("WindowText");
        Patch(editor, new() { ["WindowsDirection"] = "Angle90_Vertical", ["Angle"] = "37",
            ["FontWidthRatio"] = "1.28", ["bSpaceCropping"] = "true", ["IsInverse"] = "true" });
        var result = Reopen(editor);
        Assert.Equal(Orientation.Angle90_Vertical, result.Direction);
        Assert.Equal("37", (string?)result.Element!.Element("Angle"));
        Assert.Equal("1280", (string?)result.Element.Attribute("FontWidth"));
        Assert.Equal("1000", (string?)result.Element.Attribute("FontHeight"));
        Assert.Equal("true", (string?)result.Element.Attribute("bSpaceCropping"));
        Assert.Equal("true", (string?)result.Element.Element("IsInverse"));
        Assert.Null(result.Element.Attribute("IsInverse"));
    }

    [Fact]
    public void FixedBox_round_trips_native_alignments_dimensions_and_flags()
    {
        var editor = Open("GdiWindowTextBox");
        editor.Apply([new EzpxShapeEdit(0) { Width = 90, Height = 160, TextProperties = new Dictionary<string, string>
        {
            ["WindowsDirection"] = "Angle90", ["Alignment"] = "Distributed", ["Bounding"] = "Bottom",
            ["AutoFontResize"] = "true", ["bSpaceCropping"] = "true", ["IsInverse"] = "true",
        }}]);
        var result = Assert.IsType<EzpxRasterShape>(Reopen(editor));
        Assert.Equal(Orientation.Angle90, result.Direction);
        Assert.Equal(TextAlignment.Distributed, result.Alignment);
        Assert.Equal(90f, result.BoundRect.Width);
        Assert.Equal(160f, result.BoundRect.Height);
        Assert.Equal("Bottom", (string?)result.Element!.Attribute("BoundingAlignment"));
        Assert.True(EzpxTextProperties.ReadBool(result, "AutoFontResize"));
        Assert.True(EzpxTextProperties.ReadBool(result, "bSpaceCropping"));
        Assert.Equal("true", (string?)result.Element.Element("IsInverse"));
        Assert.Null(result.Element.Attribute("IsInverse"));
    }

    [Theory]
    [InlineData("WindowText", "Alignment", "Distributed")]
    [InlineData("WindowText", "Bounding", "Bottom")]
    [InlineData("GdiWindowTextBox", "Angle", "30")]
    [InlineData("GdiWindowTextBox", "WindowsDirection", "Angle90_Vertical")]
    [InlineData("WindowTextBox", "bSpaceCropping", "true")]
    [InlineData("WindowTextBox", "Alignment", "Distributed")]
    [InlineData("WindowTextBox", "AutoFontResize", "true")]
    public void Rejects_settings_of_other_text_types(string type, string key, string value) =>
        Assert.Throws<InvalidOperationException>(() => Patch(Open(type), new() { [key] = value }));

    [Fact]
    public void WindowText_has_opaque_inverse_glyphs_and_crops_its_margins()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open("WindowText");
        var original = LabelPreview.RenderShapePng(Shape(editor), 203)!.Value;
        Patch(editor, new() { ["bSpaceCropping"] = "true" });
        var cropped = LabelPreview.RenderShapePng(Shape(editor), 203)!.Value;
        Assert.True(cropped.HeightDots < original.HeightDots);
        Patch(editor, new() { ["bSpaceCropping"] = "false", ["IsInverse"] = "true" });
        var inverse = LabelPreview.RenderShapePng(Shape(editor), 203)!.Value;
        using var stream = new MemoryStream(inverse.Png);
        using var bitmap = new Bitmap(stream);
        Assert.Equal(Color.Black.ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
        Assert.True(Enumerable.Range(0, bitmap.Height).Any(y => Enumerable.Range(0, bitmap.Width)
            .Any(x => bitmap.GetPixel(x, y).ToArgb() == Color.White.ToArgb())));
        Patch(editor, new() { ["WindowsDirection"] = "Angle0_Vertical", ["IsInverse"] = "false" });
        var column = LabelPreview.RenderShapePng(Shape(editor), 203)!.Value;
        Assert.True(column.HeightDots > original.HeightDots && column.WidthDots < original.WidthDots);
        Patch(editor, new() { ["WindowsDirection"] = "Angle0", ["Angle"] = "33" });
        var angled = LabelPreview.RenderShapePng(Shape(editor), 203)!.Value;
        Assert.True(angled.HeightDots > original.HeightDots);
    }

    [Fact]
    public void FixedBox_rotate_and_align_keeps_raster_dimensions_and_uses_different_pixels()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open("GdiWindowTextBox");
        var original = LabelPreview.RenderShapePng(Shape(editor), 203)!.Value;
        Patch(editor, new() { ["Alignment"] = "Distributed", ["Bounding"] = "Bottom", ["bSpaceCropping"] = "true" });
        var aligned = LabelPreview.RenderShapePng(Shape(editor), 203)!.Value;
        Assert.False(original.Png.SequenceEqual(aligned.Png));
        Patch(editor, new() { ["WindowsDirection"] = "Angle90", ["IsInverse"] = "true" });
        var rotated = LabelPreview.RenderShapePng(Shape(editor), 203)!.Value;
        Assert.Equal(160, rotated.WidthDots);
        Assert.Equal(90, rotated.HeightDots);
        Assert.False(aligned.Png.SequenceEqual(rotated.Png));
    }
}
