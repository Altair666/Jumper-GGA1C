using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Fonts;

/// <summary>
/// Экранные образы встроенных шрифтов принтера — таблицы IBfonts/IBfonts300
/// (QLabelSDK/Text.cs:3114–3155): семейство и высота растра в точках файла. Таблица перенесена
/// портом печати (EzplJob.Shapes.BuiltInScreenFont) и проверена эталонами; канва редактора (П17)
/// берёт из неё размер встроенного текста — там FontHeight множитель растра, а не пункты.
/// </summary>
public static class BuiltInScreenFonts
{
    public static (string Family, float Pixels) ScreenFont(FontIDs id, float dpi)
    {
        bool lowDpi = dpi < 250f;
        int index = (int)id;
        if (lowDpi && index > (int)FontIDs.I)
        {
            index = (int)FontIDs.I;
        }
        return index switch
        {
            0 or 4 => ("Arial", 33f),
            1 => ("Arial", 16f),
            2 => ("Arial", 22f),
            3 => ("Arial", 27f),
            5 => ("Arial", 38f),
            6 => ("Arial", 50f),
            7 => ("Arial", 66f),
            8 => ("Arial", 83f),
            9 => lowDpi ? ("Courier New", 26f) : ("Arial", 100f),
            10 => ("Courier New", 26f),
            // GoLabel здесь падает (индекс вне таблицы из 11 шрифтов).
            _ => throw new NotSupportedException($"Встроенный шрифт {id}: в GoLabel нет его экранного образа."),
        };
    }
}
