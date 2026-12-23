using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

public sealed class EditorArrangementTests
{
    [Fact]
    public void Reorder_moves_native_elements_and_keeps_print_and_model_order()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = ThreeLines();
        editor.ReorderShapes([0, 1, 2]);
        Assert.Throws<InvalidOperationException>(() => editor.ReorderShapes([0, 1, 1]));
        editor.ReorderShapes([1, 2, 0]);
        editor.Apply([new EzpxShapeEdit(0, X: 60)]);
        using var file = Save(editor);
        Assert.Equal([60, 10, 30], EzpxReader.Load(file).Label.Shapes.Select(s => (int)s.X));
        var lines = Commands(file);
        var first = lines.IndexOf("Lo,30,20,109,23", StringComparison.Ordinal);
        Assert.True(first >= 0);
        Assert.True(first < lines.IndexOf("Lo,10,20,89,23", StringComparison.Ordinal));
        Assert.True(lines.IndexOf("Lo,10,20,89,23", StringComparison.Ordinal) < lines.IndexOf("Lo,60,20,139,23", StringComparison.Ordinal));
    }

    [Fact]
    public void Nested_groups_round_trip_and_ungroup_without_touching_coordinates_or_order()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = ThreeLines();
        editor.ArrangeGroups([0, 2], ungroup: false);
        Assert.Equal(new[] { 1, 0, 1 }, editor.RootGroupIds());
        editor.ArrangeGroups([0, 1], ungroup: false);
        using var outer = Save(editor);
        var reopened = EzpxEditor.Load(outer);
        Assert.Equal(new[] { 2, 2, 2 }, reopened.RootGroupIds());
        reopened.ArrangeGroups([2], ungroup: true);
        using var inner = Save(reopened);
        reopened = EzpxEditor.Load(inner);
        Assert.Equal(new[] { 1, 0, 1 }, reopened.RootGroupIds());
        Assert.Equal([30, 20, 10], reopened.Template.Label.Shapes.Select(s => (int)s.X));
        reopened.ArrangeGroups([0], ungroup: true);
        Assert.All(reopened.RootGroupIds(), id => Assert.Equal(0, id));
    }

    [Theory]
    [InlineData(EzpxShapeKind.Triangle, "TriangleUp")]
    [InlineData(EzpxShapeKind.Diamond, "Diamond")]
    public void Polygon_uses_native_type_and_prints_real_q(EzpxShapeKind kind, string type)
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Empty();
        editor.AddShape(EzpxShapeFactory.Create(kind, 20, 30, 1, 8));
        editor.Apply([new EzpxShapeEdit(0, Width: 64, Height: 32, FigureProperties: new Dictionary<string, string>
        {
            ["Stroke"] = "3", ["DashStyle"] = "Dash",
        })]);
        using var file = Save(editor);
        var model = EzpxReader.Load(file);
        var shape = Assert.IsType<EzpxRasterShape>(Assert.Single(model.Label.Shapes));
        Assert.Equal("VarShape", shape.TypeName);
        Assert.Equal(type, (string?)shape.Element?.Element("ShapeType"));
        Assert.Equal(64, shape.Width);
        using var preview = LabelPreview.Render(model);
        Assert.True(HasBlack(preview, 20, 30, 64, 32));
        Assert.Contains("\nQ20,30,8,32\n", Commands(file));
    }

    [Fact]
    public void Table_persists_native_lines_resizes_and_prints_frame_then_dividers()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Empty();
        editor.AddShape(EzpxShapeFactory.Create(EzpxShapeKind.Table, 20, 30, 1, 8));
        editor.Apply([new EzpxShapeEdit(0, X: 40, Width: 120, Height: 90, FigureProperties: new Dictionary<string, string>
        {
            ["Row"] = "3", ["Column"] = "3", ["LineThick"] = "2",
        })]);
        using var file = Save(editor);
        var model = EzpxReader.Load(file);
        var shape = Assert.IsType<EzpxRasterShape>(Assert.Single(model.Label.Shapes));
        Assert.Equal("TableForm", shape.TypeName);
        Assert.Equal(2, shape.Element!.Element("Horizontal_line")!.Elements("Line").Count());
        Assert.Equal(2, shape.Element!.Element("Vertical_line")!.Elements("Line").Count());
        const string expected = "R40,30,159,119,4,4\r\nLo,40,59,159,60\r\nLo,40,89,159,90\r\nLo,79,30,80,119\r\nLo,119,30,120,119\r\n";
        Assert.Contains(expected, Commands(file));
        using var preview = LabelPreview.Render(model);
        Assert.True(HasBlack(preview, 45, 59, 20, 2));
        Assert.False(HasBlack(preview, 45, 62, 20, 10));
    }

    [Fact]
    public void Triangle_rotation_saves_native_shape_types_and_diamond_cannot_be_turned_into_triangle()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Empty();
        editor.AddShape(EzpxShapeFactory.Create(EzpxShapeKind.Diamond, 80, 30, 1, 8));
        editor.AddShape(EzpxShapeFactory.Create(EzpxShapeKind.Triangle, 20, 30, 0, 8));
        var initialDirection = (string?)editor.Template.Label.Shapes[0].Element!.Attribute("Direction");
        Assert.Equal(new[] { (0, "TriangleUp"), (90, "TriangleRight"), (180, "TriangleDown"), (270, "TriangleLeft") },
            EzpxPolygon.TriangleRotations);

        foreach (var (_, shapeType) in EzpxPolygon.TriangleRotations.Skip(1).Append(EzpxPolygon.TriangleRotations[0]))
        {
            editor.Apply([new EzpxShapeEdit(0, FigureProperties: new Dictionary<string, string> { ["ShapeType"] = shapeType })]);
            using var file = Save(editor);
            editor = EzpxEditor.Load(file);
            var triangle = editor.Template.Label.Shapes[0];
            Assert.Equal(shapeType, EzpxFigureProperties.Read(triangle)["ShapeType"]);
            Assert.Equal(initialDirection, (string?)triangle.Element!.Attribute("Direction"));
            Assert.Equal("Diamond", EzpxFigureProperties.Read(editor.Template.Label.Shapes[1])["ShapeType"]);
        }
        Assert.Throws<InvalidOperationException>(() => editor.Apply([new EzpxShapeEdit(0,
            FigureProperties: new Dictionary<string, string> { ["ShapeType"] = "Diamond" })]));
        Assert.Throws<InvalidOperationException>(() => editor.Apply([new EzpxShapeEdit(1,
            FigureProperties: new Dictionary<string, string> { ["ShapeType"] = "TriangleRight" })]));
    }

    [Fact]
    public void Table_border_sets_both_native_strokes_without_changing_divider_thickness()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = Empty();
        editor.AddShape(EzpxShapeFactory.Create(EzpxShapeKind.Table, 20, 30, 1, 8));
        var table = Assert.Single(editor.Template.Label.Shapes);
        table.Element!.SetElementValue("HStroke", "2");
        table.Element.SetElementValue("VStroke", "3");
        var fields = EzpxFigureProperties.Fields("TableForm");
        Assert.DoesNotContain(fields, f => f.Key is "HStroke" or "VStroke");
        Assert.Equal("3", EzpxFigureProperties.Read(table)[EzpxFigureProperties.TableBorder]);
        editor.Apply([new EzpxShapeEdit(0, FigureProperties: new Dictionary<string, string> { ["LineThick"] = "6" })]);
        Assert.Equal("2", (string?)table.Element.Element("HStroke"));
        Assert.Equal("3", (string?)table.Element.Element("VStroke"));

        editor.Apply([new EzpxShapeEdit(0, FigureProperties: new Dictionary<string, string> { [EzpxFigureProperties.TableBorder] = "5" })]);
        using var file = Save(editor);
        var reopened = Assert.Single(EzpxReader.Load(file).Label.Shapes);
        Assert.Equal("5", (string?)reopened.Element!.Element("HStroke"));
        Assert.Equal("5", (string?)reopened.Element.Element("VStroke"));
        Assert.Equal("6", (string?)reopened.Element.Attribute("LineThick"));
        Assert.Null(reopened.Element.Element(EzpxFigureProperties.TableBorder));
        Assert.Contains(",5,5\r\nLo,", Commands(file));
    }

    private static bool HasBlack(System.Drawing.Bitmap bmp, int x, int y, int w, int h) =>
        Enumerable.Range(y, h).Any(row => Enumerable.Range(x, w).Any(col => bmp.GetPixel(col, row).R < 64));

    private static EzpxEditor ThreeLines()
    {
        var editor = Empty();
        for (int i = 1; i <= 3; i++) editor.AddShape(EzpxShapeFactory.Create(EzpxShapeKind.Line, i * 10, 20, i, 12));
        return editor;
    }

    private static EzpxEditor Empty()
    {
        using var xml = new MemoryStream(Encoding.UTF8.GetBytes(EzpxTemplateFactory.Create(100, 100).ToString()));
        return EzpxEditor.Load(xml);
    }

    private static MemoryStream Save(EzpxEditor editor)
    {
        var file = new MemoryStream();
        editor.Save(file);
        file.Position = 0;
        return file;
    }

    private static string Commands(MemoryStream file)
    {
        file.Position = 0;
        return Encoding.Latin1.GetString(new GoLabelDriver().Build(file, new PrintValues()));
    }
}
