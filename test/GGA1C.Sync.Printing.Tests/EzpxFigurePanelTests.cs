using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public sealed class EzpxFigurePanelTests
{
    private static EzpxEditor Open(string shapes) => EzpxEditor.Load(new MemoryStream(Encoding.UTF8.GetBytes($"""
        <PrintJob xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
        <FormatVersion>1</FormatVersion><PrinterLanguage>EZPL</PrinterLanguage>
        <Label><qlabel>{shapes}</qlabel></Label>
        <Setup LabelWidth="50" LabelLength="30" Dpi="203" />
        </PrintJob>
        """)));

    private static EzpxEditor Reopen(EzpxEditor editor)
    {
        using var output = new MemoryStream();
        editor.Save(output);
        output.Position = 0;
        return EzpxEditor.Load(output);
    }

    [Theory]
    [InlineData("QRectangle", "<HStroke>2.66067</HStroke><VStroke>3</VStroke>", "HStroke=5.75,VStroke=6.125")]
    [InlineData("Line", "<lineShape>HLine</lineShape><Operation>111</Operation>", "Operation=101")]
    [InlineData("Line", "<lineShape>VLine</lineShape><Operation>101</Operation>", "Operation=111")]
    [InlineData("Line", "<lineShape>FillRect</lineShape>", "Operation=101")]
    [InlineData("Ellipse", "<Stroke>2.66067</Stroke><DashStyle>Solid</DashStyle>", "Stroke=6.25,DashStyle=DashDot,bStroke=false,bFill=true,Style=SolidDiamond,iBackground_color=0")]
    [InlineData("RoundRect", "<Stroke>2.66067</Stroke><ArcRadius>0</ArcRadius>", "Stroke=3.5,ArcRadius=11,DashStyle=Dot,bStroke=false,bFill=true,Style=DiagonalCross,iBackground_color=0")]
    public void FigureFieldsRoundTripOnlyTheirNativeNodes(string type, string children, string values)
    {
        var editor = Open($"""
            <GraphicShape xsi:type="{type}" X="309" Y="100" Style="Cross" bFill="0" Direction="Angle90">
             <Name>Original</Name><Width>60</Width><Height>40</Height>{children}
            </GraphicShape>
            """);
        var shape = editor.Template.Label.Shapes.Single();
        var before = new XElement(shape.Element!);
        var patch = values.Split(',').Select(pair => pair.Split('=')).ToDictionary(pair => pair[0], pair => pair[1]);
        var existing = EzpxFigureProperties.Read(shape);
        editor.Apply([new EzpxShapeEdit(0, FigureProperties: existing)], validatePanelPosition: true);
        editor.HasXmlChanges.ShouldBeFalse();
        foreach (var field in EzpxFigureProperties.Fields(type).Where(f => patch.ContainsKey(f.Key)))
        {
            if (field.Attribute) before.SetAttributeValue(field.Key, patch[field.Key]);
            else before.SetElementValue(field.Key, patch[field.Key]);
        }
        editor.Apply([new EzpxShapeEdit(0, FigureProperties: patch)], validatePanelPosition: true);
        var reopened = Reopen(editor).Template.Label.Shapes.Single();
        XNode.DeepEquals(before, reopened.Element).ShouldBeTrue();
        var fields = EzpxFigureProperties.Read(reopened);
        foreach (var (key, value) in patch) fields[key].ShouldBe(value);
        reopened.TypeName.ShouldBe(type);
        reopened.X.ShouldBe(309f);
    }

    [Theory]
    [InlineData("QRectangle", "HStroke", "20.001")]
    [InlineData("QRectangle", "VStroke", "0.99")]
    [InlineData("QRectangle", "ArcRadius", "9")]
    [InlineData("Ellipse", "Stroke", "NaN")]
    [InlineData("Ellipse", "DashStyle", "Custom")]
    [InlineData("Ellipse", "Style", "Max")]
    [InlineData("Ellipse", "Style", "Cross")]
    [InlineData("RoundRect", "ArcRadius", "1.1")]
    [InlineData("RoundRect", "ArcRadius", "100")]
    [InlineData("Line", "Operation", "0")]
    public void FigurePanelRejectsInvalidOrForeignFieldsWithoutXmlChanges(string type, string field, string value)
    {
        var editor = Open($"""<GraphicShape xsi:type="{type}"><Width>60</Width><Height>40</Height></GraphicShape>""");
        Should.Throw<InvalidOperationException>(() => editor.Apply([
            new EzpxShapeEdit(0, FigureProperties: new Dictionary<string, string> { [field] = value })
        ], validatePanelPosition: true));
        editor.HasXmlChanges.ShouldBeFalse();
    }

    [Theory]
    [InlineData(203)]
    [InlineData(300)]
    [InlineData(600)]
    public void NewRoundedRectangleStartsAt48DotsWithPhysicalStrokeAndNativeType(int dpi)
    {
        var scale = new EzpxSetup { Dpi = dpi }.DotsPerMm;
        var shape = EzpxShapeFactory.Create(EzpxShapeKind.RoundRect, 10, 20, 1, scale);
        ((string?)shape.Attribute(EzpxXml.Xsi + "type")).ShouldBe("RoundRect");
        ((string?)shape.Element("Name")).ShouldBe("RR");
        ((float)shape.Element("Stroke")!).ShouldBe((float)(0.333 * scale));
        ((int)shape.Element("Width")!).ShouldBe(48);
        ((int)shape.Element("Height")!).ShouldBe(48);
        ((int)shape.Element("ArcRadius")!).ShouldBe(0);
        EzpxShapeFactory.SetDrawnSize(shape, EzpxShapeKind.RoundRect, 60, 30);
        ((float)shape.Element("Stroke")!).ShouldBe((float)(0.333 * scale));
        ((int)shape.Element("ArcRadius")!).ShouldBe(0);
        ((float)shape.Element("Width")!).ShouldBe(60);
    }

    [Fact]
    public void ResizingAnImportedFigureDoesNotRewriteOrClampItsPhysicalStroke()
    {
        var editor = Open("""<GraphicShape xsi:type="QRectangle"><Width>60</Width><Height>40</Height><HStroke>9.5000</HStroke><VStroke>8.000</VStroke></GraphicShape>""");
        editor.Apply([new EzpxShapeEdit(0, Width: 12, Height: 11)], validatePanelPosition: true);
        var shape = (EzpxRectangle)Reopen(editor).Template.Label.Shapes.Single();
        ((string?)shape.Element?.Element("HStroke")).ShouldBe("9.5000");
        ((string?)shape.Element?.Element("VStroke")).ShouldBe("8.000");
        shape.HStroke.ShouldBe(9.5f);
        shape.VStroke.ShouldBe(8f);
    }

    [Fact]
    public void AllNativeStyleSamplesRenderInThePanel()
    {
        EzpxFigureProperties.Dashes.Count.ShouldBe(5);
        EzpxFigureProperties.Hatches.Count.ShouldBe(53);
        EzpxFigureProperties.Hatches.Distinct().Count().ShouldBe(53);
        EzpxFigureProperties.Hatches[4].ShouldBe("LargeGrid");
        foreach (var style in EzpxFigureProperties.Hatches)
        {
            var bytes = Convert.FromBase64String(LabelPreview.HatchTile(style, false));
            bytes.AsSpan(0, 4).ToArray().ShouldBe(new byte[] { 137, 80, 78, 71 });
        }
    }
}
