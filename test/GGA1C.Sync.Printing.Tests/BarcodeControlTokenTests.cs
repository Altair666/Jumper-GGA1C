using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Raster;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

public sealed class BarcodeControlTokenTests
{
    [Fact]
    public void Code128TokensContainAll31AsciiCommandsInOrderPlusFnc()
    {
        var tokens = EzpxBarcodeText.TokensFor(BarCodeType.Code128Auto).ToArray();
        Assert.Equal(35, tokens.Length);
        Assert.Equal("<SOH>", tokens[0]);
        Assert.Equal("<STX>", tokens[1]);
        Assert.Equal("<LF>", tokens[9]);
        Assert.Equal("<CR>", tokens[12]);
        Assert.Equal("<US>", tokens[30]);
        Assert.Equal(["<FNC1>", "<FNC2>", "<FNC3>", "<FNC4>"], tokens.Skip(31).ToArray());
    }

    [Fact]
    public void CommandLabelsAreCleanDescriptionsWithHexCode()
    {
        Assert.Equal("Начало заголовка (0x01)", EzpxBarcodeText.CommandLabel("<SOH>"));
        Assert.Equal("Начало текста (0x02)", EzpxBarcodeText.CommandLabel("<STX>"));
        Assert.Equal("Возврат каретки (0x0D)", EzpxBarcodeText.CommandLabel("<CR>"));
        Assert.Equal("Разделитель блоков (0x1F)", EzpxBarcodeText.CommandLabel("<US>"));
        Assert.Equal("Знак функции 1", EzpxBarcodeText.CommandLabel("<FNC1>"));

        foreach (string token in EzpxBarcodeText.TokensFor(BarCodeType.Code128Subset))
        {
            string label = EzpxBarcodeText.CommandLabel(token);
            Assert.DoesNotContain('<', label);
            Assert.DoesNotContain('>', label);
            Assert.DoesNotContain("код", label, StringComparison.OrdinalIgnoreCase);
            Assert.False(string.IsNullOrWhiteSpace(EzpxBarcodeText.CommandToolTip(token)));
        }
    }

    [Theory]
    [InlineData(BarCodeType.Code128Auto)]
    [InlineData(BarCodeType.Code128Subset)]
    [InlineData(BarCodeType.Code128CheckDigit)]
    public void All31TokensRoundTripThroughSafeEzplSequences(BarCodeType type)
    {
        string display = string.Concat(EzpxBarcodeText.TokensFor(type).Take(31));
        string stored = EzpxBarcodeText.FromDisplay(type, display);
        Assert.StartsWith("&S(1)&S(2)", stored);
        Assert.Contains("&S(10)", stored);
        Assert.Contains("&S(13)", stored);
        Assert.DoesNotContain(stored, c => c < ' ');
        Assert.Equal(display, EzpxBarcodeText.ToDisplay(type, stored));
    }

    [Fact]
    public void RawControlBytesAndPastedNewlinesBecomeSafeSequences()
    {
        Assert.Equal("&S(1)A&S(3)&S(13)&S(10)&S(31)",
            EzpxBarcodeText.FromDisplay(BarCodeType.Code128Auto, "\u0001A\u0003\r\n\u001f"));
    }

    [Fact]
    public void Ean128KeepsOnlyFnc1AndGsSeparatorEscape()
    {
        Assert.Equal(["<FNC1>"], EzpxBarcodeText.TokensFor(BarCodeType.EAN128).ToArray());
        Assert.Equal("&G<SOH>", EzpxBarcodeText.FromDisplay(BarCodeType.EAN128, "<FNC1><SOH>"));
        Assert.Equal("<FNC1>", EzpxBarcodeText.ToDisplay(BarCodeType.EAN128, "&G"));
    }

    [Fact]
    public void StoredControlSequencesEncodeIdenticalBarsToRawControlBytes()
    {
        var code = new EzpxBarCode { Symbology = BarCodeType.Code128Auto };
        var fromEscapes = BarcodeEncoder.Encode(code, "&S(1)A&S(3)&S(13)&S(10)");
        var fromRaw = BarcodeEncoder.Encode(code, "\u0001A\u0003\r\n");
        Assert.Equal(fromEscapes.Bars, fromRaw.Bars);
        Assert.Equal(fromRaw.Width, fromEscapes.Width);
        Assert.True(BarcodeEncoder.Encode(code, "&G").Bars.Count > 0);
    }
}
