// Центрирование объекта при печати (PageAlignment="Center", ChkCenter «Центр при печати»).
// Источник: QLabel.PageAlignToCenter (QLabel.cs:1878) — вызывается только при печати перед
// PrintMyToString(lo[i].X, lo[i].Y), на канве и в XML объект не сдвигается. Здесь вместо
// мутации модели считаем смещение координат печати (dx, dy), эквивалентное новым s.X/s.Y.
using System.Xml.Linq;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Raster;

namespace GGA1C.Sync.Printing.GoLabel.Ezpl;

public sealed partial class EzplJob
{
    private (float X, float Y) PageAlignOffset(EzpxShape shape, float x, float y)
    {
        if (shape.PageAlignment != PageAlignment.Center || shape is not EzpxGraphic g)
        {
            return (x, y);
        }
        if (shape.Direction is not (Orientation.Angle0 or Orientation.Angle90 or Orientation.Angle180 or Orientation.Angle270))
        {
            return (x, y);
        }

        int num = UnrotatedWidthDots(g);
        var sp = Setup;
        float effDpi = sp.Dpi == 203f ? 200f : sp.Dpi;
        float factor = Units.ConvertFactor(sp.UnitType, effDpi);
        int pageW = (int)Math.Round(factor * sp.LabelWidth, 0);
        int pageH = (int)Math.Round(factor * sp.LabelLength, 0);
        var r = g.BoundRect;
        float newX, newY;

        if (shape.Direction is Orientation.Angle0 or Orientation.Angle180)
        {
            int cellW = (pageW - sp.LeftMargin * 2) / Math.Max(1, sp.Layout.HorAcross);
            int bx = Math.Max(0, (cellW - num) / 2);
            if (shape.Direction == Orientation.Angle0)
            {
                newX = bx;
                newY = r.Y;
            }
            else
            {
                newX = bx + num;
                newY = r.Y + r.Height;
            }
        }
        else
        {
            int cellH = (pageH - sp.TopMargin * 2) / Math.Max(1, sp.Layout.VerAcross);
            int by = Math.Max(0, (cellH - num) / 2);
            if (shape.Direction == Orientation.Angle90)
            {
                newX = r.X + r.Width;
                newY = by;
            }
            else
            {
                newX = r.X;
                newY = by + num;
            }
        }

        int dx = (int)Math.Round(newX, 0) - shape.XInPixel;
        int dy = (int)Math.Round(newY, 0) - shape.YInPixel;
        return (x + dx, y + dy);
    }

    private int UnrotatedWidthDots(EzpxGraphic g)
    {
        string data;
        try
        {
            data = FillPrintingData(g, bformat: false);
        }
        catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException or ArgumentException or FormatException)
        {
            data = g.Data;
        }

        try
        {
            if (g is EzpxRasterShape raster && TwoDBarcode.IsTwoD(raster.TypeName))
            {
                using var bmp = TwoDBarcode.RenderBitmap(raster.TypeName, data, raster.Element, raster.Direction, Dpi);
                if (bmp == null) return 0;
                return raster.Direction is Orientation.Angle90 or Orientation.Angle90_Vertical
                    or Orientation.Angle270 or Orientation.Angle270_Vertical ? bmp.Height : bmp.Width;
            }
            if (g is EzpxBarCode barCode)
            {
                using var bmp = RasterShapeBitmaps.BarCodeBitmap(barCode, data, Dpi);
                if (bmp == null) return 0;
                return barCode.Direction is Orientation.Angle90 or Orientation.Angle90_Vertical
                    or Orientation.Angle270 or Orientation.Angle270_Vertical ? bmp.Height : bmp.Width;
            }
        }
        catch (Exception ex) when (ex is NotSupportedException or InvalidOperationException or ArgumentException or FormatException)
        {
            return 0;
        }
        return (int)Math.Round(g.BoundRect.Width, 0);
    }
}
