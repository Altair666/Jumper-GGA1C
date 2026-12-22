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
    public void Settings_write_only_native_attributes_and_round_trip()
    {
        var editor = Open(e => e.SetElementValue("Data", "^F01"));
        var before = EzpxBarcodeProperties.Read(Code(editor));
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: before)]);
        Assert.False(editor.HasXmlChanges);
        var after = before with { Rotation = 90, Alignment = "TopAndRight", BuiltinFont = false,
            OffsetDots = 24, FontFamily = "Arial", FontPoints = 12.5f, FontStyle = 3 };
        var expected = new XElement(Code(editor).Element!);
        expected.SetAttributeValue("Direction", "Angle90");
        expected.SetAttributeValue("CaptionAlignment", "TopAndRight");
        expected.SetAttributeValue("bBuiltinFont", "false");
        expected.SetAttributeValue("Offset", "24");
        expected.SetAttributeValue("FontCmd", "Arial,12.5,BI\r\n");
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: after)]);
        var reopened = Reopen(editor);
        Assert.True(XNode.DeepEquals(expected, reopened.Element));
        Assert.Equal(after, EzpxBarcodeProperties.Read(reopened));
        Assert.Equal("^F01", reopened.Data);
    }

    [Theory]
    [InlineData(0, "99", 1)]
    [InlineData(12, "TopAndLeft", 1)]
    [InlineData(360, "TopAndLeft", 1)]
    [InlineData(0, "TopAndLeft", 0)]
    [InlineData(0, "TopAndLeft", 101)]
    public void Rejects_unsupported_settings_before_writing(int rotation, string alignment, float offset)
    {
        var editor = Open();
        var settings = EzpxBarcodeProperties.Read(Code(editor)) with
            { Rotation = rotation, Alignment = alignment, OffsetDots = offset };
        Assert.Throws<InvalidOperationException>(() => editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: settings)]));
        Assert.False(editor.HasXmlChanges);
    }

    [Fact]
    public void All_nine_caption_positions_render_and_none_removes_the_caption()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open(e => e.SetAttributeValue("Width", 10));
        var before = EzpxBarcodeProperties.Read(Code(editor));
        var images = new HashSet<string>();
        foreach (var caption in Enum.GetValues<CaptionType>())
        {
            editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: before with { Alignment = caption.ToString() })]);
            var rendered = LabelPreview.RenderShapePng(Code(editor), 203)!.Value;
            Assert.Equal(caption != CaptionType.None, rendered.HeightDots > Code(editor).Height);
            Assert.True(images.Add(Convert.ToBase64String(rendered.Png)), $"Repeated rendering for {caption}");
        }
    }

    [Fact]
    public void System_caption_applies_offset_and_font_but_printer_caption_does_not()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open();
        var before = EzpxBarcodeProperties.Read(Code(editor));
        var builtin = LabelPreview.RenderShapePng(Code(editor), 203)!.Value;
        var changed = before with { BuiltinFont = false, OffsetDots = 24, FontFamily = "Arial", FontPoints = 80f, FontStyle = 1 };
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: changed)]);
        var system = LabelPreview.RenderShapePng(Code(editor), 203)!.Value;
        Assert.True(system.HeightDots > builtin.HeightDots);
        Assert.True(system.WidthDots > builtin.WidthDots);
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: changed with { BuiltinFont = true })]);
        Assert.Equal(builtin.Png, LabelPreview.RenderShapePng(Code(editor), 203)!.Value.Png);
        Assert.Equal(24, Reopen(editor).Offset);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(90, 1)]
    [InlineData(180, 2)]
    [InlineData(270, 3)]
    public void Rotation_uses_native_anchor_in_png_command_and_raster_job(int rotation, int direction)
    {
        if (!OperatingSystem.IsWindows()) return;
        const int x = 200, y = 201;
        var editor = Open();
        var bar = Code(editor);
        var settings = EzpxBarcodeProperties.Read(bar) with { Alignment = "None", Rotation = rotation };
        var renderer = new GdiRasterRenderer();
        editor.Apply([new EzpxShapeEdit(0, X: x, Y: y, BarcodeSettings: settings)]);
        Assert.Contains($",{x},{y},2,4,60,{direction},0,1234", Build());
        var rotated = LabelPreview.RenderShapePng(bar, 203)!.Value;
        Assert.Equal(rotation is 90 or 270 ? 60 : 154, rotated.WidthDots);
        Assert.Equal(rotation is 90 or 270 ? 154 : 60, rotated.HeightDots);
        int dx = rotation is 90 or 180 ? -rotated.WidthDots : 0;
        int dy = rotation is 180 or 270 ? -rotated.HeightDots : 0;
        Assert.Equal((dx, dy), ((int)rotated.OffsetXDots, (int)rotated.OffsetYDots));
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: settings with { BuiltinFont = false })]);
        Assert.Contains($"Q{x + dx},{y + dy},{(rotated.WidthDots + 7) / 8},{rotated.HeightDots}\n", Build());

        string Build() => Encoding.ASCII.GetString(new EzplJob(editor.Template, new PrintValues(), renderer).Build());
    }
}
