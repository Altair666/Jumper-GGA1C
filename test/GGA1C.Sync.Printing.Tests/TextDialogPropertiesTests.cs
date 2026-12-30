using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public sealed class TextDialogPropertiesTests
{
    private static EzpxEditor OpenShape(XElement element)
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

    private static (EzpxEditor Editor, EzpxGraphic Shape) ShapeWithTemplate(EzpxShapeKind kind)
    {
        var editor = OpenShape(EzpxShapeFactory.Create(kind, 10, 10, 1, 12f));
        return (editor, (EzpxGraphic)editor.Template.Label.Shapes.Single());
    }

    private static EzpxGraphic ShapeOf(EzpxShapeKind kind) => ShapeWithTemplate(kind).Shape;

    private static EzpxEditor OpenBox(string typeName)
    {
        var el = EzpxShapeFactory.Create(EzpxShapeKind.WindowText, 10, 10, 1, 12f);
        el.Attribute(EzpxXml.Xsi + "type")!.Value = typeName;
        el.SetAttributeValue("LineSpacing", "Single");
        el.SetAttributeValue("LineHeight", "24");
        el.SetAttributeValue("Multiple", "10");
        el.SetAttributeValue("DotBeforePara", "0");
        el.SetAttributeValue("DotAfterPara", "0");
        el.SetElementValue("WrapMode", "WordWrap");
        return OpenShape(el);
    }

    [Fact]
    public void TabsAndTitles_MatchGoLabelPerTextType()
    {
        TextDialogProperties.DialogTabs("Text").Select(t => (t.Id, t.Title)).ShouldBe([
            ("fonts", "Шрифты"), ("base", "Основные настройки")]);
        TextDialogProperties.DialogTabs("WindowText").Select(t => (t.Id, t.Title)).ShouldBe([
            ("text", "Текст"), ("fmt", "Форматировать настройки вывода"),
            ("filter", "Filter and Replace"), ("trunc", "Truncate"), ("base", "Основные настройки")]);
        foreach (string box in new[] { "WindowTextBox", "GdiWindowTextBox" })
        {
            TextDialogProperties.DialogTabs(box).Select(t => t.Title).ShouldBe([
                "Настройки текстового поля", "Текст", "Форматировать настройки вывода",
                "Filter and Replace", "Truncate", "Основные настройки"]);
        }

        TextDialogProperties.FormTitle("Text").ShouldBe("Настройки текста шрифтами принтера");
        TextDialogProperties.FormTitle("WindowText").ShouldBe("Настройки текста шрифтами Windows");
        TextDialogProperties.FormTitle("WindowTextBox").ShouldBe("Настройки текстового поля Windows");
        TextDialogProperties.FormTitle("GdiWindowTextBox").ShouldBe("Настройки текстового поля Windows");
    }

    [Fact]
    public void VisibilityFlags_MatchGoLabelTextSpecificBasic()
    {
        TextDialogProperties.HasDbAlignment("Text").ShouldBeTrue();
        TextDialogProperties.HasCheckDigit("Text").ShouldBeTrue();
        TextDialogProperties.HasUtf8("Text").ShouldBeTrue();
        TextDialogProperties.HasClock("Text").ShouldBeTrue();
        foreach (string other in new[] { "WindowText", "WindowTextBox", "GdiWindowTextBox" })
        {
            TextDialogProperties.HasDbAlignment(other).ShouldBeFalse();
            TextDialogProperties.HasCheckDigit(other).ShouldBeFalse();
            TextDialogProperties.HasUtf8(other).ShouldBeFalse();
            TextDialogProperties.HasClock(other).ShouldBeFalse();
            TextDialogProperties.HasDlAi(other).ShouldBeTrue();
        }
        TextDialogProperties.HasInverse("Text").ShouldBeTrue();
        TextDialogProperties.HasInverse("WindowText").ShouldBeTrue();
        TextDialogProperties.HasInverse("GdiWindowTextBox").ShouldBeTrue();
        TextDialogProperties.HasInverse("WindowTextBox").ShouldBeFalse();
        TextDialogProperties.HasWrap("WindowTextBox").ShouldBeTrue();
        TextDialogProperties.HasWrap("GdiWindowTextBox").ShouldBeTrue();
        TextDialogProperties.HasWrap("WindowText").ShouldBeFalse();

        foreach (string type in new[] { "Text", "WindowText", "WindowTextBox", "GdiWindowTextBox" })
        {
            var editor = type switch
            {
                "Text" => OpenShape(EzpxShapeFactory.Create(EzpxShapeKind.Text, 1, 1, 1, 12)),
                "WindowText" => OpenShape(EzpxShapeFactory.Create(EzpxShapeKind.WindowText, 1, 1, 1, 12)),
                _ => OpenBox(type),
            };
            var shape = (EzpxGraphic)editor.Template.Label.Shapes.Single();
            var values = TextDialogProperties.ReadValues(shape, 203);
            values.Keys.ShouldNotContain("CenterOnPrint");
            values.Keys.ShouldNotContain("bReplaceSpecialCharFromDB");
            values.ContainsKey("PageAlignment").ShouldBeFalse();
        }

        TextDialogProperties.DirectionOptions("Text").Count.ShouldBe(8);
        TextDialogProperties.DirectionOptions("WindowText").Count.ShouldBe(8);
        TextDialogProperties.DirectionOptions("WindowTextBox").Count.ShouldBe(4);
        TextDialogProperties.BuiltInFontOptions(203).Count.ShouldBe(10);
        TextDialogProperties.BuiltInFontOptions(300).Count.ShouldBe(11);
    }

    [Fact]
    public void UnchangedApply_IsIdempotentAndDoesNotDirtyXml()
    {
        foreach (string type in new[] { "Text", "WindowText", "WindowTextBox", "GdiWindowTextBox" })
        {
            var editor = type switch
            {
                "Text" => OpenShape(EzpxShapeFactory.Create(EzpxShapeKind.Text, 1, 1, 1, 12)),
                "WindowText" => OpenShape(EzpxShapeFactory.Create(EzpxShapeKind.WindowText, 1, 1, 1, 12)),
                _ => OpenBox(type),
            };
            var shape = (EzpxGraphic)editor.Template.Label.Shapes.Single();
            var values = TextDialogProperties.ReadValues(shape, editor.Template.Setup.Dpi);
            var repl = TextDialogProperties.ReadReplacements(shape);
            var parts = BarcodeDataParts.Read(shape.Element, shape.Data)
                .Select(p => new BarcodeDataPart(p.Kind, p.Value, p.LinkItemLabel)).ToList();

            TextDialogProperties.ApplyValues(shape, values, repl, 203);
            BarcodeDataParts.WriteXml(shape, parts, shape.Data, shape.DateFormat, shape.TimeFormat,
                shape.LinkMode == "DisplayData");

            editor.HasXmlChanges.ShouldBeFalse($"тип {type} не должен менять XML при применении исходных значений");
        }
    }

    [Fact]
    public void PatchValues_WriteXmlAndModel_AndSurviveReload()
    {
        var editor = OpenBox("GdiWindowTextBox");
        var shape = (EzpxGraphic)editor.Template.Label.Shapes.Single();
        var values = TextDialogProperties.ReadValues(shape, 203);
        values["Direction"] = "Angle90";
        values["Alignment"] = "Center";
        values["Bounding"] = "Bottom";
        values["LineSpacing"] = "Multiple";
        values["Multiple"] = "15";
        values["WrapByChar"] = "true";
        values["BoxWidth"] = "300";
        values["BoxHeight"] = "140";
        values["Hebrew"] = "true";
        values["FormatType"] = "Percent";
        values["P1"] = "2";
        values["CharFilterRule"] = "NumericOnly";
        values["RemoveCharLeft"] = "true";
        values["RemoveCharLeftNo"] = "1";

        TextDialogProperties.ApplyValues(shape, values, [("foo", "bar")], 203);
        editor.HasXmlChanges.ShouldBeTrue();

        var e = shape.Element!;
        e.Attribute("Direction")!.Value.ShouldBe("Angle90");
        shape.Direction.ShouldBe(Orientation.Angle90);
        e.Attribute("Alignment")!.Value.ShouldBe("Center");
        e.Attribute("BoundingAlignment")!.Value.ShouldBe("Bottom");
        e.Attribute("Multiple")!.Value.ShouldBe("15");
        e.Element("WrapMode")!.Value.ShouldBe("WordBreak");
        e.Attribute("FontScript")!.Value.ShouldBe("Hebrew");
        e.Element("FormatType")!.Value.ShouldBe("Percent");
        e.Element("CharFilterRule")!.Value.ShouldBe("NumericOnly");
        e.Element("ReplaceInfoItems")!.Elements("ReplaceInfo").Count().ShouldBe(1);
        shape.BoundRect.Width.ShouldBe(300f);

        using var ms = new MemoryStream();
        editor.Save(ms);
        ms.Position = 0;
        var reloaded = EzpxEditor.Load(ms);
        var s2 = (EzpxGraphic)reloaded.Template.Label.Shapes.Single();
        reloaded.HasXmlChanges.ShouldBeFalse();
        var v2 = TextDialogProperties.ReadValues(s2, 203);
        v2["Direction"].ShouldBe("Angle90");
        v2["Multiple"].ShouldBe("15");
        v2["WrapByChar"].ShouldBe("true");
        v2["BoxWidth"].ShouldBe("300");
        v2["Hebrew"].ShouldBe("true");
        v2["P1"].ShouldBe("2");
        TextDialogProperties.ReadReplacements(s2).ShouldBe([("foo", "bar")]);
        TextDialogProperties.ApplyValues(s2, v2, [("foo", "bar")], 203);
        reloaded.HasXmlChanges.ShouldBeFalse();
    }

    [Fact]
    public void WindowTextSpacingAndRatio_AreStoredAsFloatRateAndRatio()
    {
        var editor = OpenShape(EzpxShapeFactory.Create(EzpxShapeKind.WindowText, 10, 10, 1, 12f));
        var shape = (EzpxGraphic)editor.Template.Label.Shapes.Single();
        var values = TextDialogProperties.ReadValues(shape, 203);
        values["CharacterSpacingPct"] = "10";
        values["FontRatio"] = "1.25";
        TextDialogProperties.ApplyValues(shape, values, [], 203);
        shape.Element!.Element("CharacterSpacingRate")!.Value.ShouldBe("0.1");
        shape.Element.Attribute("FontHeight")!.Value.ShouldBe("1000");
        float.Parse(shape.Element.Attribute("FontWidth")!.Value).ShouldBe(1250f);
    }

    [Fact]
    public void PrinterText_AppliesFilterReplaceTruncateAndDigitalLinkAi()
    {
        var (editor, shape) = ShapeWithTemplate(EzpxShapeKind.Text);
        shape.Data = "a1b2c3";
        shape.Element!.SetElementValue("CharFilterRule", "NumericOnly");
        var job = new EzplJob(editor.Template, new PrintValues());
        job.FillPrintingData(shape, false).ShouldBe("123");

        shape.Element.SetElementValue("CharFilterRule", "None");
        shape.CharFilterRule = "None";
        shape.Element.Element("ReplaceInfoItems")!.ReplaceWith(new XElement("ReplaceInfoItems",
            new XElement("ReplaceInfo", new XElement("FindText", "2"), new XElement("ReplaceText", "99"))));
        shape.CharTruncateRule.TrimLeft = true;
        shape.CharTruncateRule.TrimRight = true;
        shape.Data = "  ab2  ";
        job.FillPrintingData(shape, false).ShouldBe("ab99");

        var (wtEditor, wt) = ShapeWithTemplate(EzpxShapeKind.WindowText);
        wt.Data = "https://example.org/01/04601234567890/21/ABC";
        wt.Element!.SetElementValue("GetAiFromDigitalLink", "true");
        wt.GetAiFromDigitalLink = true;
        new EzplJob(wtEditor.Template, new PrintValues()).FillPrintingData(wt, false)
            .ShouldBe("(01)04601234567890\r\n(21)ABC");
    }

    [Fact]
    public void DigitalLinkAttributeRows_FollowGoLabelVisibility()
    {
        var attrs = new List<(string Key, string Value)> { ("3103", "1"), ("", ""), ("", ""), ("", "") };
        DigitalLinkBuilder.IsAttrRowEnabled(0, attrs).ShouldBeTrue();
        DigitalLinkBuilder.IsAttrRowEnabled(1, attrs).ShouldBeTrue();
        DigitalLinkBuilder.IsAttrRowEnabled(2, attrs).ShouldBeFalse();

        attrs[1] = ("21", "SERIAL");
        DigitalLinkBuilder.IsAttrRowEnabled(2, attrs).ShouldBeTrue();
        DigitalLinkBuilder.IsAttrRowEnabled(3, attrs).ShouldBeFalse();

        attrs[0] = ("3103", "");
        DigitalLinkBuilder.IsAttrRowEnabled(1, attrs).ShouldBeFalse();
        DigitalLinkBuilder.IsAttrRowEnabled(2, attrs).ShouldBeFalse();
    }

    [Fact]
    public void CenterOnPrint_BuildsNativeEzplWithoutThrowFor2DAnd1D()
    {
        foreach (var kind in new[] { EzpxShapeKind.QrCode, EzpxShapeKind.BarCode })
        {
            var editor = OpenShape(EzpxShapeFactory.Create(kind, 10, 10, 1, 12f));
            var shape = (EzpxGraphic)editor.Template.Label.Shapes.Single();
            shape.Element!.SetAttributeValue("PageAlignment", "Center");
            shape.PageAlignment = PageAlignment.Center;
            var ezpl = Encoding.UTF8.GetString(new EzplJob(editor.Template, new PrintValues()).Build());
            ezpl.Length.ShouldBeGreaterThan(0);
        }

        var qrEditor = OpenShape(EzpxShapeFactory.Create(EzpxShapeKind.QrCode, 10, 10, 1, 12f));
        var qr = qrEditor.Template.Label.Shapes.Single();
        TwoDProperties.Apply(qr, new Dictionary<string, string> { ["CenterOnPrint"] = "true" });
        qr.Element!.Attribute("PageAlignment")!.Value.ShouldBe("Center");
        TwoDProperties.Apply(qr, new Dictionary<string, string> { ["CenterOnPrint"] = "false" });
        qr.Element.Attribute("PageAlignment")!.Value.ShouldBe("None");
    }

    [Fact]
    public void TextPreview_RendersNonEmptyBitmapForTextAndWindowText()
    {
        foreach (var kind in new[] { EzpxShapeKind.Text, EzpxShapeKind.WindowText })
        {
            var shape = ShapeOf(kind);
            // На холсте «Текст» принтера векторный (null); в окне текста — растр для превью.
            if (shape is EzpxText)
                LabelPreview.RenderShapePng(shape, 203f, resolvedData: shape.Data).ShouldBeNull();
            var rendered = LabelPreview.RenderShapePng(shape, 203f, resolvedData: shape.Data,
                includePrinterText: shape is EzpxText);
            rendered.ShouldNotBeNull();
            rendered!.Value.Png.Length.ShouldBeGreaterThan(0);
        }
    }

    [Fact]
    public void WindowTextBox_Specifics_AreAppliedLikeGoLabel()
    {
        var editor = OpenBox("WindowTextBox");
        var shape = (EzpxGraphic)editor.Template.Label.Shapes.Single();
        TextDialogProperties.FormTitle("WindowTextBox").ShouldBe("Настройки текстового поля Windows");
        TextDialogProperties.HasInverse("WindowTextBox").ShouldBeFalse();

        var values = TextDialogProperties.ReadValues(shape, 203);
        values["Alignment"] = "Right";
        values["IsInverse"] = "true";
        values["AutoFontResize"] = "true";
        values["WrapByChar"] = "true";

        TextDialogProperties.ApplyValues(shape, values, [], 203);
        var e = shape.Element!;
        e.Attribute("Alignment")!.Value.ShouldBe("Right");
        // У WindowTextBox в GoLabel нет переключателя инверсии и AutoFontResize — они не пишутся.
        e.Element("IsInverse")?.Value.ShouldNotBe("true");
        e.Attribute("IsInverse")?.Value.ShouldNotBe("true");
        e.Attribute("AutoFontResize")?.Value.ShouldNotBe("true");
        e.Element("WrapMode")!.Value.ShouldBe("WordBreak");

        values["Alignment"] = "Left";
        TextDialogProperties.ApplyValues(shape, values, [], 203);
        e.Attribute("Alignment")!.Value.ShouldBe("Left");
    }

    [Fact]
    public void TextValidation_RejectsOutOfRangeValues()
    {
        var shape = ShapeOf(EzpxShapeKind.WindowText);
        Should.Throw<InvalidOperationException>(() =>
            TextDialogProperties.ApplyValues(shape, new Dictionary<string, string> { ["Angle"] = "400" }, [], 203));

        var box = (EzpxGraphic)OpenBox("WindowTextBox").Template.Label.Shapes.Single();
        Should.Throw<InvalidOperationException>(() =>
            TextDialogProperties.ApplyValues(box, new Dictionary<string, string> { ["Direction"] = "Angle90_Vertical" }, [], 203));
        Should.Throw<InvalidOperationException>(() =>
            TextDialogProperties.ApplyValues(box, new Dictionary<string, string> { ["Alignment"] = "Distributed" }, [], 203));
    }
}
