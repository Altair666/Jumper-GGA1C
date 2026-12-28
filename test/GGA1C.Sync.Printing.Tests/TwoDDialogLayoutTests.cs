// Раскладка диалога 2D по образцу GoLabel2 и дерево «Содержание данных» (части ItemInfoList):
// проверяем порядок вкладок, покрытие всех полей на своих страницах без дублей, сериализацию частей
// в QL XML и их реальную подстановку в превью и данные печати (FillPrintingData). Всё в памяти.
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public class TwoDDialogLayoutTests
{
    private static readonly (string TypeName, EzpxShapeKind Kind, string SymTab)[] All =
    [
        ("QRCode", EzpxShapeKind.QrCode, "Символика"),
        ("DataMatrix", EzpxShapeKind.DataMatrix, "Символика штрих-кода"),
        ("Aztec", EzpxShapeKind.Aztec, "Символика"),
        ("Pdf417", EzpxShapeKind.Pdf417, "Символика штрих-кода"),
        ("MicroPdf417", EzpxShapeKind.MicroPdf417, "Символика"),
        ("CodaBlockF", EzpxShapeKind.CodaBlockF, "Символика"),
        ("DotCode", EzpxShapeKind.DotCode, "Символика"),
        ("HanXin", EzpxShapeKind.HanXin, "Символика"),
        ("MaxiCode", EzpxShapeKind.MaxiCode, "Символика штрих-кода"),
        ("GS1DataBar", EzpxShapeKind.Gs1DataBar, "Символика штрих-кода"),
        ("GS1Composite", EzpxShapeKind.Gs1Composite, "Символика"),
    ];

    private static EzpxEditor OpenWithKind(EzpxShapeKind kind, float x = 4, float y = 4)
    {
        var el = EzpxShapeFactory.Create(kind, x, y, 7, 8f);
        var doc = new XDocument(new XElement("PrintJob",
            new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi.NamespaceName!),
            new XElement("FormatVersion", 1),
            new XElement("Label", new XElement("qlabel", el)),
            new XElement("Setup", new XAttribute("LabelWidth", 80), new XAttribute("LabelLength", 60),
                new XElement("Dpi", 203))));
        using var ms = new MemoryStream();
        doc.Save(ms);
        ms.Position = 0;
        return EzpxEditor.Load(ms);
    }

    [Fact]
    public void DialogTabs_FollowGoLabelRuntimeOrder()
    {
        foreach (var (typeName, _, symTitle) in All)
        {
            var tabs = TwoDProperties.DialogTabs(typeName);
            tabs.First().ShouldBe(new TwoDDialogTab("sym", symTitle));
            tabs.Last().ShouldBe(new TwoDDialogTab("base", "Основные настройки"));
            if (typeName is "GS1DataBar" or "GS1Composite")
            {
                tabs.Count.ShouldBe(3);
                tabs[1].ShouldBe(new TwoDDialogTab("cap", "Текст"));
            }
            else
            {
                tabs.Count.ShouldBe(2);
            }
        }
    }

    [Fact]
    public void SymbologyPage_CoversEveryFieldOnceWithoutOrphans()
    {
        foreach (var (typeName, _, _) in All)
        {
            var fields = TwoDProperties.FieldsFor(typeName);
            var byKey = fields.ToDictionary(f => f.Key, StringComparer.Ordinal);
            var page = TwoDProperties.SymbologyPage(typeName);
            var placed = new List<string>();

            if (page.SampleAndSymbologyAbove)
                placed.Add("Symbology");

            foreach (var row in page.Rows)
            {
                switch (row.Kind)
                {
                    case "row":
                        placed.Add(row.Keys.Single());
                        row.Keys.Single().ShouldNotBe("LogoBase64");
                        break;
                    case "check":
                    case "checks":
                        foreach (var key in row.Keys)
                        {
                            byKey[key].Kind.ShouldBe(TwoDFieldKind.Bool, $"{typeName}.{key} должен быть флажком");
                            placed.Add(key);
                        }
                        break;
                    case "logo":
                        typeName.ShouldBe("QRCode");
                        break;
                    default:
                        throw new Xunit.Sdk.XunitException($"Неизвестный вид строки {row.Kind}");
                }
            }

            if (typeName is "GS1DataBar" or "GS1Composite")
            {
                placed.Add("CaptionAlignment"); // вкладка «Текст» → GroupAlignment
                if (typeName == "GS1DataBar") placed.Add("bBuiltinFont"); // вкладка «Текст» → Настройка шрифта
            }

            // bRemovePreZeroAndEmpty стоит на вкладке «Основные настройки» (как ChkRemovePreZeroAndEmpty в GoLabel).
            var expected = fields.Select(f => f.Key).Where(k => k != "bRemovePreZeroAndEmpty").OrderBy(x => x, StringComparer.Ordinal).ToArray();
            placed.Count.ShouldBe(placed.Distinct(StringComparer.Ordinal).Count(), $"{typeName}: поле встречается дважды");
            placed.OrderBy(x => x, StringComparer.Ordinal).ShouldBe(expected);

            foreach (var row in page.Rows)
                foreach (var key in row.Keys)
                    byKey.ContainsKey(key).ShouldBeTrue($"{typeName}: неизвестный ключ {key}");
        }
    }

    [Fact]
    public void RemovePreZeroAndEmpty_WritesChildElementAndModelFlag()
    {
        var editor = OpenWithKind(EzpxShapeKind.QrCode);
        var qr = (EzpxRasterShape)editor.Template.Label.Shapes[0];

        TwoDProperties.Apply(qr, new Dictionary<string, string> { ["bRemovePreZeroAndEmpty"] = "true" });

        qr.Element!.Element("bRemovePreZeroAndEmpty")!.Value.ShouldBe("true");
        qr.Element.Attribute("bRemovePreZeroAndEmpty").ShouldBeNull();
        qr.RemovePreZeroAndEmpty.ShouldBeTrue();
        TwoDProperties.Read(qr)["bRemovePreZeroAndEmpty"].ShouldBe("true");
    }

    [Fact]
    public void Apply_SameValuesTwice_DoesNotMarkDocumentChanged()
    {
        var editor = OpenWithKind(EzpxShapeKind.QrCode);
        var qr = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        var patch = new Dictionary<string, string>
        {
            ["Multiple"] = "6",
            ["bRemovePreZeroAndEmpty"] = "true",
            ["TextEncoding"] = "1251",
        };
        TwoDProperties.Apply(qr, patch);
        editor.HasXmlChanges.ShouldBeTrue();

        using var ms = new MemoryStream();
        editor.Save(ms);
        ms.Position = 0;
        var reopened = EzpxEditor.Load(ms);
        reopened.HasXmlChanges.ShouldBeFalse();
        TwoDProperties.Apply(reopened.Template.Label.Shapes[0], patch);
        reopened.HasXmlChanges.ShouldBeFalse();
    }

    [Fact]
    public void DataParts_SplitComposeAndValidate_RoundTrip()
    {
        const string raw = "SN-^F00-^C01^D%y^T";
        var parts = BarcodeDataParts.Split(raw);
        parts.Select(p => p.Kind).ShouldBe(new[] { 1, 5, 1, 2, 6, 7 });
        BarcodeDataParts.Compose(parts).ShouldBe(raw);

        var editor = OpenWithKind(EzpxShapeKind.QrCode);
        var label = editor.Template.Label;
        var qr = (EzpxRasterShape)label.Shapes[0];

        Should.Throw<InvalidOperationException>(() =>
            BarcodeDataParts.Validate(label, qr, Enumerable.Range(0, 65).Select(_ => new BarcodeDataPart(1, "a")).ToArray()));
        Should.Throw<InvalidOperationException>(() =>
            BarcodeDataParts.Validate(label, qr, [new BarcodeDataPart(3, "^V99")]));
        Should.Throw<InvalidOperationException>(() =>
            BarcodeDataParts.Validate(label, qr, [new BarcodeDataPart(6, "2026-12-28")]));
    }

    [Fact]
    public void DataParts_ComposeIntoPreviewAndPrintingData()
    {
        var editor = OpenWithKind(EzpxShapeKind.QrCode);
        var label = editor.Template.Label;
        var qr = (EzpxRasterShape)label.Shapes[0];
        var parts = new[] { new BarcodeDataPart(1, "LOT"), new BarcodeDataPart(5, "^F00") };

        BarcodeDataParts.WriteXml(qr, parts, "LOT^F00", null, null, true);

        qr.ItemInfoCount.ShouldBe(2);
        qr.Element!.Element("ItemInfoList")!.Elements("Item").Count().ShouldBe(2);
        editor.HasXmlChanges.ShouldBeTrue();

        IReadOnlyList<object?> record = new object?[] { "B-77" };
        var job = new EzplJob(editor.Template, new PrintValues());
        job.PreviewComposedBarcode(qr, record).ShouldBe("LOTB-77");
        qr.Element.Element("Data")!.Value = "LOT^F00";
        qr.Data = "LOT^F00";
        LabelPreview.RenderShapePng(qr, editor.Template.Setup.Dpi, editor.Template, record).ShouldNotBeNull();

        var values = job.PreviewPartValues(qr, record);
        values.Length.ShouldBe(2);
        values[0].ShouldBeNull();
        values[1].ShouldBe("B-77");

        // Без строки буфера ^F00 не подставляется и растр не рисуется (рамка остаётся доступной).
        LabelPreview.RenderShapePng(qr, editor.Template.Setup.Dpi, editor.Template, null).ShouldBeNull();
    }
}
