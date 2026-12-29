// Боковая панель 2D (1.0.44), Aztec Rune, 13 видов GS1Composite, подписи HanXin/GS1DataBar/
// GS1Composite/QR/DataMatrix, шрифт подписи CaptionFontCmd и нативная/растровая печать.
// Всё в памяти, без хранилища и NAS.
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel;
using GGA1C.Sync.Printing.GoLabel.Ezpl;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Preview;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public class TwoDPanelAndCaptionTests
{
    private static readonly (EzpxShapeKind Kind, string XmlType)[] All =
    [
        (EzpxShapeKind.QrCode, "QRCode"),
        (EzpxShapeKind.DataMatrix, "DataMatrix"),
        (EzpxShapeKind.Aztec, "Aztec"),
        (EzpxShapeKind.Pdf417, "Pdf417"),
        (EzpxShapeKind.MicroPdf417, "MicroPdf417"),
        (EzpxShapeKind.CodaBlockF, "CodaBlockF"),
        (EzpxShapeKind.DotCode, "DotCode"),
        (EzpxShapeKind.HanXin, "HanXin"),
        (EzpxShapeKind.MaxiCode, "MaxiCode"),
        (EzpxShapeKind.Gs1DataBar, "GS1DataBar"),
        (EzpxShapeKind.Gs1Composite, "GS1Composite"),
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

    private static string BuildEzpl(EzpxEditor editor) =>
        Encoding.ASCII.GetString(new EzplJob(editor.Template, new PrintValues(), new GdiRasterRenderer()).Build());

    private static void ApplyProps(EzpxEditor editor, params (string Key, string Value)[] pairs) =>
        editor.Apply([new EzpxShapeEdit(0, TwoDProperties: pairs.ToDictionary(p => p.Key, p => p.Value))]);

    private static EzpxEditor Reload(EzpxEditor editor)
    {
        using var ms = new MemoryStream();
        editor.Save(ms);
        ms.Position = 0;
        return EzpxEditor.Load(ms);
    }

    private static IEnumerable<string> Lines(string job) =>
        job.Split(new[] { (char)13, (char)10 }, StringSplitOptions.RemoveEmptyEntries);

    private static bool IsDark(Color c) => c.A > 128 && (c.R * 299 + c.G * 587 + c.B * 114) * c.A + 255000L * (255 - c.A) < 128000L * 255L;

    private static int CountDark(Bitmap bmp)
    {
        int n = 0;
        for (int y = 0; y < bmp.Height; y++)
            for (int x = 0; x < bmp.Width; x++)
                if (IsDark(bmp.GetPixel(x, y))) n++;
        return n;
    }

    private static int CountDarkInBand(Bitmap bmp, int y0, int y1)
    {
        int n = 0;
        for (int y = Math.Max(0, y0); y < Math.Min(bmp.Height, y1); y++)
            for (int x = 0; x < bmp.Width; x++)
                if (IsDark(bmp.GetPixel(x, y))) n++;
        return n;
    }

    private static Bitmap PngToBitmap(byte[] png)
    {
        using var ms = new MemoryStream(png, writable: false);
        using var src = new Bitmap(ms);
        return new Bitmap(src);
    }

    private static void AssertVectorPathExactCover(byte[] png, Bitmap bmp)
    {
        var path = VectorPathTrace.FromPng(png);
        path.ShouldNotBeNullOrWhiteSpace();
        var matches = Regex.Matches(path!, @"M(-?\d+) (-?\d+)h(\d+)v(\d+)h-\d+z");
        matches.Count.ShouldBeGreaterThan(0);
        var covered = new HashSet<(int X, int Y)>();
        int area = 0;
        foreach (Match m in matches)
        {
            int x0 = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            int y0 = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            int w = int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture);
            int h = int.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture);
            area += w * h;
            for (int y = y0; y < y0 + h; y++)
            {
                y.ShouldBeInRange(0, bmp.Height - 1);
                for (int x = x0; x < x0 + w; x++)
                {
                    x.ShouldBeInRange(0, bmp.Width - 1);
                    IsDark(bmp.GetPixel(x, y)).ShouldBeTrue($"Путь накрыл светлый пиксель ({x},{y}).");
                    covered.Add((x, y));
                }
            }
        }
        area.ShouldBe(covered.Count, "Прямоугольники пути не должны перекрываться.");
        covered.Count.ShouldBe(CountDark(bmp), "Каждый тёмный пиксель подписи/штрихкода должен попасть в <path>.");
    }

    [Fact]
    public void PanelLayoutMatchesRequestedRowsAndLabelsForAllTypes()
    {
        string[] expectedAboveRotation =
            ["QRCode", "DataMatrix", "Aztec", "Pdf417", "MicroPdf417", "CodaBlockF", "HanXin", "DotCode", "MaxiCode", "GS1DataBar", "GS1Composite"];
        foreach (var (kind, type) in All)
        {
            var layout = TwoDProperties.PanelLayout(type);
            layout.AboveData.ShouldNotBeEmpty(type);
            layout.AboveData[0].Kind.ShouldBe("fields");
            layout.AboveData[0].Keys.ShouldContain("Direction");
            expectedAboveRotation.ShouldContain(type);

            if (layout.AboveData[0].Keys.Contains("Multiple"))
                layout.AboveData[0].Labels[layout.AboveData[0].Keys.ToList().IndexOf("Multiple")].ShouldBe("Увеличение");

            // В панельных строках нет GraphicMode, а ключи fields существуют в FieldsFor.
            var fields = TwoDProperties.FieldsFor(type);
            foreach (var row in layout.AboveData.Concat(layout.BelowData).Where(r => r.Kind == "fields"))
            {
                row.Keys.Count.ShouldBeInRange(1, 2);
                row.Labels.Count.ShouldBe(row.Keys.Count);
                foreach (var k in row.Keys)
                {
                    if (k != "Direction") fields.ShouldContain(f => f.Key == k, $"{type}: нет поля {k}");
                    fields.Where(f => f.Key == k).ShouldAllBe(f => f.Label != "Модуль");
                }
            }
            fields.Where(f => f.Key == "Multiple").ShouldAllBe(f => f.Label == "Увеличение");
            layout.AboveData.Concat(layout.BelowData).ShouldNotContain(r => r.Keys.Contains("GraphicMode"));
            if (type != "DotCode") layout.AboveData.Concat(layout.BelowData).ShouldNotContain(r => r.Keys.Contains("bBuiltinFont"));

            var allPanelKeys = layout.AboveData.Concat(layout.BelowData).SelectMany(r => r.Keys);
            if (type != "GS1DataBar" && type != "GS1Composite")
                layout.BelowData.ShouldNotContain(r => r.Kind == "gs1FontMode");
        }

        TwoDProperties.PanelLayout("CodaBlockF").BelowData.SelectMany(r => r.Keys).ShouldBe(["Narrow", "Height", "ColsPerRow"]);
        TwoDProperties.PanelLayout("DotCode").BelowData.ShouldHaveSingleItem().Keys.ShouldBe(["ModuleShape"]);
        TwoDProperties.PanelLayout("DotCode").BelowData[0].Labels[0].ShouldBe("Форма модуля");
        TwoDProperties.FieldsFor("HanXin").First(f => f.Key == "Version").Label.ShouldBe("Версия");

        var micro = TwoDProperties.PanelLayout("MicroPdf417");
        micro.AboveData[0].Keys.ShouldBe(["Direction"]);
        micro.BelowData.ShouldHaveSingleItem().Keys.ShouldBe(["Width", "Height"]);

        var pdf = TwoDProperties.PanelLayout("Pdf417");
        pdf.BelowData[1].Keys.ShouldBe(["Columns", "Rows"]);
        pdf.BelowData[2].Labels[0].ShouldBe("Коррекция ошибок");

        var maxi = TwoDProperties.PanelLayout("MaxiCode").BelowData;
        maxi[1].Keys.ShouldBe(["SymbolIndex", "SymbolCount"]);
        maxi[1].Labels.ShouldBe(["Номер символа", "Кол-во символов в наборе"]);
        maxi[2].Keys.ShouldBe(["PostalCode"]);
        maxi[3].Keys.ShouldBe(["CountryCode", "Class"]);

        foreach (var type in new[] { "GS1DataBar", "GS1Composite" })
        {
            var below = TwoDProperties.PanelLayout(type).BelowData;
            below[0].Keys.ShouldBe(["Symbology"]);
            below[1].Keys.ShouldBe(["SegmentsPerRow"]);
            below[2].Kind.ShouldBe("gs1FontMode");
            below[3].Keys.ShouldBe(["Narrow", "Height"]);
            below[3].Labels.ShouldBe(["Ширина полосы", "Высота полос"]);
            below[4].Keys.ShouldBe(["CaptionAlignment"]);
        }

        var az = TwoDProperties.PanelLayout("Aztec").BelowData;
        az[0].Keys.ShouldBe(["bMenu"]);
        az[1].Keys.ShouldBe(["bECIC"]);
        var radios = az.Skip(2).ToArray();
        radios.Length.ShouldBe(5);
        radios.Select(r => r.RadioMode).ShouldBe(["Default", "Percent", "Compact", "Full", "Rune"]);
        radios.ShouldAllBe(r => r.Kind == "aztecRadio");
        radios[0].InputKey.ShouldBeNull();
        radios[4].InputKey.ShouldBeNull();
        (radios[1].InputMin, radios[1].InputMax, radios[1].InputKey).ShouldBe((1, 99, "AztecEccValue"));
        (radios[2].InputMin, radios[2].InputMax, radios[2].InputKey).ShouldBe((1, 4, "AztecEccValue"));
        (radios[3].InputMin, radios[3].InputMax, radios[3].InputKey).ShouldBe((1, 32, "AztecEccValue"));
    }

    [Fact]
    public void GraphicModeRemovedFromDataMatrixAndDataBarAndDefaultsKeepBuiltinFont()
    {
        foreach (var type in new[] { "DataMatrix", "GS1DataBar" })
        {
            TwoDProperties.FieldsFor(type).ShouldNotContain(f => f.Key == "GraphicMode");
            TwoDProperties.SymbologyPage(type).Rows.SelectMany(r => r.Keys).ShouldNotContain("GraphicMode");
        }
        TwoDProperties.FieldsFor("GS1Composite").ShouldNotContain(f => f.Key == "GraphicMode");
        TwoDProperties.FieldsFor("GS1Composite").First(f => f.Key == "bBuiltinFont").DefaultValue.ShouldBe("true");
        TwoDProperties.FieldsFor("GS1DataBar").First(f => f.Key == "bBuiltinFont").Label.ShouldBe("Встроенный шрифт");

        var editor = OpenWithKind(EzpxShapeKind.Gs1Composite);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        TwoDBarcode.BuiltinFontOf(r).ShouldBeTrue();
        TwoDBarcode.BuiltinFontOf(r).ShouldBeTrue();
        TwoDProperties.Read(r)["bBuiltinFont"].ShouldBe("true");
    }

    [Theory]
    [InlineData("Default", 1, 0, "Default", "1")]
    [InlineData("Percent", 23, 23, "Percent", "23")]
    [InlineData("Percent", 99, 99, "Percent", "99")]
    [InlineData("Compact", 1, 101, "Compact", "1")]
    [InlineData("Compact", 4, 104, "Compact", "4")]
    [InlineData("Full", 1, 201, "Full", "1")]
    [InlineData("Full", 32, 232, "Full", "32")]
    [InlineData("Rune", 1, 300, "Rune", "1")]
    public void AztecCorrectionModesRoundTripThroughXml(string mode, int value, int expectedXml, string expectedMode, string expectedValue)
    {
        var editor = OpenWithKind(EzpxShapeKind.Aztec);
        ApplyProps(editor, ("AztecEccMode", mode), ("AztecEccValue", value.ToString(CultureInfo.InvariantCulture)));
        var reloaded = Reload(editor);
        var r = (EzpxRasterShape)reloaded.Template.Label.Shapes[0];
        TwoDBarcode.IntVal(r.Element, "ErrorCorrectionLevel", -1).ShouldBe(expectedXml);
        TwoDProperties.Read(r)["AztecEccMode"].ShouldBe(expectedMode);
        TwoDProperties.Read(r)["AztecEccValue"].ShouldBe(expectedValue);

        // Нативный Z тоже получает тот же ErrorCorrectionLevel (300 для руны — как GoLabel2).
        if (TwoDBarcode.PrintsNative(r))
        {
            var zLine = Lines(BuildEzpl(reloaded)).FirstOrDefault(l => l.StartsWith("Z4,4,", StringComparison.Ordinal));
            zLine.ShouldNotBeNull();
            zLine.ShouldContain($",{expectedXml},");
        }
    }

    [Fact]
    public void AztecRuneUsesDataFieldValueAndRendersDistinctValidMatrices()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = OpenWithKind(EzpxShapeKind.Aztec);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];

        ApplyProps(editor, ("AztecEccMode", "Rune"), ("Multiple", "4"));
        TwoDBarcode.IntVal(r.Element, "ErrorCorrectionLevel", -1).ShouldBe(300);
        TwoDBarcode.PrintsNative(r).ShouldBeTrue();

        string? rune0Path = null, rune1Path = null;
        foreach (var rune in new[] { "0", "1", "255" })
        {
            TwoDBarcode.IsValidRuneData(rune).ShouldBeTrue();
            editor.Apply([new EzpxShapeEdit(0, Data: rune, TwoDProperties: new Dictionary<string, string> { ["Multiple"] = "4" })]);
            var size = TwoDBarcode.NaturalDotSize("Aztec", r.Data, r.Element, 203f);
            size.ShouldNotBeNull();
            size!.Value.Width.ShouldBeGreaterThan(0);
            size.Value.Height.ShouldBe(size.Value.Width);

            var rendered = LabelPreview.RenderShapePng(r, 203f);
            rendered.ShouldNotBeNull();
            using var bmp = PngToBitmap(rendered!.Value.Png);
            CountDark(bmp).ShouldBeGreaterThan(10);
            AssertVectorPathExactCover(rendered.Value.Png, bmp);
            var p = VectorPathTrace.FromPng(rendered.Value.Png);
            if (rune == "0") rune0Path = p;
            if (rune == "1") rune1Path = p;
            if (rune == "255")
            {
                rune0Path.ShouldNotBe(p);
                rune1Path.ShouldNotBe(p);
            }

            var job = BuildEzpl(editor);
            var lines = Lines(job).ToArray();
            int idx = Array.FindIndex(lines, l => l.StartsWith("Z4,4,", StringComparison.Ordinal) && l.Contains(",300,"));
            idx.ShouldBeGreaterThanOrEqualTo(0);
            lines[idx + 1].ShouldBe(rune);
        }

        foreach (var bad in new[] { "999", "-1", "abc", "" })
        {
            TwoDBarcode.IsValidRuneData(bad).ShouldBeFalse();
            editor.Apply([new EzpxShapeEdit(0, Data: bad)]);
            TwoDBarcode.NaturalDotSize("Aztec", bad, r.Element, 203f).ShouldBeNull();
            LabelPreview.RenderShapePng(r, 203f).ShouldBeNull();
        }
    }

    [Fact]
    public void AztecPercentCompactAndFullNumericValuesAffectSymbolMatrix()
    {
        var editor = OpenWithKind(EzpxShapeKind.Aztec);
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        editor.Apply([new EzpxShapeEdit(0, Data: "1234")]);

        (int W, int H) SizeAt(params (string K, string V)[] kv)
        {
            ApplyProps(editor, kv);
            return TwoDBarcode.NaturalDotSize("Aztec", r.Data, r.Element, 203f)!.Value;
        }

        // Процент в NeoEncoder — минимальный резерв размера: на маленьких данных 23% и 40% помещаются в одну матрицу,
        // а 90% вынуждает увеличить символ (так же работает GoLabel2). Поле ввода процентов связано с ErrorCorrectionLevel.
        var pct23 = SizeAt(("AztecEccMode", "Percent"), ("AztecEccValue", "23"));
        var pct90 = SizeAt(("AztecEccMode", "Percent"), ("AztecEccValue", "90"));
        pct90.W.ShouldBeGreaterThan(pct23.W);

        // Компактный символ 1..4 слоя — матрицы строго растут по слоям (15, 19, 23, 27 модулей).
        editor.Apply([new EzpxShapeEdit(0, Data: "123")]);
        int prev = 0;
        foreach (int layer in new[] { 1, 2, 3, 4 })
        {
            var sz = SizeAt(("AztecEccMode", "Compact"), ("AztecEccValue", layer.ToString(CultureInfo.InvariantCulture)));
            sz.W.ShouldBeGreaterThan(prev);
            prev = sz.W;
        }

        // Полный диапазон слои 1..4 (и проверка смещения до слоя 32) — размеры строго растут.
        prev = 0;
        foreach (int layer in new[] { 1, 2, 3, 4, 5, 16, 32 })
        {
            var sz = SizeAt(("AztecEccMode", "Full"), ("AztecEccValue", layer.ToString(CultureInfo.InvariantCulture)));
            sz.W.ShouldBeGreaterThan(prev);
            prev = sz.W;
        }
        // Верхняя граница Full 32 — максимальная матрица 151 модуль.
        TwoDBarcode.IntVal(r.Element, "ErrorCorrectionLevel", -1).ShouldBe(232);
        TwoDProperties.Read(r)["AztecEccMode"].ShouldBe("Full");
        TwoDProperties.Read(r)["AztecEccValue"].ShouldBe("32");
    }

    [Fact]
    public void AllThirteenGs1CompositeSubtypesRenderInVectorAndPrintNativeOrRaster()
    {
        if (!OperatingSystem.IsWindows()) return;
        var options = TwoDProperties.FieldsFor("GS1Composite").First(f => f.Key == "Symbology").Options;
        options.Count.ShouldBe(13);

        for (int i = 0; i < options.Count; i++)
        {
            string sym = options[i].Value;
            string sample = TwoDProperties.CompositeSampleData(sym);
            char expectedSymbol = "0123456789ABC"[i];

            var editor = OpenWithKind(EzpxShapeKind.Gs1Composite);
            ApplyProps(editor, ("Symbology", sym), ("bBuiltinFont", "true"));
            editor.Apply([new EzpxShapeEdit(0, Data: sample)]);

            var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
            TwoDProperties.Read(r)["Symbology"].ShouldBe(sym);
            TwoDProperties.SampleData("GS1Composite", TwoDProperties.Read(r)).ShouldBe(sample);
            TwoDProperties.CanEncodeForSymbology("GS1Composite", sym, TwoDProperties.Read(r), sample).ShouldBeTrue();

            TwoDBarcode.NaturalDotSize("GS1Composite", sample, r.Element, 203f).ShouldNotBeNull();
            var png = LabelPreview.RenderShapePng(r, 203f);
            png.ShouldNotBeNull($"Нет превью для {sym}");
            using (var bmp = PngToBitmap(png!.Value.Png))
            {
                CountDark(bmp).ShouldBeGreaterThan(20);
                AssertVectorPathExactCover(png.Value.Png, bmp);
            }

            // bBuiltinFont=true («Встроенный шрифт») → нативная B6{sym}, без растрового блока Q4,4.
            TwoDBarcode.PrintsNative(r).ShouldBeTrue();
            var nativeJob = BuildEzpl(editor);
            Lines(nativeJob).ShouldContain(l => l.StartsWith($"B6{expectedSymbol},4,4,", StringComparison.Ordinal), $"sym={sym}");
            Lines(nativeJob).ShouldNotContain(l => l.StartsWith("Q4,4,", StringComparison.Ordinal));

            // bBuiltinFont=false («Системный») → растр Q с подписью выбранным шрифтом, без B6.
            ApplyProps(editor, ("bBuiltinFont", "false"));
            var r2 = (EzpxRasterShape)Reload(editor).Template.Label.Shapes[0];
            TwoDBarcode.BuiltinFontOf(r2).ShouldBeFalse();
            TwoDBarcode.PrintsNative(r2).ShouldBeFalse();
            var rasterJob = BuildEzpl(editor);
            Lines(rasterJob).ShouldContain(l => l.StartsWith("Q4,4,", StringComparison.Ordinal));
            Lines(rasterJob).ShouldNotContain(l => l.StartsWith($"B6{expectedSymbol},", StringComparison.Ordinal));
        }
    }

    private static (byte[] Png, int WidthDots, int HeightDots, double OffsetXDots, double OffsetYDots, Size SourceSize) RenderOk(EzpxShape shape)
    {
        var res = LabelPreview.RenderShapePng(shape, 203f);
        res.ShouldNotBeNull();
        return res!.Value;
    }

    [Fact]
    public void SwitchingCompositeSymbologyWithBadDataCoercesAlignmentAndSampleFixesPreview()
    {
        var editor = OpenWithKind(EzpxShapeKind.Gs1Composite);
        editor.Apply([new EzpxShapeEdit(0, Data: "0061414199999")]);
        ApplyProps(editor, ("Symbology", "GS1Ean13"));
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        var values = TwoDProperties.Read(r);
        var alignSpec = TwoDProperties.FieldsFor("GS1Composite").First(f => f.Key == "CaptionAlignment");
        alignSpec.EffectiveOptions(values).Any(o => o.Value == values["CaptionAlignment"]).ShouldBeTrue();

        // Старые 13 цифр без контрольного разряда не кодируются EAN-13; официальный Sample от GoLabel кодируется.
        TwoDProperties.CanEncodeForSymbology("GS1Composite", "GS1Ean13", values, "0061414199999").ShouldBeFalse();
        TwoDProperties.CanEncodeForSymbology("GS1Composite", "GS1Ean13", values, TwoDProperties.CompositeSampleData("GS1Ean13")).ShouldBeTrue();
    }

    [Fact]
    public void CaptionsDrawnInHanXinDataBarCompositeQrAndDataMatrixAndMatchVectorPath()
    {
        if (!OperatingSystem.IsWindows()) return;

        // HanXin: цифры/текст под кодом по умолчанию (BottomAndLeft), CaptionAlignment=None — без подписи.
        {
            var editor = OpenWithKind(EzpxShapeKind.HanXin);
            var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
            editor.Apply([new EzpxShapeEdit(0, Data: "12345678")]);
            var withCaption = RenderOk(r);
            // У HanXin нет поля CaptionAlignment в FieldsFor (на панели его нет по ТЗ) — меняем атрибут XML напрямую.
            r.Element!.SetAttributeValue("CaptionAlignment", "None");
            var withoutCaption = RenderOk(r);
            using var bmpC = PngToBitmap(withCaption.Png);
            using var bmpN = PngToBitmap(withoutCaption.Png);
            bmpC.Height.ShouldBeGreaterThan(bmpN.Height);
            int band = bmpC.Height - bmpN.Height;
            CountDarkInBand(bmpC, bmpC.Height - band, bmpC.Height).ShouldBeGreaterThan(5);
            AssertVectorPathExactCover(withCaption.Png, bmpC);
            TwoDBarcode.PrintsNative(r).ShouldBeFalse();
            BuildEzpl(editor).ShouldContain("Q4,4,");
        }

        // GS1DataBar: встроенный шрифт и системный, подпись снизу/сверху.
        foreach (bool builtin in new[] { true, false })
        {
            var editor = OpenWithKind(EzpxShapeKind.Gs1DataBar);
            var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
            editor.Apply([new EzpxShapeEdit(0, Data: "0061414199999", TwoDProperties: new Dictionary<string, string>
            {
                ["bBuiltinFont"] = builtin ? "true" : "false", ["CaptionAlignment"] = "None", ["Symbology"] = "GS1Omnidir",
            })]);
            var noCap = RenderOk(r);
            using var bmpNo = PngToBitmap(noCap.Png);

            ApplyProps(editor, ("CaptionAlignment", "BottomAndLeft"));
            var bottom = RenderOk(r);
            using var bmpB = PngToBitmap(bottom.Png);
            bmpB.Height.ShouldBeGreaterThan(bmpNo.Height);
            int topBandH = bmpB.Height - bmpNo.Height;
            CountDarkInBand(bmpB, bmpB.Height - topBandH, bmpB.Height).ShouldBeGreaterThan(5);
            AssertVectorPathExactCover(bottom.Png, bmpB);

            ApplyProps(editor, ("CaptionAlignment", "TopAndCenter"));
            var top = RenderOk(r);
            using var bmpT = PngToBitmap(top.Png);
            bmpT.Height.ShouldBe(bmpB.Height);
            CountDarkInBand(bmpT, 0, topBandH).ShouldBeGreaterThan(5);
            AssertVectorPathExactCover(top.Png, bmpT);

            if (builtin) TwoDBarcode.PrintsNative(r).ShouldBeTrue();
            else TwoDBarcode.PrintsNative(r).ShouldBeFalse();
        }

        // GS1Composite: подпись при bBuiltinFont=false (системный шрифт) и bBuiltinFont=true.
        foreach (bool builtin in new[] { true, false })
        {
            var editor = OpenWithKind(EzpxShapeKind.Gs1Composite);
            editor.Apply([new EzpxShapeEdit(0, Data: "123456789012|Sample", TwoDProperties: new Dictionary<string, string>
            {
                ["Symbology"] = "GS1Ean13", ["bBuiltinFont"] = builtin ? "true" : "false", ["CaptionAlignment"] = "BottomAndJustify",
            })]);
            var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
            var res = RenderOk(r);
            using var bmp = PngToBitmap(res.Png);
            AssertVectorPathExactCover(res.Png, bmp);
            TwoDBarcode.PrintsNative(r).ShouldBe(builtin);
        }

        // QRCode / DataMatrix: явно выбранное «Выравнивание подписи» переводит печать на растр Q с подписью.
        foreach (var (kind, type) in new[] { (EzpxShapeKind.QrCode, "QRCode"), (EzpxShapeKind.DataMatrix, "DataMatrix") })
        {
            var editor = OpenWithKind(kind);
            var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
            ApplyProps(editor, ("CaptionAlignment", "BottomAndCenter"));
            var withCap = RenderOk(r);
            ApplyProps(editor, ("CaptionAlignment", "None"));
            var withoutCap = RenderOk(r);
            using var bmpC = PngToBitmap(withCap.Png);
            using var bmpN = PngToBitmap(withoutCap.Png);
            bmpC.Height.ShouldBeGreaterThan(bmpN.Height);
            AssertVectorPathExactCover(withCap.Png, bmpC);
            TwoDBarcode.PrintsNative(r).ShouldBeTrue();

            ApplyProps(editor, ("CaptionAlignment", "BottomAndCenter"));
            TwoDBarcode.PrintsNative(r).ShouldBeFalse();
            var job = BuildEzpl(editor);
            Lines(job).ShouldContain(l => l.StartsWith("Q4,4,", StringComparison.Ordinal));
            if (type == "QRCode") Lines(job).ShouldNotContain(l => l.StartsWith("W4,4,", StringComparison.Ordinal));
            else Lines(job).ShouldNotContain(l => l.StartsWith("XRB4,4,", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void LegacyGraphicModeXmlStillPrintsNativeWhenPrinterCommandSupportsIt()
    {
        var dm = OpenWithKind(EzpxShapeKind.DataMatrix);
        dm.Template.Label.Shapes[0].Element!.SetElementValue("GraphicMode", "true");
        dm = Reload(dm);
        TwoDBarcode.PrintsNative((EzpxRasterShape)dm.Template.Label.Shapes[0]).ShouldBeTrue();
        BuildEzpl(dm).ShouldContain("XRB4,4,");

        var db = OpenWithKind(EzpxShapeKind.Gs1DataBar);
        db.Template.Label.Shapes[0].Element!.SetElementValue("GraphicMode", "true");
        db = Reload(db);
        var rdb = (EzpxRasterShape)db.Template.Label.Shapes[0];
        rdb.GraphicMode = true;
        TwoDBarcode.PrintsNative(rdb).ShouldBeTrue();
        BuildEzpl(db).ShouldContain("B50,4,4,");
    }

    [Fact]
    public void CaptionFontCmdRoundTripsAndChangesBitmapSize()
    {
        if (!OperatingSystem.IsWindows()) return;
        var editor = OpenWithKind(EzpxShapeKind.Gs1DataBar);
        ApplyProps(editor, ("bBuiltinFont", "false"), ("CaptionAlignment", "BottomAndLeft"));

        ApplyProps(editor, ("CaptionFontCmd", "Microsoft Sans Serif,8"));
        var r = (EzpxRasterShape)editor.Template.Label.Shapes[0];
        r.Element!.Element("MultiLineCaption").ShouldNotBeNull();
        r.Element!.Element("MultiLineCaption")!.Attribute("FontCmd")!.Value.Trim().ShouldBe("Microsoft Sans Serif,8");
        TwoDProperties.Read(r)["CaptionFontCmd"].ShouldBe("Microsoft Sans Serif,8");

        var small = RenderOk(r);
        ApplyProps(editor, ("CaptionFontCmd", "Arial,24,B,I"));
        var reloaded = Reload(editor);
        var r2 = (EzpxRasterShape)reloaded.Template.Label.Shapes[0];
        TwoDProperties.Read(r2)["CaptionFontCmd"].ShouldBe("Arial,24,BI");
        r2.Element!.Element("MultiLineCaption")!.Attribute("FontCmd")!.Value.Trim().ShouldBe("Arial,24,BI");
        TwoDProperties.CaptionFontValues(TwoDProperties.Read(r2)["CaptionFontCmd"]).Points.ShouldBe(24f);

        editor.Apply([new EzpxShapeEdit(0, TwoDProperties: new Dictionary<string, string> { ["CaptionFontCmd"] = "Arial,24,B,I" })]);
        var large = RenderOk((EzpxRasterShape)editor.Template.Label.Shapes[0]);
        using var bmpS = PngToBitmap(small.Png);
        using var bmpL = PngToBitmap(large.Png);
        (bmpL.Width > bmpS.Width || bmpL.Height > bmpS.Height).ShouldBeTrue();

        Should.Throw<InvalidOperationException>(() =>
            TwoDProperties.Apply(r2, new Dictionary<string, string> { ["CaptionFontCmd"] = "Arial,abc" }));
    }

    [Fact]
    public void RemovePaddingSwitchWritesChildElementAndModelFlag()
    {
        var editor = OpenWithKind(EzpxShapeKind.QrCode);
        ApplyProps(editor, ("bRemovePreZeroAndEmpty", "true"));
        var reloaded = Reload(editor);
        var r = (EzpxRasterShape)reloaded.Template.Label.Shapes[0];
        r.Element!.Element("bRemovePreZeroAndEmpty").ShouldNotBeNull();
        r.Element!.Element("bRemovePreZeroAndEmpty")!.Value.ShouldBe("true");
        r.RemovePreZeroAndEmpty.ShouldBeTrue();
        TwoDProperties.Read(r)["bRemovePreZeroAndEmpty"].ShouldBe("true");
        TwoDProperties.FieldsFor("QRCode").First(f => f.Key == "bRemovePreZeroAndEmpty").Label.ShouldBe("без проб/0");
    }
}
