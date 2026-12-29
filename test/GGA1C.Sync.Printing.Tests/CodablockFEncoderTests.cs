using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public sealed class CodablockFEncoderTests
{
    // Эталонные строки сняты с GenCodablockF (QLabelSDK.dll GoLabel II) через рефлексию:
    // 103, набор (98/100/99), индикатор строки, кодовые слова, построчная сумма mod 103, 106.
    [Fact]
    public void BuildSymbolRows_MatchesGoLabelCodewords()
    {
        var rows = CodablockFEncoder.BuildSymbolRows("0061414199999", 4, 2, out int cols, out int rowCount);
        rows.ShouldNotBeNull();
        cols.ShouldBe(4);
        rowCount.ShouldBe(3);
        rows.Length.ShouldBe(3);
        new[]
        {
            new[] { 103, 99, 1, 0, 61, 41, 41, 75, 106 },
            new[] { 103, 99, 43, 99, 99, 100, 25, 86, 106 },
            new[] { 103, 98, 12, 100, 101, 13, 15, 54, 106 },
        }.Zip(rows).ToList().ForEach(pair => pair.First.ShouldBe(pair.Second));

        var mixed = CodablockFEncoder.BuildSymbolRows("CODABLOCK F TEST 123456789", 8, 4, out int mCols, out int mRows);
        mixed.ShouldNotBeNull();
        mCols.ShouldBe(8);
        mRows.ShouldBe(4);
        new[]
        {
            new[] { 103, 100, 66, 35, 47, 36, 33, 34, 44, 47, 35, 0, 106 },
            new[] { 103, 99, 43, 100, 43, 0, 38, 0, 52, 37, 51, 84, 106 },
            new[] { 103, 99, 44, 100, 52, 0, 17, 99, 23, 45, 67, 71, 106 },
            new[] { 103, 99, 45, 89, 101, 100, 101, 100, 101, 44, 83, 65, 106 },
        }.Zip(mixed!).ToList().ForEach(pair => pair.First.ShouldBe(pair.Second));

        var single = CodablockFEncoder.BuildSymbolRows("A", 4, 2, out _, out _);
        single.ShouldNotBeNull();
        new[]
        {
            new[] { 103, 99, 0, 100, 33, 101, 100, 91, 106 },
            new[] { 103, 98, 11, 100, 101, 33, 64, 34, 106 },
        }.Zip(single!).ToList().ForEach(pair => pair.First.ShouldBe(pair.Second));
    }

    [Fact]
    public void NaturalSize_MatchesGoLabelRenderSize()
    {
        CodablockFEncoder.NaturalSize("0061414199999", 2, 24, 4, 2).ShouldBe(((int Width, int Height))(202, 74));
        CodablockFEncoder.NaturalSize("CODABLOCK F TEST 123456789", 2, 20, 8, 4).ShouldBe(((int, int))(290, 82));
        CodablockFEncoder.NaturalSize("HELLO WORLD 2026", 5, 28, 4, 3).ShouldBe(((int, int))(560, 117));
    }

    [Fact]
    public void UncodableContent_ReturnsNullInsteadOfThrowing()
    {
        CodablockFEncoder.BuildSymbolRows("", 4, 2, out _, out _).ShouldBeNull();
        CodablockFEncoder.BuildSymbolRows(null, 4, 2, out _, out _).ShouldBeNull();
        string tooLong = new('A', 6000);
        CodablockFEncoder.BuildSymbolRows(tooLong, 62, 44, out _, out _).ShouldBeNull();
        CodablockFEncoder.NaturalSize("", 2, 24, 4, 2).ShouldBeNull();
    }

    [Fact]
    public void PreviewRotatesWithObjectDirectionAndSyncsAlignPointOnMove()
    {
        if (!OperatingSystem.IsWindows()) return;
        var el = EzpxShapeFactory.Create(EzpxShapeKind.CodaBlockF, 60, 80, 1, 12);
        var doc = new XDocument(new XElement("PrintJob",
            new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi.NamespaceName!),
            new XElement("FormatVersion", 1),
            new XElement("Label", new XElement("qlabel", el)),
            new XElement("Setup", new XAttribute("LabelWidth", 150), new XAttribute("LabelLength", 150),
                new XElement("Dpi", 300))));
        using var ms = new MemoryStream();
        doc.Save(ms);
        ms.Position = 0;
        var editor = EzpxEditor.Load(ms);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];

        var before = LabelPreview.RenderShapePng(r, 300, editor.Template).ShouldNotBeNull();
        var natural = TwoDBarcode.NaturalDotSize("CodaBlockF", r.Data, r.Element, 300).ShouldNotBeNull();
        before.WidthDots.ShouldBe(natural.Width);
        before.HeightDots.ShouldBe(natural.Height);
        TwoDBarcode.HasPreview("CodaBlockF").ShouldBeTrue();

        editor.Apply([new EzpxShapeEdit(0, X: 120, Y: 240, TextProperties: new Dictionary<string, string> { ["Direction"] = "90" })]);
        r.Element.Attribute("AlignPointX")!.Value.ShouldBe("120");
        r.Element.Attribute("AlignPointY")!.Value.ShouldBe("240");

        var after = LabelPreview.RenderShapePng(r, 300, editor.Template).ShouldNotBeNull();
        after.WidthDots.ShouldBe(before.HeightDots);
        after.HeightDots.ShouldBe(before.WidthDots);
        after.OffsetXDots.ShouldBe(-after.WidthDots);
    }
}
