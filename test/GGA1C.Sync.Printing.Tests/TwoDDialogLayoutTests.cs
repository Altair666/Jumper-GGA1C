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
            if (typeName is "QRCode" or "DataMatrix")
            {
                tabs.Count.ShouldBe(3);
                tabs[1].ShouldBe(new TwoDDialogTab("dl", "Цифровая ссылка"));
            }
            else if (typeName is "GS1DataBar" or "GS1Composite")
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
                        foreach (var key in row.Keys)
                        {
                            byKey[key].Kind.ShouldBe(TwoDFieldKind.Bool, $"{typeName}.{key} должен быть флажком");
                            placed.Add(key);
                        }
                        break;
                    case "switches":
                        foreach (var key in row.Keys)
                        {
                            byKey[key].Kind.ShouldBe(TwoDFieldKind.Bool, $"{typeName}.{key} должен быть переключателем");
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
                if (typeName is "GS1DataBar" or "GS1Composite") placed.Add("bBuiltinFont"); // вкладка «Текст» → Настройка шрифта
            }

            // bRemovePreZeroAndEmpty и bReplaceSpecialCharFromDB стоят на вкладке «Основные настройки».
            var expected = fields.Select(f => f.Key)
                .Where(k => k is not ("bRemovePreZeroAndEmpty" or "bReplaceSpecialCharFromDB" or "CenterOnPrint"))
                .OrderBy(x => x, StringComparer.Ordinal).ToArray();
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

    [Fact]
    public void SwitchAndBasicFields_MatchGoLabelPlacementAndLabels()
    {
        foreach (var typeName in new[] { "QRCode", "DataMatrix" })
        {
            var page = TwoDProperties.SymbologyPage(typeName);
            page.Rows.Where(r => r.Kind == "switches").SelectMany(r => r.Keys).OrderBy(x => x, StringComparer.Ordinal)
                .ShouldBe(new[] { "DigitalLink", "bGS1" });
            var dl = TwoDProperties.FieldsFor(typeName).Single(f => f.Key == "DigitalLink");
            dl.Label.ShouldBe("GS1 Digital Link");
            dl.Hint.ShouldBeNull();
            var align = TwoDProperties.FieldsFor(typeName).Single(f => f.Key == "CaptionAlignment");
            align.Hint.ShouldNotBeNullOrEmpty();
        }

        TwoDProperties.FieldsFor("QRCode").Single(f => f.Key == "bGS1").Label.ShouldBe("GS1 QR Code");
        TwoDProperties.FieldsFor("DataMatrix").Single(f => f.Key == "bGS1").Label.ShouldBe("GS1 DataMatrix");

        foreach (var (typeName, _, _) in All)
        {
            var fields = TwoDProperties.FieldsFor(typeName);
            var remove = fields.Single(f => f.Key == "bRemovePreZeroAndEmpty");
            remove.Label.ShouldBe("без проб/0");
            remove.AsElement.ShouldBeTrue();

            bool expectedToAscii = typeName is "Aztec" or "Pdf417" or "DataMatrix" or "QRCode" or "MicroPdf417";
            fields.Count(f => f.Key == "bReplaceSpecialCharFromDB").ShouldBe(expectedToAscii ? 1 : 0, typeName);
            if (expectedToAscii)
            {
                var ascii = fields.Single(f => f.Key == "bReplaceSpecialCharFromDB");
                ascii.Label.ShouldBe("Преобразование <XX> в базе данных в символы ASCII");
                ascii.AsElement.ShouldBeTrue();
                ascii.InPanel.ShouldBeFalse();
            }
        }
    }

    [Fact]
    public void QrOptionCaptions_MatchGoLabelNames()
    {
        var fields = TwoDProperties.FieldsFor("QRCode").ToDictionary(f => f.Key);
        fields["QrcodeVersion"].EffectiveOptions(new Dictionary<string, string> { ["Type"] = "1" })[0]
            .ShouldBe(new TwoDFieldOption("0", "Авто"));
        fields["Mask"].Options.First(o => o.Value == "8").Caption.ShouldBe("Авто");
        fields["Type"].Options.First(o => o.Value == "1").Caption.ShouldBe("QR Code");
        fields["Mode"].Options.First(o => o.Value == "Auto").Caption.ShouldBe("Смешанный");
        fields["ErrorCorrectionLevel"].Options.Select(o => o.Caption)
            .ShouldBe(new[] { "Low - 7%", "Medium - 15%", "Medium High - 25%", "High - 30%" });
        fields["ErrorCorrectionLevel"].EffectiveOptions(new Dictionary<string, string> { ["Type"] = "3" })
            .Select(o => o.Value).ShouldBe(new[] { "L", "M", "Q" });
    }

    [Fact]
    public void Gs1AndDigitalLinkSwitches_AreMutuallyExclusive()
    {
        var props = new Dictionary<string, string> { ["Type"] = "1", ["bGS1"] = "true", ["DigitalLink"] = "false" };
        var dlOn = TwoDProperties.WithValue("QRCode", props, "DigitalLink", "true");
        dlOn["DigitalLink"].ShouldBe("true");
        dlOn["bGS1"].ShouldBe("false");

        var gs1Back = TwoDProperties.WithValue("QRCode", dlOn, "bGS1", "true");
        gs1Back["bGS1"].ShouldBe("true");
        gs1Back["DigitalLink"].ShouldBe("false");
    }

    [Fact]
    public void ReplaceSpecialCharFromDb_SerializesAsElementAndConvertsTokens()
    {
        var editor = OpenWithKind(EzpxShapeKind.QrCode);
        var qr = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        TwoDProperties.Apply(qr, new Dictionary<string, string> { ["bReplaceSpecialCharFromDB"] = "true" });

        qr.Element!.Element("bReplaceSpecialCharFromDB")!.Value.ShouldBe("true");
        qr.Element.Attribute("bReplaceSpecialCharFromDB").ShouldBeNull();
        qr.ReplaceSpecialCharFromDB.ShouldBeTrue();
        TwoDProperties.Read(qr)["bReplaceSpecialCharFromDB"].ShouldBe("true");

        const string raw = "<FNC1><GS>A<BEL><CR><SOH><HT><LF><ESC><FS><RS><US><DEL><FNC2><FNC3><FNC4>";
        SpecialCharConverter.Convert(raw).ShouldBe(
            "Ê\u001dA\a\r\u0001\t\n\u001b\u001c\u001e\u001f\u007fÅÄÉ");
        SpecialCharConverter.Convert("<<US>").ShouldBe("\u001f");

        qr.Element.SetElementValue("Data", "^F00");
        qr.Data = "^F00";
        var job = new EzplJob(editor.Template, new PrintValues());
        IReadOnlyList<object?> record = new object?[] { "<FNC1><GS><US>" };
        job.PreviewComposedBarcode(qr, record).ShouldBe("Ê\u001d\u001f");

        TwoDProperties.Apply(qr, new Dictionary<string, string> { ["bReplaceSpecialCharFromDB"] = "false" });
        qr.ReplaceSpecialCharFromDB.ShouldBeFalse();
        job.PreviewComposedBarcode(qr, record).ShouldBe("<FNC1><GS><US>");
    }

    [Fact]
    public void DigitalLinkBuilder_GeneratesAndParsesLikeGoLabel()
    {
        DigitalLinkBuilder.PrimaryKeys.Count.ShouldBe(21);
        DigitalLinkBuilder.PrimaryKeys.ShouldContain(x => x.Code == "01" && x.Caption == "(01) Global Trade Item Number (GTIN)");

        var attrs = new (string Key, string Value)[] { ("17", "251231"), ("", ""), ("99", "x"), ("10", "ignored") };
        string uri = DigitalLinkBuilder.Generate("https://id.gs1.org/", "01", "04601234567893",
            "VAR1", "LOT7", "SN9", "ignored254", attrs);
        uri.ShouldBe("https://id.gs1.org/01/04601234567893/22/VAR1/10/LOT7/21/SN9?17=251231");

        var parsed = DigitalLinkBuilder.Parse(uri);
        parsed.Resolver.ShouldBe("https://id.gs1.org");
        parsed.AiCode.ShouldBe("01");
        parsed.Primary.ShouldBe("04601234567893");
        parsed.Ai22.ShouldBe("VAR1");
        parsed.Ai10.ShouldBe("LOT7");
        parsed.Ai21.ShouldBe("SN9");
        parsed.Attrs[0].ShouldBe(("17", "251231"));
        parsed.CanGenerate.ShouldBeTrue();
        DigitalLinkBuilder.Generate(parsed.Resolver, parsed.AiCode, parsed.Primary, parsed.Ai22,
            parsed.Ai10, parsed.Ai21, parsed.Ai254, parsed.Attrs).ShouldBe(uri);

        string uri414 = DigitalLinkBuilder.Generate("http://example.org/res", "414", "0037000000100",
            "22x", "10x", "21x", "ext9", []);
        uri414.ShouldBe("http://example.org/res/414/0037000000100/254/ext9");
        var p414 = DigitalLinkBuilder.Parse(uri414);
        p414.AiCode.ShouldBe("414");
        p414.Primary.ShouldBe("0037000000100");
        p414.Ai254.ShouldBe("ext9");
        DigitalLinkBuilder.HasKeyQualifiers("414").ShouldBeTrue();
        DigitalLinkBuilder.HasKeyQualifiers("01").ShouldBeTrue();
        DigitalLinkBuilder.HasKeyQualifiers("00").ShouldBeFalse();

        var plain = DigitalLinkBuilder.Parse("1234");
        plain.Resolver.ShouldBe("https://example.com");
        plain.AiCode.ShouldBe("01");
        plain.Primary.ShouldBe("");
        DigitalLinkBuilder.Generate(plain.Resolver, plain.AiCode, plain.Primary, "", "", "", "", plain.Attrs)
            .ShouldBe("https://example.com/01/");

        var empty = DigitalLinkBuilder.Parse("");
        empty.CanGenerate.ShouldBeFalse();

        DigitalLinkBuilder.MaxLengthOf("01").ShouldBe(14);
        DigitalLinkBuilder.MaxLengthOf("22").ShouldBe(29);
        DigitalLinkBuilder.MaxLengthOf("255").ShouldBe(100);
        DigitalLinkBuilder.IsLengthValid("01", "123").ShouldBeFalse();
        DigitalLinkBuilder.IsLengthValid("01", "04601234567893").ShouldBeTrue();
        DigitalLinkBuilder.IsLengthValid("01", "").ShouldBeTrue();

        DigitalLinkBuilder.Sanitize("01", "04a6b1234567893xyz").ShouldBe("0461234567893");
        DigitalLinkBuilder.Sanitize("253", "ABC-12a").ShouldBe("ABC12a");
        DigitalLinkBuilder.Sanitize("10", "LOT-1!").ShouldBe("LOT-1!");
        DigitalLinkBuilder.Sanitize("01", "^F00-12").ShouldBe("^F00-12");
        DigitalLinkBuilder.SanitizeKey("17a-").ShouldBe("17");
        DigitalLinkBuilder.IsResolverValid("https://example.com").ShouldBeTrue();
        DigitalLinkBuilder.IsResolverValid("ftp://example.com").ShouldBeFalse();

        var a0 = new (string Key, string Value)[] { ("17", "25"), ("", ""), ("99", "1"), ("10", "x") };
        DigitalLinkBuilder.IsAttrRowEnabled(0, a0).ShouldBeTrue();
        DigitalLinkBuilder.IsAttrRowEnabled(1, a0).ShouldBeTrue();
        DigitalLinkBuilder.IsAttrRowEnabled(2, a0).ShouldBeFalse();
        DigitalLinkBuilder.IsAttrRowEnabled(3, a0).ShouldBeFalse();
        var a3 = new (string Key, string Value)[] { ("17", "25"), ("10", "L1"), ("21", "S1"), ("", "") };
        DigitalLinkBuilder.IsAttrRowEnabled(3, a3).ShouldBeTrue();
    }
}
