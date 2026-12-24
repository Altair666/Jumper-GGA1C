namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public enum BarcodeDimension { Height, Narrow, Wide }

/// <summary>Размеры полос, а не габариты штрихкода с подписью (GoLabel II, UC_Barcode_1D).</summary>
public static class EzpxBarcodeDimensions
{
    public static bool CanEdit(EzpxBarCode barcode) =>
        EzpxBarcodeProperties.Supports(barcode.Symbology) && barcode.Direction is >= Orientation.Angle0 and <= Orientation.Angle270
        && Enum.IsDefined(barcode.CaptionAlignment);

    public static bool IsPostal(BarCodeType type) => type is BarCodeType.Planet or BarCodeType.PostNet;

    public static bool Enabled(BarcodeDimension dimension, BarCodeType type) => !IsPostal(type)
        && (dimension != BarcodeDimension.Wide || EzpxBarcodeProperties.HasWide(type));

    public static (float Height, float Module) PostalSize(float dpi) => dpi switch { 600 => (90, 10), 300 => (45, 7), _ => (30, 5) };

    public static (float Min, float Max, string Caption) Get(BarcodeDimension dimension) => dimension switch
    {
        BarcodeDimension.Height => (24f, 1200f, "Высота"),
        BarcodeDimension.Narrow => (1f, 30f, "Узкая линия"),
        BarcodeDimension.Wide => (2f, 60f, "Широкая линия"),
        _ => throw new ArgumentOutOfRangeException(nameof(dimension)),
    };

    // Масштаб панели GoLabel II (Func.GetDpiZoom), отдельно от масштаба координат шаблона.
    public static double DotsPerMillimetre(float dpi) => dpi switch { 600f => 24, 300f => 12, _ => 8 };
}
