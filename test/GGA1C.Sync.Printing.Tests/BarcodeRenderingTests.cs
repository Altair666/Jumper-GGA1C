using System.Drawing;
using System.Runtime.Versioning;
using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

public sealed partial class BarcodeRenderingTests
{
    [Fact]
    public void Reference_cases_cover_each_symbol_once() =>
        Assert.Equal(Enum.GetValues<BarCodeType>(), NativeSamples.Select(x => (BarCodeType)x[0]));

    public static IEnumerable<object[]> InsertionTypes => Enum.GetValues<BarCodeType>().Select(type => new object[] { type });

    [Theory]
    [MemberData(nameof(InsertionTypes))]
    public void Direct_insertion_uses_native_symbol_and_valid_data(BarCodeType type)
    {
        if (!OperatingSystem.IsWindows()) return;

        using var source = Template(BarCodeType.Code39, "1234");
        var editor = EzpxEditor.Load(source);
        var shape = EzpxShapeFactory.Create(EzpxShapeKind.BarCode, 20, 30, editor.NextShapeId(), 8, barcodeType: type);
        var index = editor.AddShape(shape);
        editor.AdjustNewShapeBounds(index);
        using var saved = new MemoryStream();
        editor.Save(saved);
        saved.Position = 0;
        var reopened = EzpxReader.Load(saved);
        var barcode = Assert.IsType<EzpxBarCode>(reopened.Label.Shapes[index]);
        Assert.Equal(type.ToString(), (string?)barcode.Element?.Attribute("Symbology"));
        Assert.NotEmpty(barcode.Data);
        Assert.NotNull(LabelPreview.RenderShapePng(barcode, reopened.Setup.Dpi));
        saved.Position = 0;
        var job = new GoLabelDriver().Build(saved, new PrintValues());
        Assert.NotEmpty(job);
    }

    [Theory]
    [MemberData(nameof(NativeSamples))]
    public void GoLabel_example_matches_reference_bars_and_production_job(
        BarCodeType type, string data, string referenceRuns, string? referenceCommand)
    {
        if (referenceCommand != null)
        {
            using var xml = Template(type, data);
            string lines = Encoding.Latin1.GetString(new GoLabelDriver().Build(xml, new PrintValues()));
            Assert.Contains(referenceCommand + "\r\n", lines);
        }
        if (!OperatingSystem.IsWindows()) return;

        using (var bare = Template(type, data, e => e.SetAttributeValue("CaptionAlignment", "None")))
        {
            var png = Render(bare);
            using var image = new MemoryStream(png.Png);
            using var bitmap = new Bitmap(image);
            int row = type is BarCodeType.Planet or BarCodeType.PostNet ? bitmap.Height - 3 : bitmap.Height / 2;
            Assert.Equal(referenceRuns, Runs(bitmap, row));
        }
        foreach (var mode in referenceCommand == null ? new[] { 0, 1, 2 } : new[] { 1, 2 })
        {
            using var xml = Template(type, data, e =>
            {
                e.SetAttributeValue("bBuiltinFont", mode != 1);
                e.SetElementValue("GraphicMode", mode == 2 ? "true" : "false");
            });
            var png = Render(xml);
            AssertQMatchesImage(xml, png, 20, 30);
        }
    }

    [Theory]
    [InlineData(BarCodeType.EAN13Add5, "1234567890001234")]
    [InlineData(BarCodeType.UPCA, "123456789010")]
    [InlineData(BarCodeType.Code32, "026089010")]
    [InlineData(BarCodeType.PostNet, "12B34")]
    [InlineData(BarCodeType.FIM, "E")]
    [InlineData(BarCodeType.Pharmacode, "131071")]
    [InlineData(BarCodeType.GermanPost, "123")]
    [InlineData(BarCodeType.MSI1Mod1110, "6")] // GoLabel rejects a Mod 11 result of 10 in raster mode.
    [InlineData(BarCodeType.UCC128KMart, "01234567891234567A")]
    public void Invalid_data_never_produces_a_png_or_q(BarCodeType type, string data)
    {
        if (!OperatingSystem.IsWindows()) return;
        using var xml = Template(type, data, e => e.SetAttributeValue("bBuiltinFont", false));
        var template = EzpxReader.Load(xml);
        Assert.Null(LabelPreview.RenderShapePng(template.Label.Shapes.Single(), template.Setup.Dpi));
        xml.Position = 0;
        Assert.Throws<NotSupportedException>(() => new GoLabelDriver().Build(xml, new PrintValues()));
    }

    [Theory]
    [InlineData("Angle90", -1, 0)]
    [InlineData("Angle180", -1, -1)]
    [InlineData("Angle270", 0, -1)]
    public void Rotated_raster_uses_the_same_anchor_and_bitmap_on_canvas_and_in_q(string direction, int dx, int dy)
    {
        if (!OperatingSystem.IsWindows()) return;
        using var xml = Template(BarCodeType.EAN13Add5, "12345678900012345", e =>
        {
            e.SetAttributeValue("bBuiltinFont", false);
            e.SetAttributeValue("Direction", direction);
            e.SetAttributeValue("X", 500);
            e.SetAttributeValue("Y", 500);
        });
        var png = Render(xml);
        Assert.Equal(dx * png.Width, png.OffsetX);
        Assert.Equal(dy * png.Height, png.OffsetY);
        AssertQMatchesImage(xml, png, 500 + png.OffsetX, 500 + png.OffsetY);
    }

    [Theory]
    [InlineData(BarCodeType.EAN13, "123456789000", "BE,20,30,2,4,60,0G007,2,123456789000")]
    [InlineData(BarCodeType.Code39CheckDigit, "4321", "BA4,20,30,2,4,60,0C2,8,4321")]
    [InlineData(BarCodeType.Code128Subset, "4321", "BQ2,20,30,2,4,60,0,8,C4321")]
    [InlineData(BarCodeType.DUN14, "1234567890123", "BT2,20,30,2,4,60,0B10509,8,1234567890123")]
    [InlineData(BarCodeType.Code11, "123456", "B050,20,30,2,4,60,0,8,1,123456")]
    public void Native_extra_command_fields(BarCodeType type, string data, string expected)
    {
        using var xml = Template(type, data, e =>
        {
            e.SetAttributeValue("CaptionAlignment", "TopAndJustify");
            e.SetAttributeValue("Code128Subset", "C");
            e.SetAttributeValue("BearerBarStyle", 1);
            e.SetElementValue("CheckDigitType", "UCC_MOD_10");
            e.SetElementValue("CustomizeGuardBar", true);
            e.SetElementValue("GuardBarHeight", 7);
        });
        Assert.Contains(expected + "\r\n", Encoding.Latin1.GetString(new GoLabelDriver().Build(xml, new PrintValues())));
    }

    [Theory]
    [InlineData("Angle90", "BS1,-40,30,2,4,60,1,3,123456")]
    [InlineData("Angle180", "BS1,20,-30,2,4,60,2,3,123456")]
    [InlineData("Angle270", "BS1,80,30,2,4,60,3,3,123456")]
    public void Planet_uses_native_offset_in_each_rotated_command(string direction, string expected)
    {
        using var xml = Template(BarCodeType.Planet, "123456", e => e.SetAttributeValue("Direction", direction));
        Assert.Contains(expected + "\r\n", Encoding.Latin1.GetString(new GoLabelDriver().Build(xml, new PrintValues())));
    }

    [Theory]
    [InlineData(BarCodeType.EAN128, "4321", "BottomAndCenter", "BU,20,30,2,4,60,0R024020,3,4321")]
    [InlineData(BarCodeType.ISBT, "=W000007123456", "TopAndLeft", "BQI,20,30,2,4,60,0R024020,2,=W000007123456")]
    public void Builtin_font_measurements_match_native_command(BarCodeType type, string data, string caption, string expected)
    {
        if (!OperatingSystem.IsWindows()) return;
        using var xml = Template(type, data, e =>
        {
            e.SetAttributeValue("bSetBuiltinFontSize", true);
            e.SetAttributeValue("CaptionAlignment", caption);
        });
        Assert.Contains(expected + "\r\n", Encoding.Latin1.GetString(new GoLabelDriver().Build(xml, new PrintValues())));
    }

    [Fact]
    public void Unresolved_source_is_not_encoded_as_literal_bars_on_canvas()
    {
        if (!OperatingSystem.IsWindows()) return;
        using var xml = Template(BarCodeType.Code128Auto, "^F01");
        var template = EzpxReader.Load(xml);
        Assert.Null(LabelPreview.RenderShapePng(template.Label.Shapes.Single(), template.Setup.Dpi));
    }

    private static MemoryStream Template(BarCodeType type, string data, Action<XElement>? set = null)
    {
        var shape = EzpxShapeFactory.Create(EzpxShapeKind.BarCode, 20, 30, 1, 8);
        shape.SetAttributeValue("Symbology", type.ToString());
        shape.SetElementValue("DateFormat", "");
        shape.SetElementValue("Data", data);
        set?.Invoke(shape);
        var file = new XDocument(new XElement("PrintJob", new XElement("FormatVersion", "1"),
            new XElement("Setup", new XAttribute("LabelWidth", 160), new XAttribute("LabelLength", 160), new XElement("Dpi", 203)),
            new XElement("Label", new XElement("qlabel", shape))));
        return new MemoryStream(Encoding.UTF8.GetBytes(file.ToString()));
    }

    [SupportedOSPlatform("windows")]
    private static (byte[] Png, int Width, int Height, int OffsetX, int OffsetY) Render(Stream xml)
    {
        var template = EzpxReader.Load(xml);
        var p = LabelPreview.RenderShapePng(template.Label.Shapes.Single(), template.Setup.Dpi);
        Assert.NotNull(p);
        var image = p.Value;
        return (image.Png, image.WidthDots, image.HeightDots, (int)image.OffsetXDots, (int)image.OffsetYDots);
    }

    [SupportedOSPlatform("windows")]
    private static void AssertQMatchesImage(Stream xml, (byte[] Png, int Width, int Height, int OffsetX, int OffsetY) png, int x, int y)
    {
        xml.Position = 0;
        byte[] job = new GoLabelDriver().Build(xml, new PrintValues());
        int stride = (png.Width + 7) / 8;
        byte[] header = Encoding.ASCII.GetBytes($"\nQ{x},{y},{stride},{png.Height}\n");
        int i = job.AsSpan().IndexOf(header);
        Assert.True(i >= 0, "Production job did not contain the expected Q header.");
        int start = i + header.Length;
        Assert.Equal("\r\n", Encoding.ASCII.GetString(job, start + stride * png.Height, 2));
        using var image = new MemoryStream(png.Png);
        using var bitmap = new Bitmap(image);
        byte[] expected = new byte[stride * png.Height];
        for (int row = 0; row < png.Height; row++)
        {
            for (int col = 0; col < png.Width; col++)
            {
                var pixel = bitmap.GetPixel(col, row);
                if (pixel.A > 127 && pixel.G <= 192) expected[row * stride + col / 8] |= (byte)(128 >> col % 8);
            }
        }
        Assert.Equal(expected, job.AsSpan(start, expected.Length).ToArray());
    }

    [SupportedOSPlatform("windows")]
    private static string Runs(Bitmap bitmap, int row)
    {
        const string widths = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var bits = new string(Enumerable.Range(0, bitmap.Width).Select(x =>
        {
            var p = bitmap.GetPixel(x, row);
            return p.A > 127 && p.R < 128 ? '1' : '0';
        }).ToArray()).Trim('0');
        var result = new StringBuilder();
        for (int start = 0; start < bits.Length;)
        {
            int end = start + 1;
            while (end < bits.Length && bits[end] == bits[start]) end++;
            Assert.Equal(0, (end - start) % 2);
            result.Append(widths[(end - start) / 2]);
            start = end;
        }
        return result.ToString();
    }
}
