using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

/// <summary>Матрицы и веса GoLabel II ImageAccess.DitherImage, после масштабирования до BoundRect.</summary>
[SupportedOSPlatform("windows")]
internal static class ImageHalftones
{
    private static readonly byte[,] Clustered =
    {
        { 115, 144, 129, 107, 79, 93 }, { 159, 239, 222, 66, 8, 18 },
        { 175, 190, 206, 53, 41, 29 }, { 100, 73, 86, 122, 152, 137 },
        { 59, 3, 13, 167, 247, 230 }, { 47, 35, 23, 183, 198, 214 },
    };
    private static readonly byte[,] Dispersed =
    {
        { 3, 231, 44, 212, 5, 216, 34, 198 }, { 113, 51, 175, 105, 118, 55, 161, 93 },
        { 25, 184, 13, 250, 28, 188, 16, 236 }, { 148, 81, 130, 66, 152, 85, 135, 70 },
        { 8, 221, 37, 202, 1, 226, 41, 207 }, { 122, 58, 166, 97, 109, 48, 170, 101 },
        { 31, 193, 19, 240, 22, 179, 10, 245 }, { 157, 89, 139, 73, 143, 77, 126, 62 },
    };

    public static void Apply(Bitmap bitmap, string mode)
    {
        var matrix = mode switch { "Clustered" => Clustered, "Dispersed" => Dispersed, _ => null };
        bool diffusion = mode == "Diffusion";
        if (matrix is null && !diffusion)
        {
            Raster1Bit.DitherDefault(bitmap);
            return;
        }

        int width = bitmap.Width, height = bitmap.Height, period = matrix?.GetLength(0) ?? 0;
        var data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
        try
        {
            byte[] row = new byte[width * 3];
            // Отступ в одну ячейку с каждой стороны заменяет проверки крайних столбцов.
            float[] errors = diffusion ? new float[width + 2] : [];
            float[] next = diffusion ? new float[width + 2] : [];
            for (int y = 0; y < height; y++)
            {
                var scan = data.Scan0 + y * data.Stride;
                Marshal.Copy(scan, row, 0, row.Length);
                for (int x = 0, p = 0; x < width; x++, p += 3)
                {
                    float light = 0.114f * row[p] + 0.587f * row[p + 1] + 0.299f * row[p + 2] + 0.5f;
                    byte output;
                    if (diffusion)
                    {
                        light += errors[x + 1];
                        output = light > 128 ? (byte)255 : (byte)0;
                        var error = light - output;
                        errors[x + 2] += 0.4375f * error;
                        next[x + 2] += 0.0625f * error;
                        next[x + 1] += 0.3125f * error;
                        next[x] += 0.1875f * error;
                    }
                    else
                    {
                        output = light >= matrix![y % period, x % period] ? (byte)255 : (byte)0;
                    }
                    row[p] = row[p + 1] = row[p + 2] = output;
                }
                Marshal.Copy(row, 0, scan, row.Length);
                if (diffusion)
                {
                    (errors, next) = (next, errors);
                    Array.Clear(next);
                }
            }
        }
        finally
        {
            bitmap.UnlockBits(data);
        }
    }
}
