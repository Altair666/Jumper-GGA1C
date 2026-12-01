// Межстрочный шаг текста на канве редактора (П17.6, решение пользователя 1.12.2026):
// тот же замер, что у печати (EzplJob.LineAdvance — Font.Height через GDI+), но на ЕДИНИЦУ
// кегля: канва умножает на текущий FontHeight и получает шаг строк, который напечатается.
// НЕ ДЛЯ ПЕЧАТИ: у печати свой точный расчёт (без обратного деления на кегль).
using System.Runtime.Versioning;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Fonts;

[SupportedOSPlatform("windows")]
public static class PrinterTextMetrics
{
    /// <summary>
    /// Шаг строки в точках на единицу FontHeight: встроенный шрифт принтера — высота строки
    /// экранного образа слота (множитель = 1); TrueType — высота строки шрифта FontCmd на
    /// пункт кегля. Условия — те же ветки, что у LineAdvance печати: остальное печать
    /// многострочным шагом не переносит → null (канва рисует 1,2 кегля, как раньше).
    /// </summary>
    public static float? LineAdvancePerFontUnitDots(EzpxText t, float dpi)
    {
        try
        {
            if (t.FontType == FontSource.BuiltIn_Bitmap_Font)
            {
                var (family, pixels) = BuiltInScreenFonts.ScreenFont(t.FontId, dpi);
                return GdiPlusFonts.FontHeight(family, 0, pixels);
            }
            if (t.FontType == FontSource.TrueType_Font
                && t.FontId is not (FontIDs.Default or >= FontIDs.BuiltIn_1) && t.BTrueType)
            {
                int emPixels = (int)Math.Round(dpi / 72f * t.FontHeight, 0);
                if (t.FontHeight > 0 && emPixels > 0)
                {
                    int style = (t.Bold ? 1 : 0) | (t.Italic ? 2 : 0)
                        | (t.Underline ? 4 : 0) | (t.Strikeout ? 8 : 0);
                    return GdiPlusFonts.FontHeight(t.FontFamily, style, emPixels) / t.FontHeight;
                }
            }
            return null;
        }
        catch (Exception ex) when (ex is NotSupportedException or ArgumentException)
        {
            // Нет такого слота/семьи — канва рисует шаг «1,2 кегля», печать этого блока и
            // раньше не собиралась (тот же отказ, что в LineAdvance).
            return null;
        }
    }
}
