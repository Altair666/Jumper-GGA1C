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
    public static bool HasFontMagic(byte[]? bytes)
    {
        // Осторожно: список-паттерн [a, b, c, d] требует РОВНО 4 элемента — у шрифта их больше.
        if (bytes == null || bytes.Length < 4)
        {
            return false;
        }
        return bytes[0] == 0x00 && bytes[1] == 0x01 && bytes[2] == 0x00 && bytes[3] == 0x00
            || bytes[0] == 'O' && bytes[1] == 'T' && bytes[2] == 'T' && bytes[3] == 'O'
            || bytes[0] == 't' && bytes[1] == 'r' && bytes[2] == 'u' && bytes[3] == 'e';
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
