// П17.6 (решение 1.12): межстрочный шаг блока на канве — на единицу кегля, тем же замером,
// что печать (LineAdvance: высота строки Font.Height через GDI+). Условия веток — как у
// LineAdvance: что печать шагом не переносит, канва рисует по-старому (1,2 кегля) → null.
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Fonts;
using Shouldly;
using Xunit;

namespace GGA1C.Sync.Printing;

public class PrinterTextMetricsTests
{
    [Fact]
    public void Встроенный_шрифт_шаг_на_единицу_равен_высоте_строки_слота()
    {
        var text = new EzpxText { FontType = FontSource.BuiltIn_Bitmap_Font, FontId = FontIDs.Default, FontHeight = 2f };

        float? perUnit = PrinterTextMetrics.LineAdvancePerFontUnitDots(text, 203f);

        var (family, pixels) = BuiltInScreenFonts.ScreenFont(FontIDs.Default, 203f);
        int printAdvance = GdiPlusFonts.FontHeight(family, 0, pixels);
        perUnit.ShouldNotBeNull();
        // Печать (LineAdvance) даёт GdiH × FontHeight — канва с perUnit × кегль совпадает.
        perUnit.Value.ShouldBe(printAdvance);
        perUnit.Value.ShouldBeGreaterThan(pixels);
    }

    [Fact]
    public void TrueType_шаг_на_пункт_из_высоты_строки_FontCmd()
    {
        var text = new EzpxText
        {
            FontType = FontSource.TrueType_Font, FontFamily = "Arial",
            FontHeight = 12f, FontWidth = 12f, FontId = FontIDs.A,
        };

        float? perPoint = PrinterTextMetrics.LineAdvancePerFontUnitDots(text, 203f);

        int emPixels = (int)Math.Round(203f / 72f * 12f, 0);
        perPoint.ShouldNotBeNull();
        perPoint.Value.ShouldBe(GdiPlusFonts.FontHeight("Arial", 0, emPixels) / 12f);
        // Точек на пункт кегля: em × коэффициент строки Arial (~1,15) / 12 — у 203 dpi это ~3,3.
        perPoint.Value.ShouldBeGreaterThan(2f);
        perPoint.Value.ShouldBeLessThan(4f);
    }

    [Fact]
    public void Непереносимые_печатью_варианты_дают_null()
    {
        var download = new EzpxText { FontType = FontSource.DownLoad_Bitmap_Font, FontHeight = 1f };
        PrinterTextMetrics.LineAdvancePerFontUnitDots(download, 203f).ShouldBeNull();

        // TrueType, приписанный слоту принтера (FontId Default) — печать шагом этим путём
        // не идёт (та же ветка LineAdvance).
        var slotTtf = new EzpxText
        {
            FontType = FontSource.TrueType_Font, FontId = FontIDs.Default,
            FontFamily = "Arial", FontHeight = 12f,
        };
        PrinterTextMetrics.LineAdvancePerFontUnitDots(slotTtf, 203f).ShouldBeNull();
    }
}
