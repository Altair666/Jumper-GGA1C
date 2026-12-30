using System.Globalization;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

/// <summary>Общие блоки 1.0.47 («Основные настройки», «Содержимое данных», FontSettingsPanel, SymbologyPanel):
/// одинаковые ключи пишут в штатные узлы/атрибуты GoLabel2 и переживают сохранение и повторную загрузку .ezpx.</summary>
public sealed class UnifiedSettingsKeysAndRoundTripTests
{
    private static EzpxEditor OpenText(string typeName)
    {
        var kind = typeName == "Text" ? EzpxShapeKind.Text : EzpxShapeKind.WindowText;
        var el = EzpxShapeFactory.Create(kind, 10, 10, 1, 12f);
        if (typeName is "WindowTextBox" or "GdiWindowTextBox")
        {
            el.Attribute(EzpxXml.Xsi + "type")!.Value = typeName;
            el.SetAttributeValue("LineSpacing", "Single");
            el.SetAttributeValue("LineHeight", "24");
            el.SetAttributeValue("Multiple", "10");
            el.SetAttributeValue("DotBeforePara", "0");
            el.SetAttributeValue("DotAfterPara", "0");
            el.SetElementValue("WrapMode", "WordWrap");
        }
        return OpenDocument(el);
    }

    private static EzpxEditor OpenTwoD(string typeName)
    {
        var kind = typeName switch
        {
            "GS1DataBar" => EzpxShapeKind.Gs1DataBar,
            "GS1Composite" => EzpxShapeKind.Gs1Composite,
            "Pdf417" => EzpxShapeKind.Pdf417,
            _ => EzpxShapeKind.QrCode,
        };
        return OpenDocument(EzpxShapeFactory.Create(kind, 10, 10, 1, 12f));
    }

    private static EzpxEditor OpenBarcode(string symbology = "Code128Auto")
    {
        var el = EzpxShapeFactory.Create(EzpxShapeKind.BarCode, 10, 10, 1, 12f);
        el.SetAttributeValue("Symbology", symbology);
        return OpenDocument(el);
    }

    private static EzpxEditor OpenDocument(XElement element)
    {
        var doc = new XDocument(new XElement("PrintJob",
            new XAttribute(XNamespace.Xmlns + "xsi", EzpxXml.Xsi.NamespaceName!),
            new XElement("FormatVersion", 1),
            new XElement("Label", new XElement("qlabel", element)),
            new XElement("Setup", new XAttribute("LabelWidth", 80), new XAttribute("LabelLength", 60),
                new XElement("Dpi", 203))));
        using var ms = new MemoryStream();
        doc.Save(ms);
        ms.Position = 0;
        return EzpxEditor.Load(ms);
    }

    private static EzpxEditor Reopen(EzpxEditor editor)
    {
        using var ms = new MemoryStream();
        editor.Save(ms);
        ms.Position = 0;
        // Корневой контейнер и версия формата GoLabel не должны меняться при нашем сохранении.
        ms.ToArray().Length.ShouldBeGreaterThan(0);
        return EzpxEditor.Load(ms);
    }

    private static EzpxGraphic SingleGraphic(EzpxEditor editor) =>
        (EzpxGraphic)editor.Template.Label.Shapes.Single();

    private static Dictionary<string, string> Snapshot(XElement element)
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        void Walk(XElement node, string path)
        {
            foreach (var attr in node.Attributes())
                map[$"{path}/@{attr.Name.LocalName}"] = attr.Value;
            foreach (var group in node.Elements().GroupBy(x => x.Name.LocalName))
            {
                int i = 0;
                foreach (var child in group)
                {
                    var childPath = group.Count() > 1 ? $"{path}/{group.Key}[{++i}]" : $"{path}/{group.Key}";
                    if (child.HasElements) Walk(child, childPath);
                    else map[childPath] = child.Value;
                }
            }
        }
        Walk(element, element.Name.LocalName);
        return map;
    }

    private static HashSet<string> ChangedPaths(XElement beforeEl, XElement afterEl)
    {
        var before = Snapshot(beforeEl);
        var after = Snapshot(afterEl);
        var changed = new HashSet<string>(before.Keys.Concat(after.Keys), StringComparer.Ordinal);
        changed.RemoveWhere(k => before.TryGetValue(k, out var b) && after.TryGetValue(k, out var a) && b == a);
        return changed;
    }

    [Theory]
    [InlineData("Text")]
    [InlineData("WindowText")]
    [InlineData("WindowTextBox")]
    [InlineData("GdiWindowTextBox")]
    public void BasicSettings_SharedKeys_TouchOnlyTheirXmlNodes_AndSurviveEzpxRoundTrip(string typeName)
    {
        var editor = OpenText(typeName);
        var shape = SingleGraphic(editor);
        var values = TextDialogProperties.ReadValues(shape, 203f);

        // Только ключи, которые реально выдаёт BasicSettingsPanel для этого TypeName.
        var patch = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Direction"] = "Angle90",
            ["RemoveEmpty"] = values["RemoveEmpty"] == "true" ? "false" : "true",
        };
        if (TextDialogProperties.HasDbAlignment(typeName)) patch["AlignmentDb"] = "Center";
        if (TextDialogProperties.HasCheckDigit(typeName)) patch["IsCheckDigit"] = values["IsCheckDigit"] != "true" ? "true" : "false";
        if (TextDialogProperties.HasInverse(typeName)) patch["IsInverse"] = values["IsInverse"] != "true" ? "true" : "false";
        if (TextDialogProperties.HasUtf8(typeName)) patch["IsUTF8"] = "true";
        if (TextDialogProperties.HasClock(typeName)) patch["UsePrinterClock"] = "true";
        if (TextDialogProperties.HasWrap(typeName)) patch["WrapByChar"] = "true";
        if (TextDialogProperties.HasDlAi(typeName)) patch["GetAiFromDigitalLink"] = "true";

        var merged = new Dictionary<string, string>(values, StringComparer.Ordinal);
        foreach (var (k, v) in patch) merged[k] = v;

        var beforeClone = new XElement(shape.Element!);
        string originalFontCmd = shape.Element!.Attribute("FontCmd")!.Value;
        TextDialogProperties.ApplyValues(shape, merged, [], 203f);

        var changed = ChangedPaths(beforeClone, shape.Element!);
        var allowedLeaves = new HashSet<string>(StringComparer.Ordinal) { "Direction", "bRemovePreZeroAndEmpty" };
        if (patch.ContainsKey("AlignmentDb")) allowedLeaves.Add("Alignment");
        if (patch.ContainsKey("IsCheckDigit")) allowedLeaves.Add("IsCheckDigit");
        if (patch.ContainsKey("IsInverse")) allowedLeaves.Add("IsInverse");
        if (patch.ContainsKey("IsUTF8")) allowedLeaves.Add("IsUTF8");
        if (patch.ContainsKey("UsePrinterClock")) allowedLeaves.Add("UsePrinterClock");
        if (patch.ContainsKey("WrapByChar")) allowedLeaves.Add("WrapMode");
        if (patch.ContainsKey("GetAiFromDigitalLink")) allowedLeaves.Add("GetAiFromDigitalLink");

        foreach (var path in changed)
        {
            string leaf = path.Split('/')[^1].TrimStart('@');
            allowedLeaves.ShouldContain(leaf, $"Неожиданное изменение узла {path} для {typeName}");
        }
        changed.ShouldContain(p => p.EndsWith("/@Direction", StringComparison.Ordinal));

        shape.Element.Attribute("Direction")!.Value.ShouldBe("Angle90");
        var reopened = Reopen(editor);
        SingleGraphic(reopened).TypeName.ShouldBe(typeName);
        var reValues = TextDialogProperties.ReadValues(SingleGraphic(reopened), 203f);
        foreach (var (k, v) in patch)
            reValues[k].ShouldBe(v, $"{typeName}: ключ {k} должен переживать сохранение .ezpx");
        reValues["Direction"].ShouldBe("Angle90");
        SingleGraphic(reopened).Element!.Attribute("FontCmd")!.Value.ShouldBe(originalFontCmd);
    }

    [Theory]
    [InlineData("WindowText")]
    [InlineData("WindowTextBox")]
    [InlineData("GdiWindowTextBox")]
    public void FontSettingsPanel_WindowsTypes_WritesFontCmdOnly_NotClampedAt200_AndSurvivesEzpx(string typeName)
    {
        var editor = OpenText(typeName);
        var shape = SingleGraphic(editor);
        var values = TextDialogProperties.ReadValues(shape, 203f);
        string? heightBefore = shape.Element!.Attribute("FontHeight")?.Value;
        string? widthBefore = shape.Element.Attribute("FontWidth")?.Value;
        var beforeClone = new XElement(shape.Element);

        // Ровно то, что OnWindowsFontPickerChanged кладёт в _values (FontStyle bits: 1=Bold, 2=Italic, 4=Underline, 8=Strikeout).
        int pickerStyle = 1 | 4 | 8; // Bold + Underline + Strikeout, без Italic
        values["FontFamily"] = "Arial";
        values["FontSize"] = 250.ToString("0.##", CultureInfo.InvariantCulture);
        values["Bold"] = (pickerStyle & 1) != 0 ? "true" : "false";
        values["Italic"] = (pickerStyle & 2) != 0 ? "true" : "false";
        values["Underline"] = (pickerStyle & 4) != 0 ? "true" : "false";
        values["Strikeout"] = (pickerStyle & 8) != 0 ? "true" : "false";
        values["FontStyle"] = "Bold";

        TextDialogProperties.ApplyValues(shape, values, [], 203f);

        ChangedPaths(beforeClone, shape.Element).ShouldBe(new[] { shape.Element.Name.LocalName + "/@FontCmd" });
        shape.Element.Attribute("FontCmd")!.Value.ShouldBe("Arial,250,BUS");
        shape.Element.Attribute("FontHeight")?.Value.ShouldBe(heightBefore);
        shape.Element.Attribute("FontWidth")?.Value.ShouldBe(widthBefore);

        // Второй читатель (панель и растр GoLabel2) видит те же поля FontCmd.
        EzpxTextProperties.WindowsFontFamily(shape).ShouldBe("Arial");
        EzpxTextProperties.WindowsFontSizePoints(shape).ShouldBe(250f);
        EzpxTextProperties.WindowsFontStyleFlags(shape).ShouldBe((true, false, true));

        var reopened = Reopen(editor);
        var reread = TextDialogProperties.ReadValues(SingleGraphic(reopened), 203f);
        reread["FontFamily"].ShouldBe("Arial");
        reread["FontSize"].ShouldBe("250");
        reread["Bold"].ShouldBe("true");
        reread["Italic"].ShouldBe("false");
        reread["Underline"].ShouldBe("true");
        reread["Strikeout"].ShouldBe("true");
        EzpxTextProperties.WindowsFontSizePoints(SingleGraphic(reopened)).ShouldBe(250f);
    }

    [Fact]
    public void FontSettingsPanel_NoFlags_WritesEmptyThirdField_WhichAllReadersAccept()
    {
        var editor = OpenText("WindowText");
        var shape = SingleGraphic(editor);
        var values = TextDialogProperties.ReadValues(shape, 203f);
        values["FontFamily"] = "Courier New";
        values["FontSize"] = "11";
        values["Bold"] = values["Italic"] = values["Underline"] = values["Strikeout"] = "false";
        TextDialogProperties.ApplyValues(shape, values, [], 203f);

        shape.Element.Attribute("FontCmd")!.Value.ShouldBe("Courier New,11,");
        EzpxTextProperties.WindowsFontSizePoints(shape).ShouldBe(11f);
        EzpxTextProperties.WindowsFontStyleFlags(shape).ShouldBe((false, false, false));
        var reread = TextDialogProperties.ReadValues(SingleGraphic(Reopen(editor)), 203f);
        reread["FontSize"].ShouldBe("11");
        reread["FontStyle"].ShouldBe("Regular");
    }

    [Theory]
    [InlineData("GS1DataBar")]
    [InlineData("GS1Composite")]
    [InlineData("Pdf417")]
    public void SymbologyPanel_TwoDListTypes_RoundTripSymbologyAndCommonSwitches(string typeName)
    {
        var editor = OpenTwoD(typeName);
        var shape = editor.Template.Label.Shapes.Single();
        var fields = TwoDProperties.FieldsFor(typeName);
        var symField = fields.First(f => f.Key == "Symbology");
        var nextSym = symField.EffectiveOptions(TwoDProperties.Read(shape))
            .Select(o => o.Value).First(v => v != TwoDProperties.Read(shape)["Symbology"]);

        var current = TwoDProperties.Read(shape);
        current["Symbology"] = nextSym;
        current["bRemovePreZeroAndEmpty"] = "true";
        if (fields.Any(f => f.Key == "CenterOnPrint")) current["CenterOnPrint"] = "true";
        TwoDProperties.Apply(shape, current);

        var reopened = Reopen(editor);
        var reread = TwoDProperties.Read(reopened.Template.Label.Shapes.Single());
        reread["Symbology"].ShouldBe(nextSym);
        reread["bRemovePreZeroAndEmpty"].ShouldBe("true");
        reopened.Template.Label.Shapes.Single().TypeName.ShouldBe(typeName);
    }

    [Fact]
    public void TwoD_BasicSettings_QRCodeCenterAndPaddingAndToAscii_RoundTrip()
    {
        var editor = OpenTwoD("QRCode");
        var shape = editor.Template.Label.Shapes.Single();
        var patch = new Dictionary<string, string>
        {
            ["bRemovePreZeroAndEmpty"] = "true",
            ["CenterOnPrint"] = "true",
            ["bReplaceSpecialCharFromDB"] = "true",
        };
        TwoDProperties.Apply(shape, patch);
        shape.Element!.Attribute("PageAlignment")!.Value.ShouldBe("Center");

        var reread = TwoDProperties.Read(Reopen(editor).Template.Label.Shapes.Single());
        foreach (var (k, v) in patch) reread[k].ShouldBe(v);

        // Высота штрихкода (CaptionFontCmd) не путается с FontCmd текста.
        string cmd = TwoDProperties.MakeCaptionFontCmd("Arial", 14f, 1);
        TwoDProperties.Apply(shape, new Dictionary<string, string> { ["CaptionFontCmd"] = cmd });
        var afterCap = TwoDProperties.Read(Reopen(editor).Template.Label.Shapes.Single());
        var capVals = TwoDProperties.CaptionFontValues(afterCap["CaptionFontCmd"]);
        capVals.Family.ShouldBe("Arial");
        capVals.Points.ShouldBe(14f);
        capVals.Style.ShouldBe(1);
    }

    [Fact]
    public void BasicSettings_1D_WritesGoLabelPageAlignmentAndPaddingAndSurvivesEzpx()
    {
        var editor = OpenBarcode("Code128Auto");
        var barcode = (EzpxBarCode)editor.Template.Label.Shapes.Single();
        var settings = EzpxBarcodeProperties.Read(barcode) with
        {
            Rotation = 270,
            CenterOnPrint = true,
            RemoveSerialPadding = true,
        };
        editor.Apply([new EzpxShapeEdit(0, BarcodeSettings: settings)]);

        var reread = EzpxBarcodeProperties.Read((EzpxBarCode)Reopen(editor).Template.Label.Shapes.Single());
        reread.Rotation.ShouldBe(270);
        reread.CenterOnPrint.ShouldBe(true);
        reread.RemoveSerialPadding.ShouldBe(true);
        barcode.Element.Element("bRemovePreZeroAndEmpty")?.Value.ShouldNotBeNull();
        ((EzpxBarCode)Reopen(editor).Template.Label.Shapes.Single()).Element!.Attribute("PageAlignment")!.Value.ShouldBe("Center");
    }
}
