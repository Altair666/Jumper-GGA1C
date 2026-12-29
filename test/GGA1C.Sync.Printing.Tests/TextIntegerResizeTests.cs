using System.Globalization;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Fonts;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

/// <summary>
/// 1.0.41: «Текст» принтера меняет FontHeight и FontWidth только целыми значениями без FontScale,
/// а BoundRect в модели и XML пересчитывается по итоговым значениям обоих параметров.
/// </summary>
public class TextIntegerResizeTests
{
    private static EzpxEditor EditorWithText(string fontType, int fh, int fw, string extraAttrs = "") => EzpxEditor.Load(
        new MemoryStream(System.Text.Encoding.UTF8.GetBytes($"""
            <PrintJob xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
              <FormatVersion>1</FormatVersion>
              <Label><qlabel>
                <GraphicShape xsi:type="Text" X="10" Y="20" TextAlign="Left" Direction="Angle0" FontCmd="Arial,{fh}" FontType="{fontType}" FontHeight="{fh}" FontWidth="{fw}" {extraAttrs}>
                  <BoundRect><X>10</X><Y>20</Y><Width>50</Width><Height>20</Height></BoundRect>
                  <Data>Integer resize</Data>
                </GraphicShape>
              </qlabel></Label>
              <Setup LabelWidth="100" LabelLength="80"><Dpi>203</Dpi></Setup>
            </PrintJob>
            """)));

    private static XDocument SavedDoc(EzpxEditor editor)
    {
        using var ms = new MemoryStream();
        editor.Save(ms);
        ms.Position = 0;
        return XDocument.Load(ms);
    }

    private static XElement SavedTextNode(EzpxEditor editor) => SavedDoc(editor)
        .Descendants("GraphicShape").Single(e => (string?)e.Attribute("FontType") != null);

    [Fact]
    public void TTF_нормальное_соотношение_сохраняет_целые_пункты_без_FontScale()
    {
        var editor = EditorWithText("TrueType_Font", 20, 20);
        editor.Apply([new EzpxShapeEdit(0, X: 30f, FontHeightPoints: 28f,
            TextProperties: new Dictionary<string, string> { ["FontWidth"] = "28" })]);

        var node = SavedTextNode(editor);
        node.Attribute("FontHeight")!.Value.ShouldBe("28");
        node.Attribute("FontWidth")!.Value.ShouldBe("28");

        var text = editor.Template.Label.Shapes[0].ShouldBeOfType<EzpxText>();
        text.FontHeight.ShouldBe(28f);
        text.FontWidth.ShouldBe(28f);
        AssertBoundRectMatchesMetrics(text, editor.Template.Setup.Dpi);
    }

    [Fact]
    public void TTF_настраиваемое_соотношение_меняет_оси_независимо_и_BoundRect_по_итоговой_ширине()
    {
        var editor = EditorWithText("TrueType_Font", 10, 10);
        editor.Apply([new EzpxShapeEdit(0, FontHeightPoints: 30f,
            TextProperties: new Dictionary<string, string> { ["FontWidth"] = "7" })]);

        var text = editor.Template.Label.Shapes[0].ShouldBeOfType<EzpxText>();
        text.FontHeight.ShouldBe(30f);
        text.FontWidth.ShouldBe(7f);

        var node = SavedTextNode(editor);
        node.Attribute("FontHeight")!.Value.ShouldBe("30");
        node.Attribute("FontWidth")!.Value.ShouldBe("7");
        AssertBoundRectMatchesMetrics(text, editor.Template.Setup.Dpi);

        // Ширина BoundRect должна быть именно от FontWidth = 7, а не от прежних 10 (порядок SyncBoundRect).
        if (OperatingSystem.IsWindows() && TextCanvasLayout.Measure(text, editor.Template.Setup.Dpi) is { } mNew)
        {
            text.BoundRect.Width.ShouldBe(mNew.WorldWidth, 0.05f);
            text.FontWidth = 10f;
            var mOld = TextCanvasLayout.Measure(text, editor.Template.Setup.Dpi)!.Value;
            text.FontWidth = 7f;
            mNew.WorldWidth.ShouldNotBe(mOld.WorldWidth);
        }
    }

    [Fact]
    public void Встроенный_шрифт_принимает_независимые_целые_множители()
    {
        var editor = EditorWithText("BuiltIn_Bitmap_Font", 2, 2);
        editor.Apply([new EzpxShapeEdit(0, FontHeightPoints: 4f,
            TextProperties: new Dictionary<string, string> { ["FontWidth"] = "3" })]);

        var text = editor.Template.Label.Shapes[0].ShouldBeOfType<EzpxText>();
        text.FontHeight.ShouldBe(4f);
        text.FontWidth.ShouldBe(3f);
        AssertBoundRectMatchesMetrics(text, editor.Template.Setup.Dpi);

        if (OperatingSystem.IsWindows())
        {
            var bm = TextCanvasLayout.Measure(text, editor.Template.Setup.Dpi);
            bm.ShouldNotBeNull();
            bm!.Value.ScaleX.ShouldBe(3f, 1e-5f);
            bm.Value.ScaleY.ShouldBe(4f, 1e-5f);
        }

        using var ms = new MemoryStream();
        editor.Save(ms);
        ms.Position = 0;
        var reloaded = EzpxReader.Load(ms).Label.Shapes[0].ShouldBeOfType<EzpxText>();
        reloaded.FontHeight.ShouldBe(4f);
        reloaded.FontWidth.ShouldBe(3f);
    }

    [Fact]
    public void TTF_TextMetrics_совпадают_с_формулами_previewScales_на_канве()
    {
        var editor = EditorWithText("TrueType_Font", 20, 20);
        editor.Apply([new EzpxShapeEdit(0, FontHeightPoints: 30f,
            TextProperties: new Dictionary<string, string> { ["FontWidth"] = "15" })]);

        var text = editor.Template.Label.Shapes[0].ShouldBeOfType<EzpxText>();
        if (OperatingSystem.IsWindows())
        {
            var tm = TextCanvasLayout.Measure(text, editor.Template.Setup.Dpi);
            tm.ShouldNotBeNull();
            float emExpected = Math.Max(1f, (float)Math.Round(editor.Template.Setup.Dpi / 72f * 30f, MidpointRounding.ToEven));
            tm!.Value.Em.ShouldBe(emExpected, 1e-4f);
            tm.Value.ScaleX.ShouldBe(15f / 30f, 1e-5f);
            tm.Value.ScaleY.ShouldBe(1f, 1e-5f);
        }

        using var ms = new MemoryStream();
        editor.Save(ms);
        ms.Position = 0;
        var reloaded = EzpxReader.Load(ms).Label.Shapes[0].ShouldBeOfType<EzpxText>();
        reloaded.FontHeight.ShouldBe(30f);
        reloaded.FontWidth.ShouldBe(15f);
    }

    private static void AssertBoundRectMatchesMetrics(EzpxText text, float dpi)
    {
        if (!OperatingSystem.IsWindows() || TextCanvasLayout.Measure(text, dpi) is not { } m) return;
        text.BoundRect.Width.ShouldBe(m.WorldWidth, 0.05f);
        text.BoundRect.Height.ShouldBe(m.WorldHeight, 0.05f);
        var b = text.Element!.Element("BoundRect")!;
        float.Parse(b.Element("Width")!.Value, CultureInfo.InvariantCulture).ShouldBe(text.BoundRect.Width, 0.01f);
        float.Parse(b.Element("Height")!.Value, CultureInfo.InvariantCulture).ShouldBe(text.BoundRect.Height, 0.01f);
    }
}
