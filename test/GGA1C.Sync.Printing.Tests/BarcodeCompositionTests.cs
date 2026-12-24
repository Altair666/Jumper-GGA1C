using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

public sealed partial class BarcodePanelTests
{
    [Theory]
    [MemberData(nameof(AllNativeSymbols))]
    public void Every_symbol_has_valid_default_caption_and_round_trips_common_sidebar_flags(BarCodeType type)
    {
        var editor = Open(e => e.SetAttributeValue("Symbology", type));
        var code = Code(editor);
        var caption = EzpxBarcodeProperties.DefaultCaption(type);
        Assert.Contains(caption, EzpxBarcodeProperties.Captions(type));
        var settings = EzpxBarcodeProperties.Read(code) with { Alignment = caption.ToString(), Rotation = 270,
            BuiltinFont = true, CenterOnPrint = true, RemoveSerialPadding = true };
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: settings)]);
        Assert.Equal(settings, EzpxBarcodeProperties.Read(Reopen(editor)));
        Assert.Equal(EzpxBarcodeProperties.HasWide(type), EzpxBarcodeDimensions.Enabled(BarcodeDimension.Wide, type));
    }

    [Fact]
    public void Linked_barcode_uses_current_source_and_clock_not_the_snapshot_and_rejects_cycles()
    {
        var editor = Open(e =>
        {
            e.SetAttributeValue("Symbology", "Code128Auto");
            e.SetElementValue("ItemLabel", "barcode");
            e.SetElementValue("LinkMode", "DisplayData");
            e.SetElementValue("Data", "OLD^D%d+0001.00^T%H-001.30");
            e.SetElementValue("DateFormat", "y4-mn-dd");
            e.Element("ItemInfoList")!.ReplaceNodes(
                Item(4, "OLD", "source"), Item(6, "^D%d+0001.00"), Item(7, "^T%H-001.30"));
        });
        var barcode = Code(editor);
        var source = EzpxShapeFactory.Create(EzpxShapeKind.Text, 20, 40, 2, 8);
        source.SetElementValue("ItemLabel", "source");
        source.SetElementValue("Data", "NEW^D%y");
        source.SetElementValue("DateFormat", "y2-mn-dd");
        editor.AddShape(source);
        var job = new EzplJob(editor.Template, new PrintValues { Clock = new BarcodeClock() });
        Assert.Equal("NEW262201", job.FillPrintingData(barcode, bformat: false));
        Assert.Equal(new[] { "NEW26", "22", "01" }, job.PreviewPartValues(barcode, null));
        var graphic = Assert.IsType<EzpxText>(editor.Template.Label.Shapes[0]);
        graphic.LinkMode = "DisplayData";
        graphic.ItemInfoCount = 1;
        graphic.Element!.Element("ItemInfoList")!.ReplaceNodes(Item(4, "", "barcode"));
        Assert.Throws<InvalidOperationException>(() => job.FillPrintingData(barcode, bformat: false));

        static XElement Item(int kind, string value, string? label = null) => new("Item",
            new XElement("ItemSymbol", kind), new XElement("ItemData", value),
            label == null ? null : new XElement("LinkItemLabel", label));
    }

    [Fact]
    public void Buffer_fields_use_each_record_without_requiring_an_external_database()
    {
        var editor = Open(e =>
        {
            e.SetAttributeValue("Symbology", "Code128Auto");
            e.SetElementValue("Data", "^F00-^F01");
        });
        var label = editor.Template.Label;
        label.DataBaseFormat = "None";
        Assert.True(label.UsesRecords);
        var job = new EzplJob(editor.Template, new PrintValues { Records = [["ABC", "12"], ["XYZ", "98"]] });
        var command = System.Text.Encoding.ASCII.GetString(job.Build());
        Assert.Contains("ABC-12", command);
        Assert.Contains("XYZ-98", command);
        Assert.DoesNotContain("^F00", command);
        Code(editor).Data = "^^F00";
        Assert.False(label.UsesRecords);
        Code(editor).Data = "^F00";
        Code(editor).IsPrint = false;
        Assert.False(label.UsesRecords);
    }

    [Fact]
    public void Composed_preview_requires_every_database_field_and_does_not_change_raw_data()
    {
        if (!OperatingSystem.IsWindows()) return;
        const string data = "^F00^F01";
        var editor = Open(e =>
        {
            e.SetElementValue("Data", data);
            e.Element("ItemInfoList")!.ReplaceNodes(new[] { "^F00", "^F01" }.Select(value => new XElement("Item",
                new XElement("ItemSymbol", 5), new XElement("ItemData", value))));
        });
        var barcode = Code(editor);
        Assert.Null(LabelPreview.RenderShapePng(barcode, 203, editor.Template));
        Assert.Null(LabelPreview.RenderShapePng(barcode, 203, editor.Template, ["A"]));
        Assert.NotNull(LabelPreview.RenderShapePng(barcode, 203, editor.Template, ["A", "123"]));
        Assert.Equal(data, Reopen(editor).Data);
    }

    [Fact]
    public void Isbt_checksum_box_thickness_changes_caption_but_not_its_extent()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open(e =>
        {
            e.SetAttributeValue("Symbology", "ISBT");
            e.SetAttributeValue("bBuiltinFont", false);
            e.SetAttributeValue("FontCmd", "Arial,24");
            e.SetElementValue("ISBT_AutoCheckSum", true);
            e.SetElementValue("Data", "=W000007123456");
        });
        var code = Code(editor);
        var settings = EzpxBarcodeProperties.Read(code);
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: settings with { BoxThickness = 1 })]);
        var thin = LabelPreview.RenderShapePng(code, 203)!.Value;
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: settings with { BoxThickness = 8 })]);
        var thick = LabelPreview.RenderShapePng(code, 203)!.Value;
        Assert.Equal((thin.WidthDots, thin.HeightDots), (thick.WidthDots, thick.HeightDots));
        Assert.False(thin.Png.SequenceEqual(thick.Png));
        Assert.Equal(8, Reopen(editor).BoxThickness);
    }

    [Fact]
    public void Gs1_wizard_splits_into_native_parts_and_places_fnc1_after_variable_length_ai()
    {
        Assert.Equal(new[] { "0112345678901231", "10ABC&G", "17270101" }, EzpxGs1Text.Split("(01)1234567890123(10)ABC(17)270101"));
        Assert.Equal(new[] { "0112345678901231", "10ABC&G", "17270101" }, EzpxGs1Text.Split("011234567890123110ABC&G17270101"));
        Assert.Empty(EzpxGs1Text.Split("(01)XX(10)ABC"));
        Assert.Equal("&G&S(13)&B&A&F&S(10)", EzpxBarcodeText.FromDisplay(BarCodeType.Code128Auto, "<FNC1><CR><FNC2><FNC3><FNC4><LF>"));
    }

    private sealed class BarcodeClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 21, 2, 57, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}
