namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>Символики из UC_Barcode_1D GoLabel II. Имена в списке и имена атрибутов EZPX различаются.</summary>
public static class EzpxBarcodeSymbologies
{
    // В ru-RU нет langBarCodeType0..52.Text: GoLabel берёт подписи из основных ресурсов QlabelDlg.
    public static IReadOnlyList<(BarCodeType Type, string Caption)> Options { get; } = Array.AsReadOnly(new (BarCodeType, string)[]
    {
        (BarCodeType.Code39Extended, "Code 39 Extended"),
        (BarCodeType.Code39ExtendedCheckDigit, "Code 39 Extended Check Digit"),
        (BarCodeType.Code39, "Code 39"),
        (BarCodeType.Code39CheckDigit, "Code 39 Check Digit"),
        (BarCodeType.EAN8, "EAN-8"),
        (BarCodeType.EAN8Add2, "EAN-8 Add On 2"),
        (BarCodeType.EAN8Add5, "EAN-8 Add On 5"),
        (BarCodeType.EAN13, "EAN-13"),
        (BarCodeType.EAN13Add2, "EAN-13 Add On 2"),
        (BarCodeType.EAN13Add5, "EAN-13 Add On 5"),
        (BarCodeType.UPCA, "UPC-A"),
        (BarCodeType.UPCAAdd2, "UPC-A Add On 2"),
        (BarCodeType.UPCAAdd5, "UPC-A Add On 5"),
        (BarCodeType.UPCE, "UPC-E"),
        (BarCodeType.UPCEAdd2, "UPC-E Add On 2"),
        (BarCodeType.UPCEAdd5, "UPC-E Add On 5"),
        (BarCodeType.I2of5, "Interleaved 2 of 5"),
        (BarCodeType.I2of5CheckDigit, "Interleaved 2 of 5 Check Digit"),
        (BarCodeType.Codabar, "Codabar"),
        (BarCodeType.Code93, "Code 93"),
        (BarCodeType.Code128Auto, "Code 128 Auto"),
        (BarCodeType.Code128Subset, "Code 128 Subset"),
        (BarCodeType.UCC128, "UCC 128"),
        (BarCodeType.PostNet, "Postnet"),
        (BarCodeType.DUN14, "DUN-14 ITF"),
        (BarCodeType.EAN128, "GS1-128"),
        (BarCodeType.Plessy, "Plessey"),
        (BarCodeType.RPS128, "RPS128"),
        (BarCodeType.ChinaPost, "ChinaPost"),
        (BarCodeType.HIBC, "HIBC"),
        (BarCodeType.I2of5ShippingBearerBar, "Interleaved 2 of 5 Shipping Bearer Bar"),
        (BarCodeType.UCC128KMart, "UCC 128 KMart"),
        (BarCodeType.UCC128RANDAN, "UCC 128 RANDAN"),
        (BarCodeType.Telepen, "Telepen"),
        (BarCodeType.FIM, "FIM"),
        (BarCodeType.MSI1Mod10, "MSI OneMod10"),
        (BarCodeType.MSI2Mod10, "MSI TwoMod10"),
        (BarCodeType.MSI1Mod1110, "MSI Mod11AndMod10"),
        (BarCodeType.MSI1NoCheck, "MSI NoCheck"),
        (BarCodeType.GermanPost, "GermanPost"),
        (BarCodeType.Planet, "Planet"),
        (BarCodeType.Code11, "Code 11"),
        (BarCodeType.Standard2of5, "Standard 2 of 5"),
        (BarCodeType.Industrial2of5, "Industrial 2 of 5"),
        (BarCodeType.Logmars, "Logmars"),
        (BarCodeType.ISBT, "ISBT"),
        (BarCodeType.Code32, "Code 32"),
        (BarCodeType.Code39CheckDigitStart, "Code 39 Check Digit with *"),
        (BarCodeType.Code39Start, "Code 39 with *"),
        (BarCodeType.Matrix2of5, "Matrix 2 of 5"),
        (BarCodeType.Pharmacode, "Pharmacode"),
        (BarCodeType.Code128CheckDigit, "Code 128 CheckDigit"),
        (BarCodeType.EAN13P7, "EAN-13 (P7 Check Digit)"),
    });

    /// <summary>Данные по умолчанию из BarcodeGlobal.BarCodeDefault в GoLabel II.
    /// Code 39 сохраняет прежний пример редактора.</summary>
    internal static string InsertionData(BarCodeType type) => type switch
    {
        BarCodeType.EAN8 => "1234567",
        BarCodeType.EAN8Add2 => "123456712",
        BarCodeType.EAN8Add5 => "123456712345",
        BarCodeType.EAN13 => "123456789000",
        BarCodeType.EAN13Add2 => "12345678900012",
        BarCodeType.EAN13Add5 => "12345678900012345",
        BarCodeType.UPCA => "12345678901",
        BarCodeType.UPCAAdd2 => "1234567890112",
        BarCodeType.UPCAAdd5 => "1234567890112345",
        BarCodeType.UPCE => "123456",
        BarCodeType.UPCEAdd2 => "12345612",
        BarCodeType.UPCEAdd5 => "12345612345",
        BarCodeType.Codabar => "A4321B",
        BarCodeType.UCC128 => "00001234560000000018",
        BarCodeType.DUN14 => "1234567890123",
        BarCodeType.Plessy or BarCodeType.HIBC => "12345",
        BarCodeType.RPS128 => "123456789012345678901",
        BarCodeType.ChinaPost => "12",
        BarCodeType.I2of5ShippingBearerBar => "012345678901234",
        BarCodeType.UCC128KMart => "012345678912345678",
        BarCodeType.UCC128RANDAN => "0123456789ABCDEFGHIJKLMNOPQRSTUVWX",
        BarCodeType.Telepen => "12345678",
        BarCodeType.FIM => "A",
        BarCodeType.MSI1Mod10 or BarCodeType.MSI2Mod10 or BarCodeType.MSI1Mod1110 or BarCodeType.MSI1NoCheck
            or BarCodeType.Planet or BarCodeType.Code11 or BarCodeType.Standard2of5 or BarCodeType.Industrial2of5
            or BarCodeType.Logmars or BarCodeType.Matrix2of5 => "123456",
        BarCodeType.GermanPost => "81739083002",
        BarCodeType.ISBT => "=W000007123456",
        BarCodeType.Code32 => "026089019",
        BarCodeType.EAN13P7 => "123456789012",
        BarCodeType.Code39 or BarCodeType.PostNet or BarCodeType.Pharmacode => "1234",
        _ => "4321",
    };

    public static bool TryParse(string? value, out BarCodeType type) =>
        Enum.TryParse(value, out type) && Enum.IsDefined(type) && type.ToString() == value;
}
