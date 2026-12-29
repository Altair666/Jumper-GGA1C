using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Text;

namespace GGA1C.Sync.Printing.GoLabel.Preview;

/// <summary>
/// Переводит отрисованный штрихкод в один векторный SVG path в точках принтера.
/// Чёрные полосы/модули/подпись сканируются по столбцам и сливаются по вертикали в прямоугольники,
/// поэтому 1D-полоса — один прямоугольник независимо от высоты. Белый фон (в т.ч. прозрачный
/// после MakeTransparent) и светлые антиалиасные пиксели подписи не попадают в путь.
/// </summary>
public static class VectorPathTrace
{
    public static string? FromPng(byte[] png)
    {
        using var stream = new MemoryStream(png, writable: false);
        using var bitmap = new Bitmap(stream);
        return FromBitmap(bitmap);
    }

    public static string? FromBitmap(Bitmap bitmap)
    {
        int width = bitmap.Width, height = bitmap.Height;
        if (width <= 0 || height <= 0) return null;

        using var argb = new Bitmap(width, height, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(argb))
        {
            g.Clear(Color.Transparent);
            g.DrawImageUnscaled(bitmap, 0, 0);
        }
        var data = argb.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        int stride = data.Stride;
        byte[] pixels = new byte[Math.Abs(stride) * height];
        System.Runtime.InteropServices.Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
        argb.UnlockBits(data);

        // Активные вертикальные отрезки: ключ y0 → экземпляр текущего отрезка.
        // Сравнение по ссылке (а не ContainsKey по y0): когда широкая полоса сужается до
        // более короткого отрезка с тем же y0 (например, левая грань finder-квадрата QR),
        // новый отрезок занимает тот же ключ y0 — без проверки ссылки старый отрезок терялся
        // и модули штрихкода пропадали на канве (1.0.42).
        var active = new Dictionary<int, Run>();
        var rects = new List<(int X, int Y, int W, int H)>();
        // Порог яркости 128 в единицах (R*299+G*587+B*114), т.е. 128*1000; подложка белая.

        for (int x = 0; x < width; x++)
        {
            int rowOffset = x * 4;
            var next = new Dictionary<int, Run>();
            int y = 0;
            while (y < height)
            {
                while (y < height && !IsDark(pixels, y * stride + rowOffset)) y++;
                if (y >= height) break;
                int y0 = y;
                while (y < height && IsDark(pixels, y * stride + rowOffset)) y++;
                if (active.TryGetValue(y0, out var prev) && prev.Y1 == y)
                    next[y0] = prev;
                else
                    next[y0] = new Run(x, y);
            }
            foreach (var pair in active)
            {
                if (!next.TryGetValue(pair.Key, out var cur) || !ReferenceEquals(cur, pair.Value))
                    rects.Add((pair.Value.X0, pair.Key, x - pair.Value.X0, pair.Value.Y1 - pair.Key));
            }
            active = next;
        }
        foreach (var pair in active)
            rects.Add((pair.Value.X0, pair.Key, width - pair.Value.X0, pair.Value.Y1 - pair.Key));

        if (rects.Count == 0) return null;
        var sb = new StringBuilder(rects.Count * 20);
        foreach (var (rx, ry, rw, rh) in rects)
        {
            if (rw <= 0 || rh <= 0) continue;
            sb.Append('M').Append(rx.ToString(CultureInfo.InvariantCulture))
              .Append(' ').Append(ry.ToString(CultureInfo.InvariantCulture))
              .Append('h').Append(rw.ToString(CultureInfo.InvariantCulture))
              .Append('v').Append(rh.ToString(CultureInfo.InvariantCulture))
              .Append("h-").Append(rw.ToString(CultureInfo.InvariantCulture))
              .Append('z');
        }
        return sb.Length == 0 ? null : sb.ToString();
    }

    private sealed class Run(int x0, int y1)
    {
        public readonly int X0 = x0;
        public readonly int Y1 = y1;
    }

    private static bool IsDark(byte[] p, int i)
    {
        byte b = p[i], g = p[i + 1], r = p[i + 2], a = p[i + 3];
        int lum = r * 299 + g * 587 + b * 114;
        // Прозрачный белый (a=0) даёт 255000*255 — светлее порога; плотный чёрный — 0.
        return (long)lum * a + 255000L * (255 - a) < 128000L * 255L;
    }
}
