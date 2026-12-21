using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

/// <summary>П17.10, этап «текст»: точечные правки текстовых полей в EZPX.</summary>
public sealed class EzpxTextPropertiesTests
{
    private static EzpxShape Shape(EzpxShapeKind kind)
    {
        var doc = new XDocument(new XElement("PrintJob",
            new XElement("FormatVersion", "1"),
            new XElement("Setup", new XAttribute("Dpi", "300")),
            new XElement("Label", new XElement("qlabel", Factoried(kind)))));
        var editor = EzpxEditor.Load(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(doc.ToString())));
        return editor.Template.Label.Shapes.Single();
    }

    private static XElement Factoried(EzpxShapeKind kind) => kind switch
    {
        EzpxShapeKind.Text => EzpxShapeFactory.Create(kind, 100, 100, 1, 12),
        EzpxShapeKind.WindowText => EzpxShapeFactory.Create(kind, 100, 100, 1, 12),
        EzpxShapeKind.Line => EzpxShapeFactory.Create(kind, 100, 100, 1, 12),
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    [Fact]
    public void Direction_writes_the_attribute_and_model_for_printer_text()
    {
        var shape = Shape(EzpxShapeKind.Text);
        EzpxTextProperties.Apply(shape, new Dictionary<string, string> { ["Direction"] = "270" });
        Assert.Equal(Orientation.Angle270, shape.Direction);
        Assert.Equal("Angle270", shape.Element!.Attribute("Direction")!.Value);
    }

    [Fact]
    public void Direction_rejects_values_the_port_does_not_transfer()
    {
        Assert.Throws<InvalidOperationException>(() => EzpxTextProperties.Apply(
            Shape(EzpxShapeKind.Line), new Dictionary<string, string> { ["Direction"] = "90" }));
        Assert.Throws<InvalidOperationException>(() => EzpxTextProperties.Apply(
            Shape(EzpxShapeKind.Text), new Dictionary<string, string> { ["Direction"] = "45" }));
    }

    [Fact]
    public void FontWidth_of_built_in_font_is_an_integer_multiplier()
    {
        var shape = Shape(EzpxShapeKind.Text);
        EzpxTextProperties.Apply(shape, new Dictionary<string, string> { ["FontWidth"] = "2.5" });
        Assert.Equal(3f, ((EzpxText)shape).FontWidth);
        Assert.Throws<InvalidOperationException>(() => EzpxTextProperties.Apply(
            shape, new Dictionary<string, string> { ["FontWidth"] = "0" }));
    }

    [Fact]
    public void FontWidthRatio_scales_the_window_text_width_attribute()
    {
        var shape = Shape(EzpxShapeKind.WindowText);
        EzpxTextProperties.Apply(shape, new Dictionary<string, string> { ["FontWidthRatio"] = "1.5" });
        var width = float.Parse(shape.Element!.Attribute("FontWidth")!.Value, System.Globalization.CultureInfo.InvariantCulture);
        var height = float.Parse(shape.Element.Attribute("FontHeight")!.Value, System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal(1.5f, width / height, 3);
        Assert.Throws<InvalidOperationException>(() => EzpxTextProperties.Apply(
            Shape(EzpxShapeKind.Text), new Dictionary<string, string> { ["FontWidthRatio"] = "2" }));
    }

    [Fact]
    public void Bounding_and_autofit_belong_to_text_boxes_only()
    {
        Assert.Throws<InvalidOperationException>(() => EzpxTextProperties.Apply(
            Shape(EzpxShapeKind.Text), new Dictionary<string, string> { ["Bounding"] = "Center" }));
        Assert.Throws<InvalidOperationException>(() => EzpxTextProperties.Apply(
            Shape(EzpxShapeKind.Text), new Dictionary<string, string> { ["AutoFontResize"] = "true" }));
    }

    [Fact]
    public void Unknown_keys_are_rejected()
    {
        Assert.Throws<InvalidOperationException>(() => EzpxTextProperties.Apply(
            Shape(EzpxShapeKind.Text), new Dictionary<string, string> { ["Mystic"] = "1" }));
    }
}
