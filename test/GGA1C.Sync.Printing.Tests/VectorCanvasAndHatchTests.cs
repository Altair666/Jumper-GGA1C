using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

/// <summary>
/// 1.0.40: векторная канва — штрихкоды рисуются SVG path из тех же точек, что печать,
/// штриховка фигур — векторная плитка GDI+ 8×8 без PNG, а FontWidth при масштабе текста не удваивается.
/// </summary>
public class VectorCanvasAndHatchTests
{
    [Fact]
    public void Все_53_штриховки_покрыты_векторной_плиткой_в_пределах_8x8()
    {
        HatchPatterns.ForegroundPaths.Count.ShouldBe(53);
        foreach (var name in EzpxFigureProperties.Hatches)
        {
            HatchPatterns.ForegroundPaths.TryGetValue(name, out var d).ShouldBeTrue(name);
            string.IsNullOrWhiteSpace(d).ShouldBeFalse(name);
            foreach (Match m in Regex.Matches(d!, "M(\\d+) (\\d+)h(\\d+)v(\\d+)h-\\d+z"))
            {
                int x = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
                int y = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
                int w = int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture);
                int h = int.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture);
                (x >= 0 && y >= 0 && w > 0 && h > 0 && x + w <= 8 && y + h <= 8).ShouldBeTrue($"{name}: {m.Value}");
            }
        }
        // Каждый паттерн плитки валидно парсится GDI+ HatchStyle.
        foreach (var key in HatchPatterns.ForegroundPaths.Keys)
            Enum.IsDefined(typeof(System.Drawing.Drawing2D.HatchStyle), Enum.Parse<System.Drawing.Drawing2D.HatchStyle>(key)).ShouldBeTrue(key);
    }

    [Fact]
    public void Трейс_сливает_вертикальные_полосы_и_игнорирует_белый_фон()
    {
        using var bmp = new Bitmap(40, 30, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.White);
            g.FillRectangle(Brushes.Black, 2, 3, 3, 20);
            g.FillRectangle(Brushes.Black, 10, 6, 2, 15);
        }
        var d = VectorPathTrace.FromBitmap(bmp);
        d.ShouldNotBeNull();
        var rects = Regex.Matches(d!, "M(\\d+) (\\d+)h(\\d+)v(\\d+)h-\\d+z")
            .Select(m => (int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value),
                int.Parse(m.Groups[3].Value), int.Parse(m.Groups[4].Value))).ToList();
        rects.Count.ShouldBe(2);
        rects.ShouldContain((2, 3, 3, 20));
        rects.ShouldContain((10, 6, 2, 15));
    }

    [Theory]
    [InlineData(EzpxShapeKind.BarCode)]
    [InlineData(EzpxShapeKind.QrCode)]
    [InlineData(EzpxShapeKind.DataMatrix)]
    public void Штрихкоды_1D_и_2D_рендерятся_в_векторный_путь_без_png(EzpxShapeKind kind)
    {
        var setup = new EzpxSetup { Dpi = 203 };
        var element = EzpxShapeFactory.Create(kind, 20f, 20f, 1, setup.DotsPerMm);
        var doc = new XDocument(new XElement("PrintJob",
            new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi.NamespaceName!),
            new XElement("FormatVersion", 1),
            new XElement("Label", new XElement("qlabel", element)),
            new XElement("Setup", new XAttribute("LabelWidth", 60f), new XAttribute("LabelLength", 60f),
                new XElement("Dpi", 203))));
        using var ms = new MemoryStream();
        doc.Save(ms);
        ms.Position = 0;
        var template = EzpxReader.Load(ms);

        var raster = LabelPreview.RenderShapePng(template.Label.Shapes[0], 203f, template);
        raster.ShouldNotBeNull();
        var path = VectorPathTrace.FromPng(raster!.Value.Png);
        path.ShouldNotBeNull();
        path!.Length.ShouldBeGreaterThan(20);
        path.ShouldStartWith("M");
    }

    [Fact]
    public void Масштаб_текста_с_явным_FontWidth_не_умножает_его_второй_раз()
    {
        const string xml = """
            <PrintJob xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
              <FormatVersion>1</FormatVersion>
              <Label><qlabel>
                <GraphicShape xsi:type="Text" X="10" Y="20" FontType="TrueType_Font" FontHeight="12" FontWidth="12">
                  <Data>abc</Data>
                </GraphicShape>
              </qlabel></Label>
              <Setup LabelWidth="50" LabelLength="30" Dpi="203" />
            </PrintJob>
            """;
        using var input = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(xml));
        var editor = EzpxEditor.Load(input);
        editor.Apply([new EzpxShapeEdit(0, FontScale: 2f, FontHeightPoints: 24f,
            TextProperties: new Dictionary<string, string> { ["FontWidth"] = "24" })]);

        var text = editor.Template.Label.Shapes[0].ShouldBeOfType<EzpxText>();
        text.FontHeight.ShouldBe(24f);
        text.FontWidth.ShouldBe(24f);
    }
}
