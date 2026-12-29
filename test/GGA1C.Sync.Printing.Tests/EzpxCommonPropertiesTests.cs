using System.Drawing;
using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public class EzpxCommonPropertiesTests
{
    private const string Template = """
        <PrintJob xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
        <FormatVersion>1</FormatVersion><PrinterLanguage>EZPL</PrinterLanguage>
        <Label><qlabel>
          <GraphicShape xsi:type="QRectangle" X="10" Y="15">
            <ItemLabel>Исходный</ItemLabel><Name>R</Name><Width>26</Width><Height>23</Height>
          </GraphicShape>
          <GraphicShape xsi:type="Text">
            <ItemLabel>Получатель</ItemLabel><Data>constant</Data>
            <ItemInfoList><Item><ItemSymbol>4</ItemSymbol><ItemData>constant</ItemData><LinkItemLabel>Исходный</LinkItemLabel></Item></ItemInfoList>
          </GraphicShape>
        </qlabel></Label>
        <Setup LabelWidth="50" LabelLength="30" Dpi="203" />
        </PrintJob>
        """;

    [Fact]
    public void RenameAndFlagsChangeOnlyNativeFieldsAndExactReferences()
    {
        var editor = Open(Template);
        var expected = new XElement(editor.Template.Label.Shapes[0].Element!);
        expected.SetElementValue("ItemLabel", "Новое имя");
        expected.SetAttributeValue("Locked", "true");
        expected.SetAttributeValue("IsPrint", "false");
        var linkedExpected = new XElement(editor.Template.Label.Shapes[1].Element!);
        linkedExpected.Descendants("LinkItemLabel").Single().Value = "Новое имя";

        editor.Apply([new EzpxShapeEdit(0, ItemLabel: "Новое имя", Locked: true, IsPrint: false)]);
        editor.HasXmlChanges.ShouldBeTrue();
        var reopened = Open(Save(editor));
        var rectangle = reopened.Template.Label.Shapes[0];
        XNode.DeepEquals(rectangle.Element, expected).ShouldBeTrue();
        XNode.DeepEquals(reopened.Template.Label.Shapes[1].Element, linkedExpected).ShouldBeTrue();
        rectangle.ItemLabel.ShouldBe("Новое имя");
        rectangle.Name.ShouldBe("R");
        rectangle.Locked.ShouldBeTrue();
        rectangle.IsPrint.ShouldBeFalse();
        Should.Throw<InvalidOperationException>(() => reopened.Apply([new EzpxShapeEdit(0, X: 11)]));
        Should.Throw<InvalidOperationException>(() => reopened.Apply([new EzpxShapeEdit(1, Data: "не заменять")])).Message
            .ShouldContain("связанное");
        reopened.HasXmlChanges.ShouldBeFalse();
        reopened.Apply([new EzpxShapeEdit(0, X: 11, Locked: false, Width: 30)]);
        var unlocked = Open(Save(reopened)).Template.Label.Shapes[0];
        unlocked.Locked.ShouldBeFalse();
        unlocked.X.ShouldBe(11f);
        ((EzpxRectangle)unlocked).Width.ShouldBe(30f);
    }

    [Fact]
    public void NoOpAndGeometryDoNotMaterializeDefaultsOrData()
    {
        var editor = Open(Template);
        editor.Apply([new EzpxShapeEdit(0, X: 10, Y: 15, Locked: false, IsPrint: true, ItemLabel: "Исходный")]);
        editor.HasXmlChanges.ShouldBeFalse();
        editor.Apply([new EzpxShapeEdit(0, X: 0, Data: "не записывать")]);
        var original = Open(Template).Template.Label.Shapes[0].Element!;
        original.SetAttributeValue("X", "0");
        // Позиция синхронизируется и в AlignPointX, иначе GoLabel2 при чтении затирает X старым AlignPointX.
        original.SetAttributeValue("AlignPointX", "0");
        var result = Open(Save(editor)).Template.Label.Shapes[0];
        XNode.DeepEquals(original, result.Element).ShouldBeTrue();
    }

    [Fact]
    public void PositionBoundsApplyOnlyToEditedAxisAndAllowBlocksPastPage()
    {
        var editor = Open(Template);
        var setup = editor.Template.Setup;
        var max = EzpxObjectProperties.PositionMaximum(setup, horizontal: true);
        Should.Throw<InvalidOperationException>(() => editor.Apply([new EzpxShapeEdit(0, X: max + 1)], validatePanelPosition: true));
        Should.Throw<InvalidOperationException>(() => editor.Apply([new EzpxShapeEdit(0, Y: -1)], validatePanelPosition: true));
        Should.Throw<InvalidOperationException>(() => editor.Apply([new EzpxShapeEdit(0, X: float.NaN)], validatePanelPosition: true));
        editor.Apply([new EzpxShapeEdit(0, X: max)], validatePanelPosition: true);
        Open(Save(editor)).Template.Label.Shapes[0].X.ShouldBe(max);
    }

    [Fact]
    public void NegativeRasterIsCroppedBeforePackingAndFullyOutsideRasterIsOmitted()
    {
        using var bitmap = new Bitmap(10, 3);
        using (var graphics = Graphics.FromImage(bitmap)) graphics.Clear(Color.White);
        bitmap.SetPixel(0, 0, Color.Black); // outside both axes
        bitmap.SetPixel(2, 1, Color.Black); // first pixel of the trimmed image
        bitmap.SetPixel(9, 2, Color.Black); // last pixel of the trimmed image
        var output = new EzplWriter();
        Raster1Bit.WriteQ(output, -2, -1, bitmap);
        var header = Encoding.ASCII.GetBytes("Q0,0,2,2\n");
        output.ToArray().ShouldBe(header.Concat(new byte[] { 0x80, 0, 0x01, 0, 13, 10 }).ToArray());
        output = new EzplWriter();
        Raster1Bit.WriteQ(output, -10, 0, bitmap);
        Raster1Bit.WriteQ(output, 0, int.MinValue, bitmap);
        output.ToArray().ShouldBeEmpty();
    }

    [Fact]
    public void SavedNoPrintFlagExcludesBothEzplAndGdiShapes()
    {
        var editor = Open(Template);
        editor.Apply([new EzpxShapeEdit(1, Remove: true)]);
        using var bitmap = new Bitmap(10, 10);
        using var png = new MemoryStream();
        bitmap.Save(png, System.Drawing.Imaging.ImageFormat.Png);
        editor.AddShape(EzpxShapeFactory.Create(EzpxShapeKind.Image, 5, 6, 9,
            editor.Template.Setup.DotsPerMm, Convert.ToBase64String(png.ToArray()), "test.png"));
        editor.Apply([new EzpxShapeEdit(0, X: -1, Y: -2)]);
        var before = Job(editor);
        before.ShouldContain("Q0,0,2,8\n");
        before.ShouldContain("R10,15,");
        editor.Apply([new EzpxShapeEdit(0, IsPrint: false), new EzpxShapeEdit(1, IsPrint: false)]);
        var result = Job(editor);
        result.ShouldNotContain("Q0,0,");
        result.ShouldNotContain("R10,15,");
    }

    private static EzpxEditor Open(string xml) => EzpxEditor.Load(new MemoryStream(Encoding.UTF8.GetBytes(xml)));
    private static EzpxEditor Open(byte[] xml) => EzpxEditor.Load(new MemoryStream(xml));
    private static byte[] Save(EzpxEditor editor)
    {
        using var xml = new MemoryStream();
        editor.Save(xml);
        return xml.ToArray();
    }
    private static string Job(EzpxEditor editor) => Encoding.Latin1.GetString(new GoLabelDriver().Build(
        new MemoryStream(Save(editor)), new PrintValues { SerialDefaultsFromTemplate = true }));
}
