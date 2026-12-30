using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

public sealed class BarcodeDialogPreviewScaleTests
{
    private static EzpxBarCode Barcode(string data = "12345678")
    {
        var shape = EzpxShapeFactory.Create(EzpxShapeKind.BarCode, 20, 30, 1, 8);
        shape.SetAttributeValue("Data", data);
        var doc = new XDocument(new XElement("PrintJob", new XElement("FormatVersion", "1"),
            new XElement("Setup", new XAttribute("Dpi", 203)), new XElement("Label", new XElement("qlabel", shape))));
        return Assert.IsType<EzpxBarCode>(Assert.Single(EzpxEditor.Load(new MemoryStream(Encoding.UTF8.GetBytes(doc.ToString()))).Template.Label.Shapes));
    }

    [Fact]
    public void Default_render_shape_png_is_unchanged_by_new_optional_parameters()
    {
        if (!OperatingSystem.IsWindows()) return;
        var barcode = Barcode();
        var before = LabelPreview.RenderShapePng(barcode, 203f)!.Value;
        var explicitDefault = LabelPreview.RenderShapePng(barcode, 203f,
            barcodeRenderScale: 1f, transparentWhite: true)!.Value;
        Assert.Equal(before.Png, explicitDefault.Png);
        Assert.Equal(before.WidthDots, explicitDefault.WidthDots);
        Assert.Equal(before.HeightDots, explicitDefault.HeightDots);
    }

    [Fact]
    public void Dialog_supersampled_preview_is_larger_opaque_and_whole_pixel()
    {
        if (!OperatingSystem.IsWindows()) return;
        var barcode = Barcode();
        var standard = LabelPreview.RenderShapePng(barcode, 203f)!.Value;
        var hi = LabelPreview.RenderShapePng(barcode, 203f, barcodeRenderScale: -1f, transparentWhite: false)!.Value;
        using var normalBmp = new Bitmap(new MemoryStream(standard.Png));
        using var hiBmp = new Bitmap(new MemoryStream(hi.Png));
        Assert.True(hiBmp.Width >= normalBmp.Width * 3, $"expected at least 3x width, got {hiBmp.Width} vs {normalBmp.Width}");
        Assert.True(hiBmp.Height >= normalBmp.Height * 3, $"expected at least 3x height, got {hiBmp.Height} vs {normalBmp.Height}");
        // Белый фон остаётся непрозрачным (без MakeTransparent), чтобы браузерное уменьшение не давало ореола.
        Assert.Equal(255, hiBmp.GetPixel(0, 0).A);
        Assert.Equal(255, hiBmp.GetPixel(hiBmp.Width - 1, 0).A);
        using var ms = new MemoryStream();
        hiBmp.Save(ms, ImageFormat.Png);
        Assert.True(ms.Length > 0);
    }
}
