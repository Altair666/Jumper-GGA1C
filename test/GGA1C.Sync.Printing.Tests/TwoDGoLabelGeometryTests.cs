// 1.0.43: сверка размеров и геометрии 2D-штрихкодов с параметрами GoLabel2 (InitializeBarcodeGraphics).
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public class TwoDGoLabelGeometryTests
{
    [Fact]
    public void Pdf417RowHeightEqualsHeightTimesNarrowWidthLikeGoLabel()
    {
        if (!OperatingSystem.IsWindows()) return;
        // GoLabel Pdf417: BarWidth = Width/dpi, BarRatio = Height (EZPL) -> строка высотой Height*Width точек.
        // У нас раньше каждая строка рисовалась высотой Height точек (12 вместо 24 точек на t9).
        TwoDBarcode.NaturalDotSize("Pdf417", "1234", MakeEl("Pdf417", "Width=\"2\" Height=\"4\" Rows=\"3\" Columns=\"3\" ErrorCorrectionLevel=\"1\"", "1234"), 203)
            .ShouldBe((240, 24));
        TwoDBarcode.NaturalDotSize("Pdf417", "1234", MakeEl("Pdf417", "Width=\"3\" Height=\"6\" Rows=\"3\" Columns=\"3\" ErrorCorrectionLevel=\"1\"", "1234"), 203)
            .ShouldBe((360, 54));
    }

    [Fact]
    public void MicroPdf417RowHeightStaysHeightDots()
    {
        if (!OperatingSystem.IsWindows()) return;
        // MicroPdf417: BarRatio = Height/Width -> высота строки Height точек (20 строк * 4 = 80, как на t9 #4).
        TwoDBarcode.NaturalDotSize("MicroPdf417", "1234", MakeEl("MicroPdf417", "Width=\"2\" Height=\"4\" Mode=\"3\"", "1234"), 203)
            .ShouldBe((76, 80));
    }

    [Fact]
    public void Gs1DataBarScreenBarHeightUsesNarrowMultiplierAndSegmentsPerRowWorks()
    {
        if (!OperatingSystem.IsWindows()) return;
        // GoLabel GS1DataBar: BarHeight = Narrow * 33 (для Omnidir) = 66 точек при Narrow=2, XML Height идёт только в EZPL B5.
        TwoDBarcode.NaturalDotSize("GS1DataBar", "0061414199999", MakeEl("GS1DataBar", "CaptionAlignment=\"None\" Symbology=\"GS1Omnidir\" Narrow=\"2\" Height=\"24\"", "0061414199999"), 203)
            .ShouldBe((190, 66));
        TwoDBarcode.NaturalDotSize("GS1DataBar", "0061414199999", MakeEl("GS1DataBar", "CaptionAlignment=\"None\" Symbology=\"GS1Omnidir\" Narrow=\"2\" Height=\"48\"", "0061414199999"), 203)
            .ShouldBe((190, 66));

        // SegmentsPerRow раньше вообще не передавался в движок — экран не реагировал на настройку «Сег. На строку».
        var seg2 = TwoDBarcode.NaturalDotSize("GS1DataBar", "0061414199999&G",
            MakeEl("GS1DataBar", "CaptionAlignment=\"None\" Symbology=\"GS1ExpandedStacked\" Narrow=\"2\" SegmentsPerRow=\"2\"", "0061414199999&G"), 203).ShouldNotBeNull();
        var seg6 = TwoDBarcode.NaturalDotSize("GS1DataBar", "0061414199999&G",
            MakeEl("GS1DataBar", "CaptionAlignment=\"None\" Symbology=\"GS1ExpandedStacked\" Narrow=\"2\" SegmentsPerRow=\"6\"", "0061414199999&G"), 203).ShouldNotBeNull();
        seg2.Width.ShouldBe(106);
        seg6.Width.ShouldBe(298);
    }

    [Fact]
    public void Gs1CompositePreviewIsNotVerticallySquashedToBarHeight()
    {
        if (!OperatingSystem.IsWindows()) return;
        // Компонент CC + разделитель + линейный символ при Narrow=2 и Omnidirectional CCA = 200x86 точек (раньше сжимался в 200x66).
        TwoDBarcode.NaturalDotSize("GS1Composite", "0061414199999|12",
            MakeEl("GS1Composite", "CaptionAlignment=\"None\" Symbology=\"GS1Omnidirectional\" Narrow=\"2\" Height=\"0\"", "0061414199999|12"), 203)
            .ShouldBe((200, 86));
    }

    [Fact]
    public void DotCodeCircleUsesFullModuleCellAndVectorPathCoversPng()
    {
        if (!OperatingSystem.IsWindows()) return;
        var (_, circleShape) = LoadShape("DotCode", "ModuleShape=\"Circle\" Multiple=\"12\"", "1234");
        var (_, squareShape) = LoadShape("DotCode", "ModuleShape=\"Square\" Multiple=\"12\"", "1234");
        var circlePng = LabelPreview.RenderShapePng(circleShape, 203f)!.Value.Png;
        var squarePng = LabelPreview.RenderShapePng(squareShape, 203f)!.Value.Png;

        using var cb = new Bitmap(new MemoryStream(circlePng));
        using var sb = new Bitmap(new MemoryStream(squarePng));
        long cDark = CountDark(cb), sDark = CountDark(sb);
        // Полный круг в ячейке модуля даёт площадь ~ pi/4 от квадрата (0.785), а сжатый 0.84 круг давал ~0.553.
        ((double)cDark / sDark).ShouldBeInRange(0.74, 0.83);

        AssertExactCover(cb, VectorPathTrace.FromPng(circlePng));
        var (_, pdfShape) = LoadShape("Pdf417", "Width=\"2\" Height=\"4\" Rows=\"3\" Columns=\"3\" ErrorCorrectionLevel=\"1\"", "1234");
        var pdfPng = LabelPreview.RenderShapePng(pdfShape, 203f)!.Value;
        using var pb = new Bitmap(new MemoryStream(pdfPng.Png));
        pb.Width.ShouldBe(240);
        pb.Height.ShouldBe(24);
        AssertExactCover(pb, VectorPathTrace.FromPng(pdfPng.Png));
    }

    private static System.Xml.Linq.XElement MakeEl(string typeName, string attrs, string data) =>
        System.Xml.Linq.XElement.Parse($"<GraphicShape {attrs}><Data>{System.Security.SecurityElement.Escape(data)}</Data></GraphicShape>");

    private static long CountDark(Bitmap bmp)
    {
        long n = 0;
        for (int y = 0; y < bmp.Height; y++)
            for (int x = 0; x < bmp.Width; x++)
                if (DarkPixel(bmp.GetPixel(x, y))) n++;
        return n;
    }

    private static bool DarkPixel(Color c)
    {
        long lum = (long)c.R * 299 + (long)c.G * 587 + (long)c.B * 114;
        return lum * c.A + 255000L * (255 - c.A) < 128000L * 255L;
    }

    private static void AssertExactCover(Bitmap bmp, string? d)
    {
        d.ShouldNotBeNull();
        var cover = new int[bmp.Width, bmp.Height];
        foreach (Match m in Regex.Matches(d!, @"M(-?\d+) (-?\d+)h(-?\d+)v(-?\d+)h-\d+z"))
        {
            int rx = int.Parse(m.Groups[1].Value), ry = int.Parse(m.Groups[2].Value);
            int rw = int.Parse(m.Groups[3].Value), rh = int.Parse(m.Groups[4].Value);
            for (int y = ry; y < ry + rh; y++)
                for (int x = rx; x < rx + rw; x++)
                    cover[x, y]++;
        }
        for (int y = 0; y < bmp.Height; y++)
            for (int x = 0; x < bmp.Width; x++)
                cover[x, y].ShouldBe(DarkPixel(bmp.GetPixel(x, y)) ? 1 : 0, $"pixel ({x},{y})");
    }

    private static (EzpxTemplate Template, EzpxShape Shape) LoadShape(string type, string extraAttrs, string data)
    {
        string xml = $"""
            <PrintJob xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
              <FormatVersion>1</FormatVersion>
              <Label><qlabel>
                <GraphicShape xsi:type="{type}" X="20" Y="20" Direction="Angle0" {extraAttrs}>
                  <BoundRect><X>20</X><Y>20</Y><Width>100</Width><Height>100</Height></BoundRect>
                  <Data>{data}</Data>
                </GraphicShape>
              </qlabel></Label>
              <Setup LabelWidth="400" LabelLength="300"><Dpi>203</Dpi></Setup>
            </PrintJob>
            """;
        var template = EzpxReader.Load(new MemoryStream(Encoding.UTF8.GetBytes(xml)));
        return (template, template.Label.Shapes[0]);
    }
}
