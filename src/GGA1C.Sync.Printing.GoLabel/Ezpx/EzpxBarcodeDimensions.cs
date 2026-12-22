namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

public enum BarcodeDimension { Height, Narrow, Wide }

/// <summary>Размеры полос, а не габариты штрихкода с подписью (GoLabel II, UC_Barcode_1D).</summary>
public static class EzpxBarcodeDimensions
{
    public static bool CanEdit(EzpxBarCode barcode) =>
        barcode.Symbology == BarCodeType.Code39 && barcode.Direction == Orientation.Angle0
        && barcode.CaptionAlignment is CaptionType.TopAndLeft or CaptionType.BottomAndCenter;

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
