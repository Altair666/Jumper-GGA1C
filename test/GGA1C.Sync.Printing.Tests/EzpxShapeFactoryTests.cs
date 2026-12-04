// П17.4: фабрика новых объектов и пустого шаблона. Главное — как для правок EzpxEditor:
// файл, который мы создали, остаётся шаблоном GoLabel (тот же XmlSerializer читает его без
// сюрпризов), а задание из него собирается портом. Здесь — чтение нашим EzpxReader,
// правки-удаления через EzpxEditor и сборка EZPL из пустого шаблона; открытие сгенерированного
// файла самим GoLabel проверено отдельно на стенде (roadmap, П17.4).
using System.Drawing;
using System.Drawing.Imaging;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public class EzpxShapeFactoryTests
{
    // ── Обвязка: документ с одним созданным объектом ──────────────────────────

    private static (XDocument Doc, XElement Shape) BuildDocument(EzpxShapeKind kind, int dpi = 203)
    {
        var image = kind == EzpxShapeKind.Image ? TinyPng() : null;
        var shape = EzpxShapeFactory.Create(kind, 55.5f, 12.25f, 7, new EzpxSetup { Dpi = dpi }.DotsPerMm, image);
        var doc = new XDocument(new XElement("PrintJob",
            new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi.NamespaceName!),
            new XElement("FormatVersion", 1),
            new XElement("Label", new XElement("qlabel", shape)),
            new XElement("Setup", new XAttribute("LabelWidth", 50f), new XAttribute("LabelLength", 30f),
                new XElement("Dpi", dpi))));
        return (doc, shape);
    }

    private static byte[] BytesOf(XDocument doc)
    {
        using var stream = new MemoryStream();
        doc.Save(stream);
        return stream.ToArray();
    }

    private static EzpxTemplate ReadBack(EzpxShapeKind kind)
    {
        var (doc, _) = BuildDocument(kind);
        return EzpxReader.Load(new MemoryStream(BytesOf(doc), writable: false));
    }

    private static string TinyPng()
    {
        using var bitmap = new Bitmap(20, 10, PixelFormat.Format24bppRgb);
        using var g = Graphics.FromImage(bitmap);
        g.Clear(Color.White);
        g.FillRectangle(Brushes.Black, 0, 0, 20, 4);
        using var stream = new MemoryStream();
        bitmap.Save(stream, ImageFormat.Png);
        return Convert.ToBase64String(stream.ToArray());
    }

    [Theory]
    [InlineData(EzpxShapeKind.Rectangle, false, 121.5f, 35.25f)]
    [InlineData(EzpxShapeKind.RectangleFill, false, 121.5f, 35.25f)]
    [InlineData(EzpxShapeKind.Ellipse, false, 121.5f, 35.25f)]
    [InlineData(EzpxShapeKind.Line, false, 121.5f, 2.66067f)]
    [InlineData(EzpxShapeKind.Line, true, 2.66067f, 35.25f)]
    public void DrawnSizeUsesNativeFields(EzpxShapeKind kind, bool vertical, float width, float height)
    {
        var (doc, e) = BuildDocument(kind);
        EzpxShapeFactory.SetDrawnSize(e, kind, 121.5f, 35.25f, vertical);
        var shape = EzpxReader.Load(new MemoryStream(BytesOf(doc))).Label.Shapes.Single();
        var size = shape switch
        {
            EzpxRectangle rect => (rect.Width, rect.Height),
            EzpxLine line => (line.Width, line.Height),
            EzpxRasterShape ellipse => (ellipse.Width, ellipse.Height),
            _ => throw new InvalidOperationException(),
        };
        size.Item1.ShouldBe(width, 0.00001f);
        size.Item2.ShouldBe(height, 0.00001f);
        if (shape is EzpxLine lineShape && kind == EzpxShapeKind.Line)
            lineShape.LineShape.ShouldBe(vertical ? LineShape.VLine : LineShape.HLine);
    }

    [Theory]
    [InlineData(203, 2.66067f)]
    [InlineData(300, 3.996f)]
    [InlineData(600, 7.992f)]
    public void NewShapeStrokeIsPoint333MillimetresWithClickOrDrag(int dpi, float strokeDots)
    {
        var kinds = new[] { EzpxShapeKind.Rectangle, EzpxShapeKind.Ellipse, EzpxShapeKind.Line };
        foreach (var kind in kinds)
        {
            var (doc, e) = BuildDocument(kind, dpi);
            void AssertStroke(bool vertical)
            {
                var shape = EzpxReader.Load(new MemoryStream(BytesOf(doc))).Label.Shapes.Single();
                switch (shape)
                {
                    case EzpxRectangle rect:
                        rect.HStroke.ShouldBe(strokeDots, 0.00001f);
                        rect.VStroke.ShouldBe(strokeDots, 0.00001f);
                        break;
                    case EzpxRasterShape ellipse:
                        var paint = LabelPreview.ReadEllipsePaint(ellipse);
                        paint.StrokeDots.ShouldBe(strokeDots, 0.00001f);
                        paint.DrawStroke.ShouldBeTrue();
                        break;
                    case EzpxLine line:
                        line.LineShape.ShouldBe(vertical ? LineShape.VLine : LineShape.HLine);
                        (vertical ? line.Width : line.Height).ShouldBe(strokeDots, 0.00001f);
                        break;
                    default:
                        throw new InvalidOperationException($"Unexpected shape {shape.TypeName}");
                }
            }
            AssertStroke(vertical: false);
            EzpxShapeFactory.SetDrawnSize(e, kind, 120f, 55f);
            AssertStroke(vertical: false);
            if (kind == EzpxShapeKind.Line)
            {
                EzpxShapeFactory.SetDrawnSize(e, kind, 120f, 55f, verticalLine: true);
                AssertStroke(vertical: true);
            }
        }
    }

    [Fact]
    public void ResizedEllipseKeepsNativeSizeAndPositionAfterSave()
    {
        var (doc, _) = BuildDocument(EzpxShapeKind.Ellipse);
        var editor = EzpxEditor.Load(new MemoryStream(BytesOf(doc)));
        editor.Apply([new EzpxShapeEdit(0, X: -6.25f, Y: 22.75f, Width: 117.5f, Height: 29.5f)]);
        using var saved = new MemoryStream();
        editor.Save(saved);
        saved.Position = 0;
        var ellipse = Assert.IsType<EzpxRasterShape>(EzpxReader.Load(saved).Label.Shapes.Single());
        (ellipse.X, ellipse.Y, ellipse.Width, ellipse.Height).ShouldBe((-6.25f, 22.75f, 117.5f, 29.5f));
        var png = LabelPreview.RenderShapePng(ellipse, 203f)!.Value;
        (png.WidthDots, png.HeightDots).ShouldBe((117, 29));
    }

    [Theory]
    [InlineData("RotateNoneFlipNone", false, false)]
    [InlineData("RotateNoneFlipX", true, false)]
    [InlineData("RotateNoneFlipY", false, true)]
    [InlineData("RotateNoneFlipXY", true, true)]
    public void ImageFlipSurvivesResizeAndSave(string flip, bool flipX, bool flipY)
    {
        var (doc, e) = BuildDocument(EzpxShapeKind.Image);
        using var source = new Bitmap(24, 20, PixelFormat.Format24bppRgb);
        using (var graphics = Graphics.FromImage(source))
        {
            graphics.Clear(Color.White);
            graphics.FillRectangle(Brushes.Black, 1, 1, 9, 8);
        }
        using var attachment = new MemoryStream();
        source.Save(attachment, ImageFormat.Png);
        e.SetElementValue("BitmapCmd", Convert.ToBase64String(attachment.ToArray()));
        e.SetElementValue("RotationFlip", flip);
        var editor = EzpxEditor.Load(new MemoryStream(BytesOf(doc)));
        editor.Apply([new EzpxShapeEdit(0, X: 31.5f, Y: 28.25f, Width: 48.5f, Height: 40.25f)]);
        using var saved = new MemoryStream();
        editor.Save(saved);
        saved.Position = 0;
        var image = Assert.IsType<EzpxRasterShape>(EzpxReader.Load(saved).Label.Shapes.Single());
        (image.X, image.Y, image.BoundRect.Width, image.BoundRect.Height).ShouldBe((31.5f, 28.25f, 48.5f, 40.25f));
        var png = LabelPreview.RenderShapePng(image, 203f)!.Value;
        using var stream = new MemoryStream(png.Png);
        using var bitmap = new Bitmap(stream);
        bitmap.GetPixel(flipX ? 39 : 8, flipY ? 32 : 7).A.ShouldBe((byte)255);
        bitmap.GetPixel(flipX ? 8 : 39, flipY ? 7 : 32).A.ShouldBe((byte)0);
    }

    [Fact]
    public void RotatedWindowTextUsesNativeRasterOffsetAndPersistsFontScale()
    {
        var (doc, e) = BuildDocument(EzpxShapeKind.WindowText);
        e.SetAttributeValue("Direction", "Angle90");
        e.SetAttributeValue("FontCmd", "Arial,24,B");
        var editor = EzpxEditor.Load(new MemoryStream(BytesOf(doc)));
        var shape = Assert.IsType<EzpxRasterShape>(editor.Template.Label.Shapes.Single());
        var before = LabelPreview.RenderShapePng(shape, 203f)!.Value;
        before.OffsetXDots.ShouldNotBe(0d);
        editor.Apply([new EzpxShapeEdit(0, Width: shape.BoundRect.Width * 1.5f,
            Height: shape.BoundRect.Height * 1.5f, FontScale: 1.5f)]);
        using var saved = new MemoryStream();
        editor.Save(saved);
        saved.Position = 0;
        var reopened = Assert.IsType<EzpxRasterShape>(EzpxReader.Load(saved).Label.Shapes.Single());
        reopened.Element!.Attribute("FontCmd")!.Value.ShouldBe("Arial,36,B");
        var after = LabelPreview.RenderShapePng(reopened, 203f)!.Value;
        after.WidthDots.ShouldBeGreaterThan(before.WidthDots);
        after.HeightDots.ShouldBeGreaterThan(before.HeightDots);
        after.OffsetXDots.ShouldNotBe(0d);
    }

    [Theory]
    [InlineData(2f, 3f)]
    [InlineData(111.25f, 34.75f)]
    [InlineData(1500f, 1200f)]
    public void ResizingKeepsPhysicalContourFieldsVerbatim(float width, float height)
    {
        var (rectDoc, rect) = BuildDocument(EzpxShapeKind.Rectangle);
        var (_, ellipse) = BuildDocument(EzpxShapeKind.Ellipse);
        rect.SetElementValue("HStroke", "4.0");
        rect.SetElementValue("VStroke", "8.0");
        ellipse.SetElementValue("Stroke", "16.0");
        ellipse.SetElementValue("DashStyle", "DashDot");
        ellipse.SetAttributeValue("bFill", true);
        rect.Parent!.Add(ellipse);
        var editor = EzpxEditor.Load(new MemoryStream(BytesOf(rectDoc)));
        editor.Apply([new EzpxShapeEdit(0, Width: width, Height: height), new EzpxShapeEdit(1, Width: width, Height: height)]);
        using var saved = new MemoryStream();
        editor.Save(saved);
        saved.Position = 0;
        var shapes = EzpxReader.Load(saved).Label.Shapes;
        var rectangle = Assert.IsType<EzpxRectangle>(shapes[0]);
        var oval = Assert.IsType<EzpxRasterShape>(shapes[1]);
        (rectangle.Width, rectangle.Height).ShouldBe((width, height));
        (oval.Width, oval.Height).ShouldBe((width, height));
        rectangle.Element!.Element("HStroke")!.Value.ShouldBe("4.0");
        rectangle.Element!.Element("VStroke")!.Value.ShouldBe("8.0");
        oval.Element!.Element("Stroke")!.Value.ShouldBe("16.0");
        var contour = LabelPreview.ReadEllipsePaint(oval);
        contour.StrokeDots.ShouldBe(16f);
        contour.DrawStroke.ShouldBeTrue();
        contour.Dashes.ShouldBe([3f, 1f, 1f, 1f]);
        using var tileStream = new MemoryStream(contour.HatchPng!);
        using var tile = new Bitmap(tileStream);
        (tile.Width, tile.Height).ShouldBe((8, 8));
        LabelPreview.RenderShapePng(oval, 203f).ShouldNotBeNull();
    }

    private static XDocument EmptyDocument()
    {
        return new XDocument(new XElement("PrintJob",
            new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi.NamespaceName!),
            new XElement("FormatVersion", 1),
            new XElement("Label", new XElement("qlabel")),
            new XElement("Setup", new XAttribute("LabelWidth", 50f), new XAttribute("LabelLength", 30f),
                new XElement("Dpi", 203))));
    }

    private static string TypeNameOf(EzpxShapeKind kind) => kind switch
    {
        EzpxShapeKind.Text => "Text",
        EzpxShapeKind.WindowText => "WindowText",
        EzpxShapeKind.BarCode => "BarCode",
        EzpxShapeKind.Line => "Line",
        EzpxShapeKind.Rectangle => "QRectangle",
        EzpxShapeKind.RectangleFill => "Line",
        EzpxShapeKind.Ellipse => "Ellipse",
        EzpxShapeKind.Image => "Image",
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    // ── Чтение фабричных объектов нашим портом ────────────────────────────────

    [Fact]
    public void Текст_принтера_читается_встроенным_шрифтом()
    {
        var template = ReadBack(EzpxShapeKind.Text);
        var shape = Assert.IsType<EzpxText>(template.Label.Shapes.Single());

        shape.X.ShouldBe(55.5f);
        shape.Y.ShouldBe(12.25f);
        shape.Data.ShouldBe("QLabel");
        shape.FontType.ShouldBe(FontSource.BuiltIn_Bitmap_Font);
        shape.IsUTF8.ShouldBeTrue();
        shape.BoundRect.X.ShouldBe(55.5f, "рамка нового Text сидит в той же точке, что X/Y");
    }

    [Fact]
    public void Текст_Windows_читается_как_растр()
    {
        var template = ReadBack(EzpxShapeKind.WindowText);
        var shape = Assert.IsType<EzpxRasterShape>(template.Label.Shapes.Single());

        shape.TypeName.ShouldBe("WindowText");
        shape.IsGraphic.ShouldBeTrue();
        shape.Data.ShouldBe("QLabel");
        // Проверка того же фильтра, что у печати: порт не откажется печатать новый объект.
        LabelPreview.RenderShapePng(shape, 203f).ShouldNotBeNull();
    }

    [Fact]
    public void Штрихкод_команда_Code39()
    {
        var template = ReadBack(EzpxShapeKind.BarCode);
        var shape = Assert.IsType<EzpxBarCode>(template.Label.Shapes.Single());

        shape.Symbology.ShouldBe(BarCodeType.Code39);
        shape.Height.ShouldBe(60f);
        shape.Data.ShouldBe("1234");
        // Командный путь: подпись встроенным шрифтом — растр не нужен.
        shape.IsRaster.ShouldBeFalse();
        // Канва рисует наш кодер — рендер обязан работать на фабричном объекте.
        LabelPreview.RenderShapePng(shape, 203f).ShouldNotBeNull();
    }

    [Fact]
    public void Линия_и_рамка_читаются_с_размерами()
    {
        var line = Assert.IsType<EzpxLine>(ReadBack(EzpxShapeKind.Line).Label.Shapes.Single());
        line.LineShape.ShouldBe(LineShape.HLine);
        line.Width.ShouldBe(80f);
        line.Height.ShouldBe(2.66067f, 0.00001f);
        line.Operation.ShouldBe('o');

        var rect = Assert.IsType<EzpxRectangle>(ReadBack(EzpxShapeKind.Rectangle).Label.Shapes.Single());
        rect.Width.ShouldBe(80f);
        rect.Height.ShouldBe(40f);
        rect.HStroke.ShouldBe(2.66067f, 0.00001f);
        rect.VStroke.ShouldBe(2.66067f, 0.00001f);
    }

    [Fact]
    public void Закрашенный_прямоугольник_это_линия_с_заливкой()
    {
        var line = Assert.IsType<EzpxLine>(ReadBack(EzpxShapeKind.RectangleFill).Label.Shapes.Single());
        line.LineShape.ShouldBe(LineShape.FillRect, "команда L печатает заливку всей площади");
        line.Width.ShouldBe(80f);
        line.Height.ShouldBe(40f);
    }

    [Fact]
    public void Эллипс_читается_и_рисуется_растром()
    {
        var template = ReadBack(EzpxShapeKind.Ellipse);
        var shape = Assert.IsType<EzpxRasterShape>(template.Label.Shapes.Single());

        shape.TypeName.ShouldBe("Ellipse");
        shape.Width.ShouldBe(80f);
        shape.Height.ShouldBe(40f);
        var raster = LabelPreview.RenderShapePng(shape, 203f);
        raster.ShouldNotBeNull("тот же код, что печать — EllipseBitmap");
        raster.Value.WidthDots.ShouldBe(80);
        raster.Value.HeightDots.ShouldBe(40);
    }

    [Fact]
    public void Картинка_с_BitmapCmd_читается_и_рисуется()
    {
        var template = ReadBack(EzpxShapeKind.Image);
        var shape = Assert.IsType<EzpxRasterShape>(template.Label.Shapes.Single());

        shape.TypeName.ShouldBe("Image");
        shape.Data.ShouldBe("");
        shape.BoundRect.Width.ShouldBe(20f, "рамка картинки — натуральный размер: пиксель = точка");
        shape.BoundRect.Height.ShouldBe(10f);
        var raster = LabelPreview.RenderShapePng(shape, 203f);
        raster.ShouldNotBeNull();
        raster.Value.WidthDots.ShouldBe(20);
        raster.Value.HeightDots.ShouldBe(10);
    }

    [Fact]
    public void Картинка_без_файла_не_создаётся()
    {
        Should.Throw<ArgumentException>(() => EzpxShapeFactory.Create(EzpxShapeKind.Image, 1f, 1f, 1, 7.99f));
    }

    // ── Файл фабрики живёт как файл GoLabel: правки и удаление через EzpxEditor ──

    [Theory]
    [InlineData(EzpxShapeKind.Text)]
    [InlineData(EzpxShapeKind.WindowText)]
    [InlineData(EzpxShapeKind.BarCode)]
    [InlineData(EzpxShapeKind.Line)]
    [InlineData(EzpxShapeKind.Rectangle)]
    [InlineData(EzpxShapeKind.RectangleFill)]
    [InlineData(EzpxShapeKind.Ellipse)]
    [InlineData(EzpxShapeKind.Image)]
    public void Добавление_и_правки_через_EzpxEditor(EzpxShapeKind kind)
    {
        var editor = EzpxEditor.Load(new MemoryStream(BytesOf(EmptyDocument()), writable: false));
        var element = EzpxShapeFactory.Create(kind, 55.5f, 12.25f, editor.NextShapeId(), editor.Template.Setup.DotsPerMm,
            kind == EzpxShapeKind.Image ? TinyPng() : null);

        int index = editor.AddShape(element);
        index.ShouldBe(0, "новый объект — в начало списка, как QLabel.Add у GoLabel");
        editor.Template.Label.Shapes[0].ShouldBeSameAs(editor.Template.Label.Shapes[index]);
        editor.AdjustNewShapeBounds(index); // Windows-ветка рамки растра; для «Текста» — no-op.

        editor.Apply([new EzpxShapeEdit(index, X: 10f, Y: 20f)]);
        using var saved = new MemoryStream();
        editor.Save(saved);

        var reloaded = EzpxEditor.Load(new MemoryStream(saved.ToArray(), writable: false));
        var shape = reloaded.Template.Label.Shapes[index];
        shape.TypeName.ShouldBe(TypeNameOf(kind));
        shape.X.ShouldBe(10f);
        shape.Y.ShouldBe(20f);

        // Удаление добавленного — файл остаётся корректным.
        reloaded.RemoveShape(index);
        using var saved2 = new MemoryStream();
        reloaded.Save(saved2);
        EzpxReader.Load(new MemoryStream(saved2.ToArray(), writable: false)).Label.Shapes.ShouldBeEmpty();
    }

    [Fact]
    public void Добавление_элемента_из_чужого_дерева_не_клонирует_молча()
    {
        // XElement.Add молча КЛОНИРУЕТ элемент с родителем (LINQ to XML): тогда правки через
        // Element уходят мимо сохранённого файла. AddShape обязан отвязать элемент первым.
        var (_, element) = BuildDocument(EzpxShapeKind.Text);
        var editor = EzpxEditor.Load(new MemoryStream(BytesOf(EmptyDocument()), writable: false));

        int index = editor.AddShape(element);
        editor.Apply([new EzpxShapeEdit(index, X: 10f)]);
        using var saved = new MemoryStream();
        editor.Save(saved);

        EzpxReader.Load(new MemoryStream(saved.ToArray(), writable: false))
            .Label.Shapes.Single().X.ShouldBe(10f);
    }

    [Fact]
    public void Идентификатор_нового_объекта_за_максимумом_файла()
    {
        var (doc, _) = BuildDocument(EzpxShapeKind.Text);
        doc.Root!.Descendants("Id").Single().Value = "41";
        var editor = EzpxEditor.Load(new MemoryStream(BytesOf(doc), writable: false));
        editor.NextShapeId().ShouldBe(42);
    }

    // ── Свойства текстового блока (верхняя панель П17.4) ─────────────────────

    [Fact]
    public void Правка_свойств_текста_меняет_атрибуты_и_FontCmd()
    {
        var editor = EzpxEditor.Load(new MemoryStream(BytesOf(EmptyDocument()), writable: false));
        int index = editor.AddShape(EzpxShapeFactory.Create(EzpxShapeKind.Text, 10f, 10f, editor.NextShapeId(), editor.Template.Setup.DotsPerMm));

        editor.Apply([new EzpxShapeEdit(index,
            TextAlign: "Center", Bold: true, FontFamily: "Impact", FontHeightPoints: 24f)]);
        using var saved = new MemoryStream();
        editor.Save(saved);

        var text = Assert.IsType<EzpxText>(
            EzpxReader.Load(new MemoryStream(saved.ToArray(), writable: false)).Label.Shapes.Single());
        text.TextAlign.ShouldBe(TextAlignment.Center);
        text.FontFamily.ShouldBe("Impact");
        text.FontHeight.ShouldBe(24f);
        text.Bold.ShouldBeTrue("стиль живёт в FontCmd и модельном поле одинаково");
        text.Italic.ShouldBeFalse();
        // FontCmd: семейство, прежний размер из FontCmd, буквы стиля — как читает GoLabel.
        var doc = XDocument.Load(new MemoryStream(saved.ToArray(), writable: false));
        var cmd = (string?)doc.Descendants().First(e =>
            (string?)e.Attribute(XName.Get("type", "http://www.w3.org/2001/XMLSchema-instance")) == "Text")
            .Attribute("FontCmd");
        cmd.ShouldBe("Impact,18,B");
    }

    // ── Пустой шаблон с нуля ──────────────────────────────────────────────────

    [Fact]
    public void Пустой_шаблон_читается_и_собирает_EZPL()
    {
        byte[] file;
        using (var stream = new MemoryStream())
        {
            EzpxTemplateFactory.Create(88f, 30f).Save(stream);
            file = stream.ToArray();
        }

        var template = EzpxReader.Load(new MemoryStream(file, writable: false));
        template.FormatVersion.ShouldBe(1);
        template.Setup.LabelWidth.ShouldBe(88f);
        template.Setup.MediaLengthToMm(template.Setup.LabelLength).ShouldBe(30f);
        template.Label.Shapes.ShouldBeEmpty();
        template.Setup.DotsPerMm.ShouldBeGreaterThan(0);

        // Задание из пустого шаблона собирается — шапка EZPL на месте.
        byte[] ezpl = new GoLabelDriver().Build(new MemoryStream(file, writable: false),
            new PrintValues { SerialDefaultsFromTemplate = true });
        var text = System.Text.Encoding.ASCII.GetString(ezpl);
        text.ShouldContain("^Q");
        text.ShouldContain("^W");
        text.ShouldContain("^L");
        text.TrimEnd().ShouldEndWith("E");
    }

    [Fact]
    public void В_пустой_шаблон_добавляется_объект_и_файл_остаётся_читаемым()
    {
        byte[] file;
        using (var stream = new MemoryStream())
        {
            EzpxTemplateFactory.Create(88f, 30f).Save(stream);
            file = stream.ToArray();
        }
        var editor = EzpxEditor.Load(new MemoryStream(file, writable: false));

        int index = editor.AddShape(EzpxShapeFactory.Create(EzpxShapeKind.Text, 8f, 8f, editor.NextShapeId(), editor.Template.Setup.DotsPerMm));
        using var saved = new MemoryStream();
        editor.Save(saved);

        var reloaded = EzpxReader.Load(new MemoryStream(saved.ToArray(), writable: false));
        var text = Assert.IsType<EzpxText>(reloaded.Label.Shapes.Single());
        text.X.ShouldBe(8f);
        reloaded.FormatVersion.ShouldBe(1);
    }
}
