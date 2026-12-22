using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

[SupportedOSPlatform("windows")]
internal static class TextRasterGeometry
{
    // GoLabel ImageAccess.GraphicsRotation для правого угла.
    public static Bitmap RotateQuarter(Bitmap source, Orientation direction)
    {
        bool sideways = direction is Orientation.Angle90 or Orientation.Angle270;
        int width = source.Width, height = source.Height;
        var result = new Bitmap(sideways ? height : width, sideways ? width : height, PixelFormat.Format24bppRgb);
        using var g = Graphics.FromImage(result);
        g.Clear(Color.White);
        switch (direction)
        {
            case Orientation.Angle90: g.TranslateTransform(height, 0); g.RotateTransform(90); break;
            case Orientation.Angle180: g.TranslateTransform(width, height); g.RotateTransform(180); break;
            case Orientation.Angle270: g.TranslateTransform(0, width); g.RotateTransform(270); break;
        }
        g.DrawImage(source, 0, 0);
        return result;
    }

    // WindowText.RotateImage: произвольный угол вокруг центра до применения Direction.
    public static Bitmap RotateAngle(Bitmap source, float angle)
    {
        double radians = Math.PI * angle / 180;
        double sin = Math.Abs(Math.Sin(radians)), cos = Math.Abs(Math.Cos(radians));
        int width = Math.Max(1, (int)(cos * source.Width + sin * source.Height));
        int height = Math.Max(1, (int)(sin * source.Width + cos * source.Height));
        var result = new Bitmap(width, height);
        using var g = Graphics.FromImage(result);
        g.TranslateTransform(width / 2f, height / 2f);
        g.RotateTransform(angle);
        g.TranslateTransform(-source.Width / 2f, -source.Height / 2f);
        g.DrawImage(source, new Rectangle(0, 0, source.Width, source.Height));
        return result;
    }

    public static Bitmap Crop(Bitmap source, Rectangle area, bool inverse)
    {
        var result = new Bitmap(area.Width, area.Height, PixelFormat.Format24bppRgb);
        using var g = Graphics.FromImage(result);
        g.Clear(inverse ? Color.Black : Color.White);
        g.DrawImage(source, new Rectangle(0, 0, area.Width, area.Height), area, GraphicsUnit.Pixel);
        return result;
    }

    // Graphic.Crop: ищем строки/столбцы с цветом знака, оставляем граничный пиксель.
    // Для рамки обрезается только высота текста, ширина колонки не меняется.
    public static Bitmap TrimSpace(Bitmap source, bool inverse, bool trimWidth)
    {
        int width = source.Width, height = source.Height;
        int left = width, top = height, right = -1, bottom = -1;
        byte ink = inverse ? (byte)255 : (byte)0;
        var bits = source.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        try
        {
            var row = new byte[width * 3];
            for (int y = 0; y < height; y++)
            {
                Marshal.Copy(bits.Scan0 + y * bits.Stride, row, 0, row.Length);
                for (int x = 0; x < width; x++)
                {
                    if (row[x * 3 + 2] != ink) continue;
                    top = Math.Min(top, y);
                    bottom = y;
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                }
            }
        }
        finally
        {
            source.UnlockBits(bits);
        }
        if (right < 0) return source;
        var area = Rectangle.FromLTRB(trimWidth ? Math.Max(0, left - 1) : 0, Math.Max(0, top - 1),
            trimWidth ? Math.Min(width, right + 2) : width, Math.Min(height, bottom + 2));
        if (area.Size == source.Size) return source;
        var trimmed = Crop(source, area, inverse);
        source.Dispose();
        return trimmed;
    }

    public static Point WrappedTextOrigin(EzpxRasterShape shape, Bitmap bitmap) => new(
        shape.XInPixel - (shape.Direction is Orientation.Angle90 or Orientation.Angle180 ? bitmap.Width : 0),
        shape.YInPixel - (shape.Direction is Orientation.Angle180 or Orientation.Angle270 ? bitmap.Height : 0));
}
