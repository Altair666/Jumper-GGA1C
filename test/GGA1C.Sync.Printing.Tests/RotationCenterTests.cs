using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public sealed class RotationCenterTests
{
    private static EzpxEditor Open(EzpxShapeKind kind, float x = 120, float y = 140, float dpi = 203f, string? data = null)
    {
        var el = EzpxShapeFactory.Create(kind, x, y, 1, dpi / 25.4f);
        if (data != null) el.SetElementValue("Data", data);
        var doc = new XDocument(new XElement("PrintJob",
            new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi.NamespaceName!),
            new XElement("FormatVersion", 1),
            new XElement("Label", new XElement("qlabel", el)),
            new XElement("Setup", new XAttribute("LabelWidth", 150), new XAttribute("LabelLength", 150),
                new XElement("Dpi", dpi))));
        using var ms = new MemoryStream();
        doc.Save(ms);
        ms.Position = 0;
        return EzpxEditor.Load(ms);
    }

    private static (float Cx, float Cy) VisualCenter(EzpxShape shape, EzpxTemplate template)
    {
        var png = LabelPreview.RenderShapePng(shape, template.Setup.Dpi, template).ShouldNotBeNull();
        return (shape.X + (float)png.OffsetXDots + png.WidthDots / 2f,
            shape.Y + (float)png.OffsetYDots + png.HeightDots / 2f);
    }

    [Fact]
    public void PrinterText_IsVectorOnCanvasAndRasterOnlyForDialogPreview()
    {
        if (!OperatingSystem.IsWindows()) return;
        var shape = Open(EzpxShapeKind.Text).Template.Label.Shapes.Single();
        LabelPreview.RenderShapePng(shape, 203f, resolvedData: "Проверка").ShouldBeNull();
        LabelPreview.RenderShapePng(shape, 203f, resolvedData: "Проверка", includePrinterText: true)
            .ShouldNotBeNull();
    }

    [Theory]
    [InlineData(EzpxShapeKind.BarCode)]
    [InlineData(EzpxShapeKind.QrCode)]
    [InlineData(EzpxShapeKind.WindowText)]
    public void RotationSnapshot_KeepsVisualCenterAcrossQuarterTurns(EzpxShapeKind kind)
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open(kind);
        var shape = editor.Template.Label.Shapes.Single();
        var (cx0, cy0) = VisualCenter(shape, editor.Template);

        foreach (int angle in new[] { 90, 180, 270, 0 })
        {
            var snap = RotationSnapshot.Capture(shape, editor.Template).ShouldNotBeNull();
            if (shape is EzpxBarCode bar)
            {
                var settings = EzpxBarcodeProperties.Read(bar) with { Rotation = angle };
                editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: settings)]);
            }
            else
            {
                editor.Apply([new EzpxShapeEdit(0, TextProperties: new Dictionary<string, string> { ["Direction"] = angle.ToString() })]);
            }
            snap.ApplyIfRotated(shape, editor.Template).ShouldBeTrue();

            var (cx, cy) = VisualCenter(shape, editor.Template);
            cx.ShouldBe(cx0, 1.5f);
            cy.ShouldBe(cy0, 1.5f);
        }
    }

    [Theory]
    [InlineData("Left", 0, 90)]
    [InlineData("Center", 90, 180)]
    [InlineData("Right", 180, 270)]
    [InlineData("Center", 270, 0)]
    public void RotationSnapshot_PrinterText_KeepsVisualFrameCenter(string align, int fromAngle, int toAngle)
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open(EzpxShapeKind.Text, 300f, 300f, 300f, "Первая строка\nВторая строка");
        var shape = editor.Template.Label.Shapes.Single();
        shape.Element!.SetAttributeValue("TextAlign", align);
        shape.Element.SetAttributeValue("Direction", "Angle" + fromAngle);
        var text = (EzpxText)shape;
        text.TextAlign = Enum.Parse<TextAlignment>(align);
        text.Direction = Enum.Parse<Orientation>("Angle" + fromAngle);
        GGA1C.Sync.Printing.GoLabel.Fonts.TextCanvasLayout.SyncBoundRect(text, editor.Template.Setup.Dpi);
        var snap = RotationSnapshot.Capture(shape, editor.Template).ShouldNotBeNull();

        editor.Apply([new EzpxShapeEdit(0, TextProperties: new Dictionary<string, string> { ["Direction"] = toAngle.ToString(System.Globalization.CultureInfo.InvariantCulture) })]);
        snap.ApplyIfRotated(shape, editor.Template).ShouldBeTrue();

        var after = text.BoundRect;
        (after.X + after.Width / 2f).ShouldBe(snap.Left + snap.Width / 2f, 0.05f);
        (after.Y + after.Height / 2f).ShouldBe(snap.Top + snap.Height / 2f, 0.05f);
        shape.Element.Attribute("AlignPointX")!.Value.ShouldBe(shape.X.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
        shape.Element.Attribute("AlignPointY")!.Value.ShouldBe(shape.Y.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
    }

    [Fact]
    public void RotationSnapshot_PreviewThenSaveWithAnchor_DoesNotShiftTwice()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open(EzpxShapeKind.QrCode, 200f, 200f);
        var shape = editor.Template.Label.Shapes.Single();

        var snap1 = RotationSnapshot.Capture(shape, editor.Template).ShouldNotBeNull();
        editor.Apply([new EzpxShapeEdit(0, TextProperties: new Dictionary<string, string> { ["Direction"] = "90" })]);
        snap1.ApplyIfRotated(shape, editor.Template).ShouldBeTrue();
        float previewX = shape.X, previewY = shape.Y;

        // На диске по-прежнему исходный файл (0°); клиент при «Сохранить» шлёт новые X/Y вместе с Direction.
        var fresh = Open(EzpxShapeKind.QrCode, 200f, 200f);
        var freshShape = fresh.Template.Label.Shapes.Single();
        var snap2 = RotationSnapshot.Capture(freshShape, fresh.Template).ShouldNotBeNull();
        fresh.Apply([new EzpxShapeEdit(0, X: previewX, Y: previewY,
            TextProperties: new Dictionary<string, string> { ["Direction"] = "90" })]);
        fresh.HasXmlChanges.ShouldBeTrue();
        snap2.ApplyIfRotated(freshShape, fresh.Template).ShouldBeFalse();
        freshShape.X.ShouldBe(previewX, 0.05f);
        freshShape.Y.ShouldBe(previewY, 0.05f);
    }

    [Fact]
    public void RotationSnapshot_BufferVariableBarcode_UsesSamePreviewRecordAsCanvas()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Open(EzpxShapeKind.BarCode, 120f, 140f, 300f);
        var shape = (EzpxBarCode)editor.Template.Label.Shapes.Single();
        BarcodeDataParts.WriteXml(shape, [new BarcodeDataPart(1, "555"), new BarcodeDataPart(5, "^F00")], "555^F00", null, null, false);
        string?[] record = ["12345"];
        LabelPreview.RenderShapePng(shape, 300f, editor.Template).ShouldBeNull();
        LabelPreview.RenderShapePng(shape, 300f, editor.Template, record).ShouldNotBeNull();

        var bar = shape;
        (float Cx, float Cy) Center()
        {
            var png = LabelPreview.RenderShapePng(shape, 300f, editor.Template, record)!.Value;
            return (shape.X + (float)png.OffsetXDots + png.WidthDots / 2f,
                    shape.Y + (float)png.OffsetYDots + png.HeightDots / 2f);
        }
        var (cx0, cy0) = Center();

        foreach (int angle in new[] { 90, 180, 270, 0 })
        {
            var snap = RotationSnapshot.Capture(shape, editor.Template, record).ShouldNotBeNull();
            editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: EzpxBarcodeProperties.Read(bar) with { Rotation = angle })]);
            snap.ApplyIfRotated(shape, editor.Template, record).ShouldBeTrue();
            var (cx, cy) = Center();
            cx.ShouldBe(cx0, 1.5f);
            cy.ShouldBe(cy0, 1.5f);
        }
    }
}
