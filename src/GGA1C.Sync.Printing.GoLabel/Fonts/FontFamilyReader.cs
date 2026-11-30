using System;
using System.IO;
using System.Linq;
using System.Drawing.Text;

namespace GGA1C.Sync.Printing.GoLabel.Fonts;

/// <summary>
/// Чтение семейства из файла TTF/OTF (П17): PrivateFontCollection на временном файле. Хранилище
/// шрифтов имена семейств не хранит — их читают при загрузке и при отдаче в редактор.
/// </summary>
public static class FontFamilyReader
{
    /// <summary>Это вообще файл шрифта: TTF (00 01 00 00), OTF (OTTO) или «true».</summary>
    public static bool HasFontMagic(byte[] bytes)
    {
        return bytes is [{ } b0, { } b1, { } b2, { } b3]
            && (b0 == 0x00 && b1 == 0x01 && b2 == 0x00 && b3 == 0x00
                || b0 == 'O' && b1 == 'T' && b2 == 'T' && b3 == 'O'
                || b0 == 't' && b1 == 'r' && b2 == 'u' && b3 == 'e');
    }

    /// <summary>Имя семейства; не шрифт или не читается — null.</summary>
    public static string? TryReadFamily(byte[] bytes)
    {
        if (!HasFontMagic(bytes))
        {
            return null;
        }
        var temp = Path.Combine(Path.GetTempPath(), "gga1c-font-" + Guid.NewGuid().ToString("N") + ".ttf");
        try
        {
            File.WriteAllBytes(temp, bytes);
            using var fonts = new PrivateFontCollection();
            fonts.AddFontFile(temp);
            return fonts.Families.Select(f => f.Name).FirstOrDefault();
        }
        catch (Exception)
        {
            // Битый или редкий формат — считаем «не шрифт»; решение о загрузке примет вызывающий.
            return null;
        }
        finally
        {
            try { File.Delete(temp); } catch { /* занят антивирусом — во временных и ладно */ }
        }
    }
}
