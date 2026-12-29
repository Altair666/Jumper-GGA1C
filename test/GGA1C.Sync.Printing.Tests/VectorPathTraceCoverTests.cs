using System.Drawing;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

/// <summary>
/// 1.0.42: &lt;path data-barcode-vector&gt; на канве обязан совпадать по пикселям с PNG того же рендера,
/// что показан в диалоге настроек и печатается растром. Раньше VectorPathTrace хранил активные отрезки
/// только по ключу y0 и проверял ContainsKey — сужение широкой полосы до короткой с тем же y0 стирало
/// длинный прямоугольник из пути (у QR терялись стороны finder-паттернов и модули, до 67 из 441).
/// </summary>
public class VectorPathTraceCoverTests
{
    private static bool DarkPixel(Color c)
    {
        long lum = (long)c.R * 299 + (long)c.G * 587 + (long)c.B * 114;
        return lum * c.A + 255000L * (255 - c.A) < 128000L * 255L;
    }

    private static int[,] RasterizePath(string? d, int width, int height)
    {
        d.ShouldNotBeNull();
        var cover = new int[width, height];
        foreach (Match m in Regex.Matches(d!, @"M(-?\d+) (-?\d+)h(-?\d+)v(-?\d+)h-\d+z"))
        {
            int rx = int.Parse(m.Groups[1].Value), ry = int.Parse(m.Groups[2].Value);
            int rw = int.Parse(m.Groups[3].Value), rh = int.Parse(m.Groups[4].Value);
            rw.ShouldBeGreaterThan(0);
            rh.ShouldBeGreaterThan(0);
            for (int y = ry; y < ry + rh; y++)
            {
                y.ShouldBeInRange(0, height - 1);
                for (int x = rx; x < rx + rw; x++)
                {
                    x.ShouldBeInRange(0, width - 1);
                    cover[x, y]++;
                }
            }
        }
        return cover;
    }

    private static void AssertExactCover(Bitmap bmp, string? path)
    {
        int w = bmp.Width, h = bmp.Height;
        var cover = RasterizePath(path, w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                cover[x, y].ShouldBe(DarkPixel(bmp.GetPixel(x, y)) ? 1 : 0, $"pixel ({x},{y})");
    }

    [Fact]
    public void Трейс_не_теряет_широкий_отрезок_при_сужении_с_тем_же_y0()
    {
        using var bmp = new Bitmap(30, 35, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.White);
            // Верхняя перемычка 20×5 и левая грань 5×35 — у них одинаковый y0=0, как у finder-квадрата QR.
            g.FillRectangle(Brushes.Black, 0, 0, 20, 5);
            g.FillRectangle(Brushes.Black, 0, 0, 5, 35);
            // Правый нижний модуль с тем же y0 пересечения, но другим концом — контроль разделения.
            g.FillRectangle(Brushes.Black, 10, 15, 15, 5);
        }
        AssertExactCover(bmp, VectorPathTrace.FromBitmap(bmp));
    }

    [Fact]
    public void Трейс_QR_совпадает_с_PNG_по_всем_пикселям_и_модулям()
    {
        var (template, shape) = LoadShape("QRCode", "Multiple=\"5\" ErrorCorrectionLevel=\"77\" QrcodeVersion=\"0\" Mask=\"8\" Mode=\"Auto\" Type=\"1\"", "1234");
        var r = LabelPreview.RenderShapePng(shape, 203f, template);
        r.ShouldNotBeNull();
        using var bmp = new Bitmap(new MemoryStream(r!.Value.Png));
        bmp.Width.ShouldBe(105);
        bmp.Height.ShouldBe(105);
        var path = VectorPathTrace.FromPng(r.Value.Png);
        AssertExactCover(bmp, path);
    }

    [Fact]
    public void Трейс_линейного_штрихкода_с_подписью_совпадает_с_PNG_по_пикселям()
    {
        var (template, shape) = LoadShape("BarCode", "Symbology=\"Code128Auto\"", "0123456789");
        var r = LabelPreview.RenderShapePng(shape, 203f, template);
        r.ShouldNotBeNull();
        using var bmp = new Bitmap(new MemoryStream(r!.Value.Png));
        AssertExactCover(bmp, VectorPathTrace.FromPng(r.Value.Png));
    }

    private static (GGA1C.Sync.Printing.GoLabel.Ezpx.EzpxTemplate Template, GGA1C.Sync.Printing.GoLabel.Ezpx.EzpxShape Shape) LoadShape(string type, string extraAttrs, string data)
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
        var template = EzpxReader.Load(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(xml)));
        return (template, template.Label.Shapes[0]);
    }
}
