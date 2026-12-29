using System.Globalization;
using System.Xml.Linq;

namespace GGA1C.Sync.Printing.GoLabel.Ezpx;

/// <summary>
/// Согласованная запись координат во все места XML, которые читает QLabelSDK (XmlSerializer):
/// атрибуты X/Y и AlignPointX/Y, а внутри BoundRect — плоские X/Y/Width/Height и вложенные
/// Location/Size. В GoLabel сеттер X ставит и qx, и alignPoint, но при чтении XML атрибут
/// AlignPointX идёт после X и перезаписывает точку привязки своим (устаревшим) значением.
/// Объекты, чей Draw стартует от alignPoint (DataMatrix, CodaBlockF, HanXin, GS1DataBar и др.),
/// после перемещения с одним лишь новым X/Y открывались в GoLabel2 на старом месте или в (0,0).
/// </summary>
internal static class ShapePositionXml
{
    public static string Num(float value) => value.ToString("R", CultureInfo.InvariantCulture);

    public static void SetAnchorX(XElement e, float x)
    {
        e.SetAttributeValue("X", Num(x));
        e.SetAttributeValue("AlignPointX", Num(x));
    }

    public static void SetAnchorY(XElement e, float y)
    {
        e.SetAttributeValue("Y", Num(y));
        e.SetAttributeValue("AlignPointY", Num(y));
    }

    public static void SetAnchor(XElement e, float x, float y)
    {
        SetAnchorX(e, x);
        SetAnchorY(e, y);
    }

    /// <summary>Поле BoundRect (<c>X</c>, <c>Y</c>, <c>Width</c> или <c>Height</c>) + его копия в Location/Size.</summary>
    public static void SetBoundRectField(XElement e, string field, float value)
    {
        if (e.Element("BoundRect") is not { } b) return;
        b.SetElementValue(field, Num(value));
        var nested = field switch
        {
            "X" or "Y" => b.Element("Location"),
            "Width" or "Height" => b.Element("Size"),
            _ => null,
        };
        nested?.SetElementValue(field, Num(value));
    }

    public static void SetBoundRectSize(XElement e, float w, float h)
    {
        SetBoundRectField(e, "Width", w);
        SetBoundRectField(e, "Height", h);
        e.SetElementValue("BoundRectWidth", Num(w));
        e.SetElementValue("BoundRectHeight", Num(h));
    }
}
