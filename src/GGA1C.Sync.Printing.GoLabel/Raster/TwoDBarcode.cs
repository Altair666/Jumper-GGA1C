// 2D-штрихкоды панели «Другие виды штрихкодов» (QR, DataMatrix, Aztec, PDF417, Micro PDF417,
// CODABLOCK F, DotCode, Han Xin, MaxiCode, GS1 DataBar, GS1 Composite).
// Кодирование — NeoEncoderCore (проект GGA1C.Sync.Printing.Barcodes), настройки берутся из XML
// объекта GoLabel (те же атрибуты/дети, что читает QLabelSDK), чтобы растр на канве и растр Q
// совпадали с нативной командой EZPL. Сама команда EZPL пишется в Ezpl/TwoDNative.cs.
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.Versioning;
using System.Text;
using System.Xml.Linq;
using NeoEncoderCore;
using Neodynamic.SDK.Barcode;
using GGA1C.Sync.Printing.GoLabel.Ezpx;

namespace GGA1C.Sync.Printing.GoLabel.Raster;

public static class TwoDBarcode
{
    public static readonly IReadOnlySet<string> TypeNames = new HashSet<string>(StringComparer.Ordinal)
    {
        "QRCode", "DataMatrix", "Aztec", "Pdf417", "MicroPdf417", "CodaBlockF",
        "DotCode", "HanXin", "MaxiCode", "GS1DataBar", "GS1Composite",
    };

    public static bool IsTwoD(string? typeName) => typeName != null && TypeNames.Contains(typeName);

    /// <summary>Все 2D-коды панели рисуются превью (CODABLOCK F — своим энкодером CodablockFEncoder, печать — B052).</summary>
    public static bool HasPreview(string typeName) => IsTwoD(typeName);

    public static string Val(XElement? e, string name, string fallback)
    {
        if (e == null) return fallback;
        var a = e.Attribute(name)?.Value;
        if (!string.IsNullOrEmpty(a)) return a;
        var c = e.Element(name)?.Value;
        return string.IsNullOrEmpty(c) ? fallback : c;
    }

    public static int IntVal(XElement? e, string name, int fallback) =>
        int.TryParse(Val(e, name, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : fallback;

    public static float FloatVal(XElement? e, string name, float fallback) =>
        float.TryParse(Val(e, name, ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && float.IsFinite(v) ? v : fallback;

    public static bool BoolVal(XElement? e, string name, bool fallback) =>
        bool.TryParse(Val(e, name, ""), out var v) ? v : fallback;

    internal static Encoding EncodingOf(int codePage)
    {
        if (codePage == 0) codePage = 1251; // ANSI стенда ru-RU (GoLabel GetCodePage(0) -> системная ANSI)
        try
        {
            return Encoding.GetEncoding(codePage);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException)
        {
            return Encoding.UTF8;
        }
    }

    public static int ByteLenEzpl(string text)
    {
        var n = 0;
        foreach (var ch in text) n += ch < 256 ? 1 : 2;
        return n;
    }

    public static CaptionType CaptionAlignmentOf(EzpxShape shape)
    {
        var def = shape.TypeName is "GS1DataBar" or "GS1Composite" or "HanXin"
            ? CaptionType.BottomAndLeft : CaptionType.None;
        var raw = Val(shape.Element, "CaptionAlignment", "");
        if (raw.Length == 0) return def;
        if (Enum.TryParse<CaptionType>(raw, true, out var c) && Enum.IsDefined(c)) return c;
        return def;
    }

    public static bool BuiltinFontOf(EzpxShape shape) =>
        BoolVal(shape.Element, "bBuiltinFont", shape.TypeName is not ("DotCode" or "HanXin"));

    /// <summary>Печатается ли объект нативной командой EZPL (как PrintMyToString у GoLabel, с учётом наших поддержанных команд).</summary>
    public static bool PrintsNative(EzpxRasterShape shape)
    {
        if (!IsTwoD(shape.TypeName)) return false;
        switch (shape.TypeName)
        {
            case "HanXin":
                // Нативной команды EZPL нет — всегда растр Q нашим кодером.
                return false;
            case "QRCode":
                return CaptionAlignmentOf(shape) == CaptionType.None
                    && string.IsNullOrEmpty(shape.Element?.Attribute("LogoBase64")?.Value);
            case "DataMatrix":
                return CaptionAlignmentOf(shape) == CaptionType.None && !shape.GraphicMode;
            case "DotCode":
                // У GoLabel bBuiltinFont=true давал баг (PrintMyToString возвращал false); у нас B053 реализован.
                return BuiltinFontOf(shape);
            case "GS1DataBar":
                return BuiltinFontOf(shape) && !shape.GraphicMode;
            default:
                // Pdf417, MicroPdf417, Aztec, MaxiCode, GS1Composite, CodaBlockF — всегда командами.
                return true;
        }
    }

    private static readonly string[] DmFormats =
    [
        "Auto", "AutoDMRE", "C10X10", "C12X12", "C8X18", "C14X14", "C8X32", "C16X16", "C12X26",
        "C18X18", "C20X20", "C12X36", "C22X22", "C16X36", "C24X24", "C26X26", "C16X48", "C32X32",
        "C36X36", "C40X40", "C44X44", "C48X48", "C52X52", "C64X64", "C72X72", "C80X80", "C88X88",
        "C96X96", "C104X104", "C120X120", "C132X132", "C144X144", "DMRE8X48", "DMRE8X64", "DMRE12X64",
        "DMRE24X32", "DMRE26X32", "DMRE24X36", "DMRE16X64", "DMRE26X40", "DMRE24X48", "DMRE26X48",
        "DMRE24X64", "DMRE26X64",
    ];

    /// <summary>44 значения DataMatrixFormat в порядке enum Neodynamic (0..43).</summary>
    public static IReadOnlyList<string> DataMatrixFormats => DmFormats;

    /// <summary>DataMatrix.GetCmd_EZPL sizeCode (R или S+RRRCCC, иначе пусто).</summary>
    public static string DataMatrixSizeCode(XElement? e)
    {
        if (BoolVal(e, "IsRect", false)) return "R";
        var idx = IntVal(e, "DataMatrixFormat", 0);
        if (idx == 0 || idx < 0 || idx >= DmFormats.Length) return "";
        var parts = DmFormats[idx].Split(new[] { "C", "X", "DMRE" }, StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 2 && int.TryParse(parts[0], out _) && int.TryParse(parts[1], out _)
            ? "S" + parts[0].PadLeft(3, '0') + parts[1].PadLeft(3, '0')
            : "";
    }

    public static char QrEccChar(XElement? e)
    {
        var s = Val(e, "ErrorCorrectionLevel", "77");
        if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var code) && code is >= 32 and <= 126)
            return (char)code;
        return s.Length > 0 ? s[0] : 'M';
    }

    /// <summary>QR Mode (QREncoding: Numeric=1, AlphaNumeric=2, Byte=3, Kanji=4, Auto=5) — и в EZPL W, и в превью.</summary>
    public static int QrModeInt(XElement? e)
    {
        var raw = Val(e, "Mode", "Auto");
        if (int.TryParse(raw, out var n) && n is >= 1 and <= 5) return n;
        return raw switch { "Numeric" => 1, "AlphaNumeric" => 2, "Byte" => 3, "Kanji" => 4, _ => 5 };
    }

    private static int DatabarTypeIndex(XElement? e)
    {
        var raw = Val(e, "Symbology", "GS1Omnidir");
        if (int.TryParse(raw, out var n) && n is >= 0 and <= 6) return n;
        return raw switch
        {
            "GS1Truncated" => 1, "GS1Stacked" => 2, "GS1StackedOmnidir" => 3,
            "GS1Limited" => 4, "GS1Expanded" => 5, "GS1ExpandedStacked" => 6, _ => 0,
        };
    }

    private static int CompositeTypeIndex(XElement? e)
    {
        var raw = Val(e, "Symbology", "GS1Omnidirectional");
        if (int.TryParse(raw, out var n) && n is >= 0 and <= 12) return n;
        return raw switch
        {
            "GS1Truncated" => 1, "GS1Stacked" => 2, "GS1StackedOmnidir" or "GS1StackedOmnidirectional" => 3, "GS1Limited" => 4,
            "GS1Expanded" => 5, "GS1ExpandedStacked" => 6, "GS1UpcA" => 7, "GS1UpcE" => 8,
            "GS1Ean13" => 9, "GS1Ean8" => 10, "GS1128CCA" => 11, "GS1128CCC" => 12, _ => 0,
        };
    }

    private static readonly string[] BarcodeSymbols =
        { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "A", "B", "C" };

    public static string CompositeSymbol(XElement? e) => BarcodeSymbols[CompositeTypeIndex(e)];
    public static string DataBarSymbol(XElement? e) => BarcodeSymbols[DatabarTypeIndex(e)];

    // Множитель высоты полосы от Narrow — как BarHeight = Narrow * mult в InitializeBarcodeGraphics GoLabel.
    private static int DatabarHeightMultiplier(XElement? e) => DatabarTypeIndex(e) switch
    {
        1 => 13, 2 => 34, 3 => 33, 4 => 12, 5 or 6 => 34, _ => 33,
    };

    private static int CompositeHeightMultiplier(XElement? e) => CompositeTypeIndex(e) switch
    {
        1 => 13, 2 or 3 => 33, 4 => 10, 5 or 6 => 34, 7 or 8 or 9 or 10 => 70, 11 or 12 => 24, _ => 33,
    };

    private static readonly int[] MicroPdfMpv =
    {
        1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20,
        21, 22, 23, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 24,
    };

    internal sealed record Spec(Symbology Symbology, string Code, NeoEncodeOptions Options);

    /// <summary>Параметры кодирования NeoEncoderCore из XML объекта (по аналогии InitializeBarcodeGraphics в GoLabel).</summary>
    internal static Spec BuildSpec(string typeName, string data, XElement? e)
    {
        var opt = new NeoEncodeOptions();
        switch (typeName)
        {
            case "QRCode":
            {
                var type = IntVal(e, "Type", 1);
                var sym = type == 3 ? Symbology.MicroQRCode : Symbology.QRCode;
                var isUtf8 = BoolVal(e, "IsUTF8", true);
                var enc = isUtf8 ? Encoding.UTF8 : EncodingOf(IntVal(e, "CodePage", 0));
                // GoLabel передаёт в SDK байты как ~hXX с ProcessTilde=true — так работают любые кодировки.
                var code = HexTilde(enc.GetBytes(data), upper: true);
                if (BoolVal(e, "bGS1", false)) code = "~1" + code;
                opt.QrProcessTilde = true;
                opt.QrEncoding = QrModeInt(e) switch { 1 => 1, 2 => 2, 3 => 4, 4 => 3, _ => 0 };
                opt.QrErrorCorrection = QrEccChar(e) switch { 'M' or 'm' => 1, 'H' or 'h' => type == 3 ? 1 : 3, 'Q' or 'q' => 2, _ => 0 };
                var ver = IntVal(e, "QrcodeVersion", 0);
                if (type == 3)
                {
                    if (ver is >= 1 and <= 4) opt.MicroQrVersion = ver;
                }
                else
                {
                    opt.QrVersion = Math.Clamp(ver, 0, 40);
                }
                return new Spec(sym, code, opt);
            }
            case "DataMatrix":
            {
                var gs1 = BoolVal(e, "bGS1", false);
                var cp = IntVal(e, "CodePage", 65001);
                // DataMatrix.Render2Bmp у GoLabel передаёт байты CodePage в виде ~hxx (иначе кириллица ломается в Latin1 SDK).
                var code = gs1 ? "~1" + data : HexTilde(EncodingOf(cp == 0 ? 65001 : cp).GetBytes(data), upper: false);
                opt.DataMatrixProcessTilde = true;
                var fmt = gs1 ? 0 : IntVal(e, "DataMatrixFormat", 0);
                if (BoolVal(e, "IsRect", false) && (fmt < 4 || DmFormats[Math.Clamp(fmt, 0, 43)] is not ("C8X18" or "C8X32" or "C12X26" or "C12X36" or "C16X36" or "C16X48")))
                    fmt = 4; // C8X18 — первый прямоугольный формат (цикл подбора у GoLabel)
                opt.DataMatrixFormat = Math.Clamp(fmt, 0, 43);
                return new Spec(Symbology.DataMatrix, code, opt);
            }
            case "Aztec":
            {
                var cp = IntVal(e, "CodePage", 65001);
                var enc = EncodingOf(cp);
                var code = HexTilde(enc.GetBytes(data), upper: false);
                opt.AztecProcessTilde = true;
                opt.AztecByteEncodingName = enc.WebName;
                var ecc = IntVal(e, "ErrorCorrectionLevel", 0);
                if (ecc <= 100)
                {
                    opt.AztecErrorCorrection = Math.Max(0, ecc);
                    opt.AztecFormat = 0;
                }
                else if (ecc <= 104) opt.AztecFormat = 1 + 2 * (ecc - 101);
                else if (ecc is > 200 and <= 203) opt.AztecFormat = 2 * (ecc - 200);
                else if (ecc is > 203 and <= 232) opt.AztecFormat = ecc - 203 + 7;
                else opt.AztecErrorCorrection = Math.Clamp(ecc, 0, 100);
                return new Spec(Symbology.AztecCode, code, opt);
            }
            case "Pdf417":
            {
                opt.Pdf417Columns = Math.Clamp(IntVal(e, "Columns", 3), 1, 30);
                opt.Pdf417Rows = Math.Clamp(IntVal(e, "Rows", 3), 3, 90);
                opt.Pdf417ErrorCorrection = Math.Clamp(IntVal(e, "ErrorCorrectionLevel", 1), 0, 8);
                // Pdf417.InitializeBarcodeGraphics у GoLabel: BarWidth = Width/dpi, BarRatio = Height (EZPL)
                // -> высота строки = Height * Width точек, как и у принтера по команде P.
                var narrow = PdfNarrowDots(e);
                opt.BarWidth = narrow / 96.0;
                opt.BarRatio = Math.Max(1f, FloatVal(e, "Height", 4));
                var sym = Val(e, "Symbology", "Pdf417") == "MacroPdf417" ? Symbology.MacroPdf417 : Symbology.Pdf417;
                return new Spec(sym, data, opt);
            }
            case "MicroPdf417":
            {
                var mode = IntVal(e, "Mode", 3);
                opt.MicroPdf417Version = MicroPdfMpv[mode is >= 0 and < 34 ? mode : 3];
                // MicroPdf417 у GoLabel: BarWidth = Width/dpi, BarRatio = Height/Width -> строка высотой Height точек.
                var narrow = PdfNarrowDots(e);
                opt.BarWidth = narrow / 96.0;
                opt.BarRatio = Math.Max(1f, FloatVal(e, "Height", 4)) / narrow;
                return new Spec(Symbology.MicroPdf417, data, opt);
            }
            case "MaxiCode":
            {
                opt.MaxiCodeMode = Math.Clamp(IntVal(e, "Mode", 4), 2, 6);
                opt.MaxiCodeSymbolCount = Math.Clamp(IntVal(e, "SymbolCount", 1), 1, 8);
                opt.MaxiCodeSymbolIndex = Math.Clamp(IntVal(e, "SymbolIndex", 1), 1, opt.MaxiCodeSymbolCount.Value);
                return new Spec(Symbology.MaxiCode, data, opt);
            }
            case "HanXin":
            {
                opt.HanXinEncoding = NamedIndex(Val(e, "Encoding", "Auto"),
                    new[] { "Auto", "Numeric", "Text", "BinaryByte", "ChineseReg1", "ChineseReg2", "GB18030Bytes2", "GB18030Bytes4" });
                opt.HanXinErrorCorrection = NamedIndex(Val(e, "ErrorCorrectionLevel", "L1"), new[] { "L1", "L2", "L3", "L4" });
                var v = Val(e, "Version", "Auto");
                opt.HanXinVersion = v.StartsWith('V') && int.TryParse(v[1..], out var hv) ? Math.Clamp(hv, 1, 84) : Math.Clamp(IntVal(e, "Version", 0), 0, 84);
                return new Spec(Symbology.HanXinCode, data, opt);
            }
            case "DotCode":
            {
                opt.DotCodeModuleShape = Val(e, "ModuleShape", "Square") == "Circle" ? 0 : 1;
                return new Spec(Symbology.DotCode, data, opt);
            }
            case "GS1DataBar":
            {
                var syms = new[]
                {
                    Symbology.GS1DataBarOmnidirectional, Symbology.GS1DataBarTruncated, Symbology.GS1DataBarStacked,
                    Symbology.GS1DataBarStackedOmnidirectional, Symbology.GS1DataBarLimited,
                    Symbology.GS1DataBarExpanded, Symbology.GS1DataBarExpandedStacked,
                };
                var t = DatabarTypeIndex(e);
                var code = t is 5 or 6 ? data.Replace("&G", "È") : data;
                // На экране GoLabel берёт BarHeight = Narrow * mult (XML Height идёт только в параметр высоты B5).
                var narrow = DatabarNarrowDots(e);
                opt.BarWidth = narrow / 96.0;
                opt.BarHeight = narrow * DatabarHeightMultiplier(e) / 96.0;
                opt.SegmentsPerRow = Math.Min(IntVal(e, "SegmentsPerRow", 4), 20);
                return new Spec(syms[t], code, opt);
            }
            case "GS1Composite":
            {
                var syms = new[]
                {
                    Symbology.GS1DataBarOmnidirectionalCCA, Symbology.GS1DataBarTruncatedCCA, Symbology.GS1DataBarStackedCCA,
                    Symbology.GS1DataBarStackedOmnidirectionalCCA, Symbology.GS1DataBarLimitedCCA,
                    Symbology.GS1DataBarExpandedCCA, Symbology.GS1DataBarExpandedStackedCCA,
                    Symbology.UpcACCA, Symbology.UpcECCA, Symbology.Ean13CCA, Symbology.Ean8CCA,
                    Symbology.GS1128CCA, Symbology.GS1128CCC,
                };
                var t = CompositeTypeIndex(e);
                var code = t is 5 or 6 ? data.Replace("&G", "È") : data;
                // GS1Composite.InitializeBarcodeGraphics у GoLabel: BarWidth = Narrow/dpi,
                // BarHeight = BarWidth * mult, BarRatio = 3.0, SegmentsPerRow без ограничения (сам движок проверяет 2..22 чётное).
                var narrow = DatabarNarrowDots(e);
                opt.BarWidth = narrow / 96.0;
                opt.BarHeight = narrow * CompositeHeightMultiplier(e) / 96.0;
                opt.BarRatio = 3.0;
                opt.SegmentsPerRow = IntVal(e, "SegmentsPerRow", 4);
                return new Spec(syms[t], code, opt);
            }
            default:
                throw new ArgumentException($"Неизвестный 2D тип {typeName}.", nameof(typeName));
        }
    }

    private static int NamedIndex(string raw, string[] names)
    {
        var i = Array.IndexOf(names, raw);
        if (i >= 0) return i;
        return int.TryParse(raw, out var n) && n >= 0 && n < names.Length ? n : 0;
    }

    private static int PdfNarrowDots(XElement? e) => Math.Clamp((int)Math.Round(FloatVal(e, "Width", 2)), 1, 64);

    private static int DatabarNarrowDots(XElement? e) => Math.Clamp((int)Math.Round(FloatVal(e, "Narrow", 2)), 1, 64);

    private static string HexTilde(byte[] bytes, bool upper)
    {
        var sb = new StringBuilder(bytes.Length * 4);
        foreach (var b in bytes)
            sb.Append("~h").Append(b.ToString(upper ? "X2" : "x2", CultureInfo.InvariantCulture));
        return sb.ToString();
    }

    private static bool TryMeasure(string typeName, XElement? e, NeoEncodeResult r,
        out double sx, out double sy, out double minX, out double minY, out double wDots, out double hDots)
    {
        sx = sy = 1;
        minX = minY = 0;
        wDots = hDots = 0;
        if (r.Rects.Count == 0) return false;
        minX = r.Rects.Min(x => x.X);
        minY = r.Rects.Min(x => x.Y);
        var maxX = r.Rects.Max(x => x.X + x.Width);
        var maxY = r.Rects.Max(x => x.Y + x.Height);
        var spanX = Math.Max(1e-9, maxX - minX);
        var spanY = Math.Max(1e-9, maxY - minY);

        if (typeName is "Pdf417" or "MicroPdf417" or "GS1DataBar" or "GS1Composite")
        {
            // BuildSpec задаёт BarWidth = narrow/96 дюйма (ModuleUnit = узкая полоса), поэтому единый масштаб sx = sy
            // сохраняет пропорции прямоугольников движка (как GDI у GoLabel) и переводит их в целые точки:
            // у PDF417 строка = Height*Width точек, у MicroPdf417 = Height точек, у GS1Composite не сжимается CC+разделитель.
            var narrow = typeName is "GS1DataBar" or "GS1Composite" ? DatabarNarrowDots(e) : PdfNarrowDots(e);
            var unitX = Math.Max(1e-9, r.ModuleUnit);
            sx = sy = narrow / unitX;
            wDots = Math.Max(1.0, Math.Round(spanX * sx));
            hDots = Math.Max(1.0, Math.Round(spanY * sy));
        }
        else if (typeName == "MaxiCode")
        {
            wDots = 0;
            hDots = 0;
        }
        else
        {
            var module = Math.Clamp(IntVal(e, "Multiple", 4), 1, 128);
            var unit = Math.Max(1e-9, r.ModuleUnit);
            sx = module / unit;
            sy = module / unit;
            wDots = Math.Max(1, (long)Math.Round(spanX * sx));
            hDots = Math.Max(1, (long)Math.Round(spanY * sy));
        }
        return wDots > 0 && hDots > 0 && wDots <= 16384 && hDots <= 16384;
    }

    private static double MaxiScale(float dpi) =>
        Math.Max(4, (int)Math.Round(dpi * 0.03464567, MidpointRounding.AwayFromZero)) / 0.03464567;

    public static (int Width, int Height)? NaturalDotSize(string typeName, string data, XElement? e, float dpi = 203f)
    {
        if (!HasPreview(typeName) || string.IsNullOrEmpty(data) || EzpxBarcodeData.HasPrinterVariable(data)) return null;
        if (typeName == "CodaBlockF")
        {
            var (nw, rh) = CodaBarSizes(e);
            var size = CodablockFEncoder.NaturalSize(data, nw, rh, IntVal(e, "ColsPerRow", 4), IntVal(e, "Rows", 2));
            return size is { } sz && sz.Width > 0 && sz.Height > 0 ? (sz.Width, sz.Height) : null;
        }
        try
        {
            var spec = BuildSpec(typeName, data, e);
            var r = NeoEncoder.Encode(spec.Symbology, spec.Code, spec.Options);
            if (typeName == "MaxiCode")
            {
                var scale = MaxiScale(dpi);
                var w = (int)Math.Ceiling(r.Width * scale) + (int)Math.Ceiling(0.03464567 * scale);
                var h = (int)Math.Ceiling(r.Height * scale) + (int)Math.Ceiling(0.040157482 * scale);
                return w > 0 && h > 0 ? (w, h) : null;
            }
            return TryMeasure(typeName, e, r, out _, out _, out _, out _, out var wd, out var hd)
                ? ((int)wd, (int)hd) : null;
        }
        catch (Exception ex) when (IsEncodeFailure(ex))
        {
            return null;
        }
    }

    /// <summary>Ориентированный битмап кода (без подписи человека) либо null при некорректном значении.</summary>
    [SupportedOSPlatform("windows")]
    internal static Bitmap? RenderBitmap(string typeName, string data, XElement? e, Orientation direction, float dpi)
    {
        if (!HasPreview(typeName) || string.IsNullOrWhiteSpace(data) || EzpxBarcodeData.HasPrinterVariable(data)) return null;
        try
        {
            Bitmap? raw;
            if (typeName == "CodaBlockF")
            {
                var (nw, rh) = CodaBarSizes(e);
                raw = CodablockFEncoder.Render(data, nw, rh, IntVal(e, "ColsPerRow", 4), IntVal(e, "Rows", 2));
            }
            else
            {
                var spec = BuildSpec(typeName, data, e);
                var r = NeoEncoder.Encode(spec.Symbology, spec.Code, spec.Options);
                raw = typeName == "MaxiCode" ? DrawMaxiCode(r, dpi) : DrawRects(typeName, e, r);
            }
            if (raw == null) return null;
            var angle = (int)direction % 4;
            if (angle != 0) raw.RotateFlip(angle switch
            {
                1 => RotateFlipType.Rotate90FlipNone,
                2 => RotateFlipType.Rotate180FlipNone,
                _ => RotateFlipType.Rotate270FlipNone,
            });
            DrawLogoIfAny(raw, e);
            return raw;
        }
        catch (Exception ex) when (IsEncodeFailure(ex))
        {
            return null;
        }
    }

    /// <summary>Логотип QR рисуется поверх готового (уже повёрнутого) кода в центре, как у GoLabel:
    /// при печати с логотипом PrintsNative=false, поэтому тот же битмап уходит и на канву, и в растр Q.</summary>
    [SupportedOSPlatform("windows")]
    private static void DrawLogoIfAny(Bitmap bmp, XElement? e)
    {
        var b64 = e?.Attribute("LogoBase64")?.Value;
        if (string.IsNullOrWhiteSpace(b64)) return;
        try
        {
            using var ms = new MemoryStream(Convert.FromBase64String(b64));
            using var logo = Image.FromStream(ms);
            int box = Math.Max(4, Math.Min(bmp.Width, bmp.Height) / 4);
            int pad = Math.Max(1, box / 12);
            int x0 = (bmp.Width - box) / 2, y0 = (bmp.Height - box) / 2;
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.FillRectangle(Brushes.White, x0 - pad, y0 - pad, box + 2 * pad, box + 2 * pad);
            double scale = Math.Min((double)box / logo.Width, (double)box / logo.Height);
            int lw = Math.Max(1, (int)Math.Round(logo.Width * scale));
            int lh = Math.Max(1, (int)Math.Round(logo.Height * scale));
            g.DrawImage(logo, (bmp.Width - lw) / 2, (bmp.Height - lh) / 2, lw, lh);
        }
        catch (Exception ex) when (IsEncodeFailure(ex))
        {
            // Битый логотип не должен ломать сам код — рисуем матрицу без логотипа.
        }
    }

    private static bool IsEncodeFailure(Exception ex) => ex is not (OutOfMemoryException or StackOverflowException or AccessViolationException);

    [SupportedOSPlatform("windows")]
    private static Bitmap? DrawRects(string typeName, XElement? e, NeoEncodeResult r)
    {
        if (!TryMeasure(typeName, e, r, out var sx, out var sy, out var minX, out var minY, out var wDots, out var hDots))
            return null;
        var bmp = new Bitmap((int)wDots, (int)hDots, PixelFormat.Format24bppRgb);
        bmp.SetResolution(96, 96);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.White);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
        var dotCodeCircle = typeName == "DotCode" && Val(e, "ModuleShape", "Square") == "Circle";
        foreach (var b in r.Rects)
        {
            if (b.Width <= 1e-9 || b.Height <= 1e-9) continue;
            var x0 = (int)Math.Round((b.X - minX) * sx, MidpointRounding.AwayFromZero);
            var x1 = (int)Math.Round((b.X + b.Width - minX) * sx, MidpointRounding.AwayFromZero);
            var y0 = (int)Math.Round((b.Y - minY) * sy, MidpointRounding.AwayFromZero);
            var y1 = (int)Math.Round((b.Y + b.Height - minY) * sy, MidpointRounding.AwayFromZero);
            var w = Math.Max(1, x1 - x0);
            var h = Math.Max(1, y1 - y0);
            if (dotCodeCircle)
            {
                // Нативный GDI SDK рисует FillEllipse на всю ячейку модуля (без сжатия 0.84 и без сглаживания).
                g.FillEllipse(Brushes.Black, x0, y0, w, h);
            }
            else
            {
                g.FillRectangle(Brushes.Black, x0, y0, w, h);
            }
        }
        return bmp;
    }

    [SupportedOSPlatform("windows")]
    private static Bitmap? DrawMaxiCode(NeoEncodeResult r, float dpi)
    {
        if (r.Rects.Count == 0) return null;
        const double hexW = 0.03464567, hexH = 0.040157482, penW = 0.026377954;
        var rEdge = hexW / 2.0 * Math.Sin(Math.PI / 6.0);
        var hexPitchY = hexH - 2.0 * rEdge;
        var scale = MaxiScale(dpi);
        var minX = r.Rects.Min(x => x.X);
        var minY = r.Rects.Min(x => x.Y);
        var maxX = r.Rects.Max(x => x.X + x.Width);
        var maxY = r.Rects.Max(x => x.Y + x.Height);
        var w = (int)Math.Ceiling((maxX - minX) * scale) + (int)Math.Ceiling(hexW * scale);
        var h = (int)Math.Ceiling((maxY - minY) * scale) + (int)Math.Ceiling(hexH * scale);
        if (w < 1 || h < 1 || w > 8192 || h > 8192) return null;

        var bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        bmp.SetResolution(96, 96);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.White);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
        foreach (var b in r.Rects)
        {
            var x = (float)((b.X - minX) * scale);
            var y = (float)((b.Y - minY) * scale);
            var hw = (float)(hexW * scale);
            var hh = (float)(hexH * scale);
            var edge = (float)(rEdge * scale);
            g.FillPolygon(Brushes.Black, new[]
            {
                new PointF(x + hw / 2f, y), new PointF(x + hw, y + edge),
                new PointF(x + hw, y + edge + (hh - 2f * edge)), new PointF(x + hw / 2f, y + hh),
                new PointF(x, y + edge + (hh - 2f * edge)), new PointF(x, y + edge),
            });
        }
        // Бычий глаз — как в векторном рендерере SDK (три кольца, внутренняя часть белая).
        var centerX = (float)((14.5 * hexW - minX) * scale);
        var centerY = (float)((8.5 * hexH + 8.0 * hexPitchY - minY) * scale);
        var penPx = penW * scale;
        foreach (var d in new[] { 0.3047244, 0.1992126, 0.09291339 })
        {
            var rOut = (float)(d / 2.0 * scale);
            var rIn = Math.Max(0f, (float)(rOut - penPx));
            g.FillEllipse(Brushes.Black, centerX - rOut, centerY - rOut, 2f * rOut, 2f * rOut);
            if (rIn > 0f)
                g.FillEllipse(Brushes.White, centerX - rIn, centerY - rIn, 2f * rIn, 2f * rIn);
        }
        return bmp;
    }

    private static (int Narrow, int RowHeight) CodaBarSizes(XElement? e)
    {
        var narrow = Math.Clamp((int)Math.Round(FloatVal(e, "Narrow", 2)), 1, 64);
        var rh = Math.Clamp((int)Math.Round(FloatVal(e, "Height", 24)), narrow, 1024);
        return (narrow, rh);
    }

    /// <summary>Размер рамки-заглушки CODABLOCK F в точках (из его атрибутов Narrow/Height/Cols/Rows).</summary>
    public static (int Width, int Height) CodaBlockFrameDots(XElement? e)
    {
        var narrow = Math.Clamp((int)Math.Round(FloatVal(e, "Narrow", 2)), 1, 32);
        var height = Math.Clamp((int)Math.Round(FloatVal(e, "Height", 24)), 1, 512);
        var cols = Math.Clamp(IntVal(e, "ColsPerRow", 4), 1, 62);
        var rows = Math.Clamp(IntVal(e, "Rows", 2), 1, 44);
        return ((cols * 13 + 10) * narrow, rows * height + (rows - 1) * 2);
    }

    /// <summary>
    /// Масштабирование 2D объекта заданием размера в точках: меняет размер модуля в родном
    /// атрибуте (Multiple, Narrow, Width/Height), а не растягивает картинку — так команда EZPL,
    /// печать и превью остаются кратны целому модулю. Возвращает итоговый размер до поворота.
    /// </summary>
    public static (int Width, int Height)? ScaleToDots(EzpxRasterShape shape, string data, float? widthDots, float? heightDots, float dpi)
    {
        if (shape.TypeName == "CodaBlockF")
        {
            var curCoda = NaturalDotSize("CodaBlockF", data, shape.Element, dpi);
            var narrow = CodaBarSizes(shape.Element).Narrow;
            if (widthDots is { } w && w >= 1)
            {
                var fw = curCoda?.Width ?? CodaBlockFrameDots(shape.Element).Width;
                if (fw > 0) narrow = Math.Clamp((int)Math.Round(narrow * (w / fw)), 1, 64);
            }
            SetAttr(shape.Element, "Narrow", narrow.ToString(CultureInfo.InvariantCulture));
            if (heightDots is { } h && h >= 1)
            {
                var (_, rh) = CodaBarSizes(shape.Element);
                var fh = curCoda?.Height ?? Math.Max(1, h);
                SetAttr(shape.Element, "Height", Math.Clamp((int)Math.Round(rh * (h / (double)fh)), narrow, 1024).ToString(CultureInfo.InvariantCulture));
            }
            return NaturalDotSize("CodaBlockF", data, shape.Element, dpi) ?? CodaBlockFrameDots(shape.Element);
        }
        if (!HasPreview(shape.TypeName)) return null;

        var cur = NaturalDotSize(shape.TypeName, data, shape.Element, dpi);
        if (cur == null || cur.Value.Width < 1 || cur.Value.Height < 1) return null;
        float k = 1;
        if (widthDots is { } ww && ww >= 1) k = ww / cur.Value.Width;
        else if (heightDots is { } hh && hh >= 1) k = hh / cur.Value.Height;
        if (k <= 0 || !float.IsFinite(k)) return null;

        var e = shape.Element;
        if (shape.TypeName == "Pdf417")
        {
            // Высота строки PDF417 пропорциональна Width*Height, поэтому для равномерного масштаба меняем Width.
            SetAttr(e, "Width", Math.Clamp((int)Math.Round(FloatVal(e, "Width", 2) * k), 1, 64).ToString(CultureInfo.InvariantCulture));
        }
        else if (shape.TypeName == "MicroPdf417")
        {
            SetAttr(e, "Width", Math.Clamp((int)Math.Round(FloatVal(e, "Width", 2) * k), 1, 64).ToString(CultureInfo.InvariantCulture));
            SetAttr(e, "Height", Math.Clamp((int)Math.Round(FloatVal(e, "Height", 4) * k), 1, 128).ToString(CultureInfo.InvariantCulture));
        }
        else if (shape.TypeName is "GS1DataBar" or "GS1Composite")
        {
            var hAttr = FloatVal(e, "Height", 0);
            if (hAttr > 0) SetAttr(e, "Height", Math.Clamp((int)Math.Round(hAttr * k), 1, 512).ToString(CultureInfo.InvariantCulture));
            SetAttr(e, "Narrow", Math.Clamp((int)Math.Round(FloatVal(e, "Narrow", 2) * k), 1, 64).ToString(CultureInfo.InvariantCulture));
        }
        else if (shape.TypeName != "MaxiCode")
        {
            SetAttr(e, "Multiple", Math.Clamp((int)Math.Round(IntVal(e, "Multiple", 4) * k), 1, 128).ToString(CultureInfo.InvariantCulture));
        }

        var after = NaturalDotSize(shape.TypeName, data, e, dpi);
        return after ?? cur;
    }

    internal static void SetAttr(XElement? e, string name, string value)
    {
        if (e == null) return;
        // В GoLabel Multiple/Narrow/Width/Height у 2D — [XmlAttribute], поэтому только атрибуты
        // (никаких одноимённых дочерних элементов — BoundRect обновляется отдельно).
        e.SetAttributeValue(name, value);
    }
}
