using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Fonts;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public class FontPackageAndHanXinTests
{
    [Fact]
    public void TtfDat_UsesGoLabelHeaders_AndRawTtfBytes()
    {
        // Синтетический заголовок sfnt 00 01 00 00 + тело — проверяем точный байтовый протокол.
        byte[] ttf = new byte[4096];
        ttf[0] = 0; ttf[1] = 1; ttf[2] = 0; ttf[3] = 0;
        for (int i = 4; i < ttf.Length; i++) ttf[i] = (byte)(i * 31 % 251);

        var (data, fontName, family) = PrinterFontPackage.BuildTtfDat(1, ttf, null);
        fontName.ShouldBe("Font"); // битая таблица имён — безопасный fallback семейства
        data.Length.ShouldBe(Encoding.ASCII.GetByteCount("~MDELC,A\r\n~H,TTF,AFont," + ttf.Length + "\r") + ttf.Length);

        var (named, customName, _) = PrinterFontPackage.BuildTtfDat(2, ttf, "MyCustom");
        customName.ShouldBe("MyCustom");
        byte[] head = Encoding.ASCII.GetBytes($"~MDELC,B\r\n~H,TTF,BMyCustom,{ttf.Length}\r");
        named.Length.ShouldBe(head.Length + ttf.Length);
        named.AsSpan(0, head.Length).SequenceEqual(head).ShouldBeTrue();
        named.AsSpan(head.Length).ToArray().SequenceEqual(ttf).ShouldBeTrue();
    }

    [Fact]
    public void TtfDat_ReadsFamilyFromRealWindowsFontIfPresent()
    {
        const string arial = @"C:\Windows\Fonts\arial.ttf";
        if (!File.Exists(arial)) return;
        byte[] bytes = File.ReadAllBytes(arial);
        var (data, fontName, family) = PrinterFontPackage.BuildTtfDat(3, bytes, null);
        family.ShouldNotBeNullOrEmpty();
        fontName.ShouldBe(family);
        string header = $"~MDELC,C\r\n~H,TTF,CArial,{bytes.Length}\r";
        string actualPrefix = Encoding.ASCII.GetString(data, 0, header.Length);
        actualPrefix.ShouldBe(header);
        data.Length.ShouldBe(header.Length + bytes.Length);
    }

    [Fact]
    public void TtfDat_RejectsNonFontFile()
        => Should.Throw<InvalidDataException>(() => PrinterFontPackage.BuildTtfDat(1, new byte[] { 1, 2, 3, 4, 5 }, null));

    [Fact]
    public void FontTableDat_UsesExactGodexCharsetHeader()
    {
        byte[] bin = Enumerable.Range(0, 256).Select(i => (byte)i).ToArray();
        byte[] data = PrinterFontPackage.BuildFontTableDat(1, "cp866.bin", bin);
        byte[] header = Encoding.ASCII.GetBytes("\r\n~MEDLB,A\r\n~H,TTF_TABLE,Acp866.bin,256\r");
        data.Length.ShouldBe(header.Length + bin.Length);
        data.AsSpan(0, header.Length).SequenceEqual(header).ShouldBeTrue();
        data.AsSpan(header.Length).SequenceEqual(bin).ShouldBeTrue();
    }

    [Fact]
    public void RegistryCaptions_MatchGoLabelDownloadObjectFormat()
    {
        PrinterFontPackage.TtotCaption(0, null).ShouldBe("Built-in");
        PrinterFontPackage.TtotCaption(1, "Times New Roman").ShouldBe("TA: Times New Roman");
        PrinterFontPackage.TtotCaption(26, "Custom").ShouldBe("TZ: Custom");
        PrinterFontPackage.CharSetCaption(1, "win1251.bin").ShouldBe("TA: win1251.bin");
        PrinterFontPackage.SoftCaption(0, "Arial", 12).ShouldBe("VA: Arial (Size: 12)");
        PrinterFontPackage.AsianCaption(0, "NSimSun", 16).ShouldBe("AZ1: NSimSun (Size: 16x16)");
        PrinterFontPackage.AsianCaption(3, "GulimChe", 24).ShouldBe("AZ4: GulimChe (Size: 24x24)");
    }

    [Fact]
    public void TextAlignOptions_AreLocalizedInRussianWithoutChangingEnumValues()
    {
        var map = TextDialogProperties.TextAlignOptions.ToDictionary(o => o.Value, o => o.Caption);
        map["Left"].ShouldBe("Налево");
        map["Center"].ShouldBe("По центру");
        map["Right"].ShouldBe("Направо");
    }

    [Fact]
    public void AztecPercentMode_DefaultsEccValueTo23()
    {
        var current = new System.Collections.Generic.Dictionary<string, string> { ["AztecEccMode"] = "Default", ["AztecEccValue"] = "1" };
        var percent = TwoDProperties.WithValue("Aztec", current, "AztecEccMode", "Percent");
        percent["AztecEccValue"].ShouldBe("23");
        var compact = TwoDProperties.WithValue("Aztec", percent, "AztecEccMode", "Compact");
        compact["AztecEccValue"].ShouldBe("1");
    }

    private static XElement NewHanXin(string data)
    {
        var el = EzpxShapeFactory.Create(EzpxShapeKind.HanXin, 0, 0, 7, 8f);
        el.Element("Data")!.Value = data;
        el.Element("DispData")?.SetValue(data);
        return el;
    }

    [Fact]
    public void HanXinCaption_WrapsDigitsIntoMultipleLinesLikeGoLabel()
    {
        // GoLabel Probe (Arial 14 Bold, 300 dpi, CaptionWidth=150): 8 цифр дают 4 строки 114?68px,
        // блок подписи высотой ~272px — существенно выше одиночной строки.
        var el = NewHanXin("12345678");
        el.SetAttributeValue("CaptionAlignment", "BottomAndLeft");
        el.SetAttributeValue("CaptionWidth", "150");
        el.SetAttributeValue("bSingleLine", "false");
        el.SetAttributeValue("bWrapBarCodeWidth", "false");
        el.Element("MultiLineCaption")!.SetAttributeValue("FontCmd", "Arial,14,B\r\n");

        var wrapped = TwoDBarcode.NaturalDotSize("HanXin", "12345678", el, 300f);
        wrapped.ShouldNotBeNull();

        el.SetAttributeValue("bSingleLine", "true");
        var single = TwoDBarcode.NaturalDotSize("HanXin", "12345678", el, 300f);
        single.ShouldNotBeNull();

        wrapped!.Value.Height.ShouldBeGreaterThan(single!.Value.Height + 100);
    }

    [Fact]
    public void HanXinCaption_RespectsCaptionWidth300()
    {
        var el = NewHanXin("12345678");
        el.SetAttributeValue("CaptionAlignment", "BottomAndCenter");
        el.SetAttributeValue("CaptionWidth", "300");
        el.SetAttributeValue("bSingleLine", "false");
        el.SetAttributeValue("bWrapBarCodeWidth", "false");
        el.Element("MultiLineCaption")!.SetAttributeValue("FontCmd", "Arial,14,B\r\n");
        var size = TwoDBarcode.NaturalDotSize("HanXin", "12345678", el, 300f);
        size.ShouldNotBeNull();
        size!.Value.Width.ShouldBe(301); // сверено с QLabelSDK.dll (d8-cw300 -> _image 301px)
    }
}
