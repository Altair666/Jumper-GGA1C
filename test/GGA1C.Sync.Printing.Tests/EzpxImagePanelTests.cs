using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

[SupportedOSPlatform("windows")]
public sealed class EzpxImagePanelTests
{
    private static EzpxEditor Open(string imageXml) => EzpxEditor.Load(new MemoryStream(Encoding.UTF8.GetBytes($"""
        <PrintJob xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
        <FormatVersion>1</FormatVersion><PrinterLanguage>EZPL</PrinterLanguage>
        <Label><qlabel>{imageXml}</qlabel></Label><Setup LabelWidth="50" LabelLength="30" Dpi="203" />
        </PrintJob>
        """)));

    private static string SourceImage()
    {
        using var bitmap = new Bitmap(32, 24);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.White);
            g.FillRectangle(Brushes.Black, 2, 2, 12, 8);
            g.FillRectangle(Brushes.Gray, 17, 7, 12, 14);
        }
        using var output = new MemoryStream();
        bitmap.Save(output, ImageFormat.Png);
        return Convert.ToBase64String(output.ToArray());
    }

    [Fact]
    public void ReadAndNoOpPreserveNativeAliasesAndAbsentFields()
    {
        var editor = Open("""
            <GraphicShape xsi:type="Image" FixedRatio="1"><Name>Image</Name>
                <RotationFlip>RotateNoneFlipY</RotationFlip><Angle>023.00</Angle><Binverse>0</Binverse>
            </GraphicShape>
            """);
        var shape = editor.Template.Label.Shapes.Single();
        var fields = EzpxImageProperties.Read(shape);
        fields["FixedRatio"].ShouldBe("true");
        fields["RotationFlip"].ShouldBe("Rotate180FlipX");
        fields["Angle"].ShouldBe("23");
        fields["DitherType"].ShouldBe("Default");
        editor.Apply([new EzpxShapeEdit(0, ImageProperties: fields)]);
        editor.HasXmlChanges.ShouldBeFalse();
    }

    [Fact]
    public void RoundTripChangesOnlySpecifiedImageFields()
    {
        var image = SourceImage();
        var editor = Open($"""
            <GraphicShape xsi:type="Image" X="17.25" Y="4" FixedRatio="1">
                <Name>Image</Name><FileName>original.png</FileName><BitmapCmd>{image}</BitmapCmd>
                <BoundRect><X>17.25</X><Y>4</Y><Width>32</Width><Height>24</Height></BoundRect>
                <RotationFlip>RotateNoneFlipX</RotationFlip><Angle>0.0</Angle><Binverse>false</Binverse>
            </GraphicShape>
            """);
        var before = new XElement(editor.Template.Label.Shapes.Single().Element!);
        var patch = new Dictionary<string, string>
        {
            ["FixedRatio"] = "false", ["RotationFlip"] = "Rotate180FlipX", ["Angle"] = "130",
            ["Binverse"] = "true", ["DitherType"] = "Clustered",
        };
        editor.Apply([new EzpxShapeEdit(0, ImageProperties: patch)]);
        using var stream = new MemoryStream();
        editor.Save(stream);
        stream.Position = 0;
        var reopened = EzpxEditor.Load(stream).Template.Label.Shapes.Single();
        before.SetAttributeValue("FixedRatio", "false");
        foreach (var (key, value) in patch.Where(p => p.Key != "FixedRatio")) before.SetElementValue(key, value);
        XNode.DeepEquals(before, reopened.Element).ShouldBeTrue();
        EzpxImageProperties.Read(reopened).ShouldBe(patch, ignoreOrder: true);
        LabelPreview.RenderShapePng(reopened, 203).ShouldNotBeNull();
    }

    [Theory]
    [InlineData("Angle", "360")]
    [InlineData("Angle", "-1")]
    [InlineData("Angle", "22.5")]
    [InlineData("DitherType", "Custom")]
    [InlineData("RotationFlip", "Rotate90FlipNone")]
    [InlineData("FixedRatio", "1")]
    [InlineData("LoadToDevice", "true")]
    public void RejectsUnsupportedDraftValuesWithoutXmlChanges(string field, string value)
    {
        var editor = Open("""<GraphicShape xsi:type="Image"><BitmapCmd>AA==</BitmapCmd></GraphicShape>""");
        Should.Throw<InvalidOperationException>(() => editor.Apply([
            new EzpxShapeEdit(0, ImageProperties: new Dictionary<string, string> { ["Binverse"] = "true", [field] = value })
        ]));
        editor.HasXmlChanges.ShouldBeFalse();
    }

    [Fact]
    public void DeviceImageCanOpenButCannotChangeImageOptionsOrDimensions()
    {
        var editor = Open("""
            <GraphicShape xsi:type="Image"><LoadToDevice>1</LoadToDevice><FileName>DeviceImage</FileName></GraphicShape>
            """);
        var shape = editor.Template.Label.Shapes.Single();
        EzpxImageProperties.IsDeviceImage(shape).ShouldBeTrue();
        LabelPreview.RenderShapePng(shape, 203).ShouldBeNull();
        Should.Throw<InvalidOperationException>(() => editor.Apply([new EzpxShapeEdit(0, Width: 55)]));
        Should.Throw<InvalidOperationException>(() => editor.Apply([
            new EzpxShapeEdit(0, ImageProperties: new Dictionary<string, string> { ["Binverse"] = "true" })
        ]));
        editor.HasXmlChanges.ShouldBeFalse();
    }

    [Theory]
    [InlineData("Default", "......../......../......../........")]
    [InlineData("Clustered", ".##....#/###...##/###...##/....##..")]
    [InlineData("Dispersed", ".#.#.#.#/..#...#./.#.#.#.#/#.#.#.#.")]
    [InlineData("Diffusion", ".#.#.#.#/#.#.#.#./.#.#.#.#/#.#.#.#.")]
    public void HalftoneRowsMatchNativeSdk(string mode, string expected)
    {
        using var bitmap = new Bitmap(8, 4, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(bitmap)) g.Clear(Color.FromArgb(128, 128, 128));
        ImageHalftones.Apply(bitmap, mode);
        var rows = Enumerable.Range(0, bitmap.Height).Select(y => new string(
            Enumerable.Range(0, bitmap.Width).Select(x => bitmap.GetPixel(x, y).R == 0 ? '#' : '.').ToArray()));
        string.Join('/', rows).ShouldBe(expected);
    }

    [Theory]
    [InlineData(0, 32, 24)]
    [InlineData(30, 40, 37)]
    [InlineData(90, 24, 32)]
    [InlineData(130, 39, 40)]
    [InlineData(180, 32, 24)]
    [InlineData(220, 40, 39)]
    [InlineData(270, 24, 32)]
    [InlineData(320, 40, 39)]
    [InlineData(359, 33, 25)]
    public void FitRotationMatchesNativeBitmapSize(int angle, int width, int height) =>
        EzpxImageProperties.BoundsAfterRotation(32, 24, 64, 48, 0, angle).ShouldBe((2f * width, 2f * height));

    [Theory]
    [InlineData(0, 0, "Default")]
    [InlineData(-3, -4, "Clustered")]
    [InlineData(-11, 0, "Dispersed")]
    [InlineData(6, -7, "Diffusion")]
    [InlineData(-48, 0, "Diffusion")]
    public void GdiAndEzplUseTheSameImagePixelsAsPreview(int x, int y, string mode)
    {
        var editor = Open($"""
            <GraphicShape xsi:type="Image" X="{x}" Y="{y}"><BitmapCmd>{SourceImage()}</BitmapCmd>
                <BoundRect><X>{x}</X><Y>{y}</Y><Width>48</Width><Height>40</Height></BoundRect>
                <Angle>37</Angle><RotationFlip>Rotate180FlipX</RotationFlip><Binverse>true</Binverse>
                <DitherType>{mode}</DitherType>
            </GraphicShape>
            """);
        var png = LabelPreview.RenderShapePng(editor.Template.Label.Shapes.Single(), 203)!.Value;
        using var bitmapSource = new MemoryStream(png.Png);
        using var bitmap = new Bitmap(bitmapSource);
        using var xml = new MemoryStream();
        editor.Save(xml);
        xml.Position = 0;
        // Только байты в памяти: соединения с принтером нет.
        byte[] job = new GoLabelDriver(new GdiRasterRenderer()).Build(xml, new PrintValues { SerialDefaultsFromTemplate = true });
        if (x == -bitmap.Width)
        {
            Encoding.Latin1.GetString(job).ShouldNotContain("Q0,0,");
            return;
        }
        int skipX = Math.Max(0, -x), skipY = Math.Max(0, -y);
        int stride = (bitmap.Width - skipX + 7) / 8;
        var header = Encoding.ASCII.GetBytes($"Q{Math.Max(0, x)},{Math.Max(0, y)},{stride},{bitmap.Height - skipY}\n");
        int found = job.AsSpan().IndexOf(header);
        found.ShouldBeGreaterThanOrEqualTo(0);
        int offset = found + header.Length;
        for (int row = skipY; row < bitmap.Height; row++)
        for (int col = skipX; col < bitmap.Width; col++)
        {
            int bit = (job[offset + (row - skipY) * stride + (col - skipX) / 8] >> (7 - (col - skipX) % 8)) & 1;
            bit.ShouldBe(bitmap.GetPixel(col, row).A == 0 ? 0 : 1);
        }
    }

    [Theory]
    [InlineData(false, 18, 8)]
    [InlineData(true, 5, 8)]
    public void RotateThenReflectThenInvertAndScale(bool mirror, int darkX, int darkY)
    {
        var editor = Open($"""
            <GraphicShape xsi:type="Image"><BitmapCmd>{SourceImage()}</BitmapCmd>
                <BoundRect><X>0</X><Y>0</Y><Width>48</Width><Height>64</Height></BoundRect>
                <Angle>90</Angle><RotationFlip>{(mirror ? "RotateNoneFlipX" : "RotateNoneFlipNone")}</RotationFlip>
                <Binverse>true</Binverse>
            </GraphicShape>
            """);
        var preview = LabelPreview.RenderShapePng(editor.Template.Label.Shapes.Single(), 203)!.Value;
        using var stream = new MemoryStream(preview.Png);
        using var bitmap = new Bitmap(stream);
        bitmap.Size.ShouldBe(new Size(48, 64));
        bitmap.GetPixel(darkX * 2, darkY * 2).A.ShouldBe((byte)0);
        bitmap.GetPixel((23 - darkX) * 2, darkY * 2).A.ShouldBe((byte)255);
    }
}
