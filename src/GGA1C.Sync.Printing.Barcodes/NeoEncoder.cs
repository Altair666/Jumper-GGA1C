using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Neodynamic.SDK.Barcode;

namespace NeoEncoderCore;

public readonly record struct NeoBarRect(double X, double Y, double Width, double Height, bool Flag);

public sealed class NeoEncodeResult
{
    public Symbology Symbology { get; init; }
    public IReadOnlyList<NeoBarRect> Rects { get; init; } = Array.Empty<NeoBarRect>();
    public double Width { get; init; }
    public double Height { get; init; }
    public double ModuleUnit { get; init; }
}

public static class NeoEncoder
{
    static NeoEncoder()
    {
        // In-box runtime provider for windows-1252 / Shift_JIS used internally by legacy encoders.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    /// <summary>
    /// Encodes data into geometric bar/module rectangles without GDI and without any license checks.
    /// Dimensions are in inches (SDK default module/bar sizes).
    /// For GS1 Composite (CCA/CCB/CCC) pass composite component data after '|': "primary|ccData".
    /// </summary>
    public static NeoEncodeResult Encode(Symbology symbology, string code) => Encode(symbology, code, null);

    /// <summary>
    /// Same encoding entry point with optional per-symbology settings (QR ECC/version/encoding,
    /// DataMatrix format, PDF417 rows/columns/ECC, Aztec ECC/format, MaxiCode mode, HanXin, DotCode).
    /// DisplayCode is disabled and QuietZoneWidth is zero so returned rects cover symbol modules only.
    /// </summary>
    public static NeoEncodeResult Encode(Symbology symbology, string code, NeoEncodeOptions? options)
    {
        var engine = new T150();
        if (options != null)
        {
            engine.mth_746(false);
            engine.mth_744(0.0);
            options.ApplyTo(engine);
        }
        engine.mth_792(symbology);
        engine.mth_716(code);
        engine.mth_714(code);
        engine.mth_1005();
        var res = engine.mth_699();
        var rects = new List<NeoBarRect>();
        double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
        bool filterFlag = symbology == Symbology.MaxiCode || symbology == Symbology.DotCode;
        foreach (var r in res.mth_485())
        {
            double x = r.mth_1008(), y = r.mth_1010(), w = r.mth_1012(), h = r.mth_1014();
            bool flag = r.mth_1016();
            if (filterFlag && !flag) continue;
            rects.Add(new NeoBarRect(x, y, w, h, flag));
            minX = Math.Min(minX, x); minY = Math.Min(minY, y);
            maxX = Math.Max(maxX, x + w); maxY = Math.Max(maxY, y + h);
        }
        var widths = rects.Where(r => r.Width > 1e-9).Select(r => r.Width).OrderBy(w => w).Take(16).ToList();
        double unit = widths.Count > 0 ? widths[0] : 0.01;
        if (rects.Count == 0) { minX = 0; minY = 0; maxX = 0; maxY = 0; }
        return new NeoEncodeResult
        {
            Symbology = symbology,
            Rects = rects,
            Width = maxX - minX,
            Height = maxY - minY,
            ModuleUnit = unit
        };
    }

    /// <summary>
    /// Renders rects directly to a crisp monochrome PNG in pure managed code (no System.Drawing.Common).
    /// Rect coordinates are snapped to integer pixel boundaries so module pitches stay uniform.
    /// </summary>
    public static byte[] RenderPng(NeoEncodeResult result, int modulePixels = 6, int quietModules = 8)
    {
        if (modulePixels < 1) modulePixels = 1;
        if (quietModules < 0) quietModules = 0;
        if (result.Rects.Count == 0) return PngWriter.WriteGray(1, 1, new byte[] { 255 });

        double minX = result.Rects.Min(r => r.X);
        double minY = result.Rects.Min(r => r.Y);
        double maxX = result.Rects.Max(r => r.X + r.Width);
        double maxY = result.Rects.Max(r => r.Y + r.Height);
        if (result.Symbology == Symbology.MaxiCode)
            return RenderMaxiCodePng(result, modulePixels, quietModules);
        double unit = result.ModuleUnit > 0 ? result.ModuleUnit : (maxX - minX) / 100.0;
        double pxPerUnit = modulePixels / unit;
        int quietPx = quietModules * modulePixels;

        int w = (int)Math.Round((maxX - minX) * pxPerUnit, MidpointRounding.AwayFromZero) + 2 * quietPx;
        int h = (int)Math.Round((maxY - minY) * pxPerUnit, MidpointRounding.AwayFromZero) + 2 * quietPx;
        if (w < 1 || h < 1) return PngWriter.WriteGray(1, 1, new byte[] { 255 });

        var px = new byte[w * h];
        Array.Fill(px, (byte)255);
        foreach (var r in result.Rects)
        {
            int x0 = (int)Math.Round((r.X - minX) * pxPerUnit, MidpointRounding.AwayFromZero) + quietPx;
            int x1 = (int)Math.Round((r.X + r.Width - minX) * pxPerUnit, MidpointRounding.AwayFromZero) + quietPx;
            int y0 = (int)Math.Round((r.Y - minY) * pxPerUnit, MidpointRounding.AwayFromZero) + quietPx;
            int y1 = (int)Math.Round((r.Y + r.Height - minY) * pxPerUnit, MidpointRounding.AwayFromZero) + quietPx;
            if (x1 <= x0 || y1 <= y0) continue;
            if (x0 < 0) x0 = 0; if (x1 > w) x1 = w;
            if (y0 < 0) y0 = 0; if (y1 > h) y1 = h;
            if (result.Symbology == Symbology.DotCode)
                FillCircle(px, w, h, (x0 + x1) * 0.5, (y0 + y1) * 0.5, Math.Min(x1 - x0, y1 - y0) * 0.42);
            else
                for (int y = y0; y < y1; y++)
                {
                    int off = y * w;
                    for (int x = x0; x < x1; x++) px[off + x] = 0;
                }
        }
        return PngWriter.WriteGray(w, h, px);
    }

    private static byte[] RenderMaxiCodePng(NeoEncodeResult result, int modulePixels, int quietModules)
    {
        // Exact geometry used by the SDK vector renderer (inches at default scale).
        const double hexW = 0.03464567;
        const double hexH = 0.040157482;
        double rEdge = hexW / 2.0 * Math.Sin(Math.PI / 6.0);
        double hexPitchY = hexH - 2.0 * rEdge;
        double penW = 0.026377954;

        double minX = result.Rects.Min(r => r.X);
        double minY = result.Rects.Min(r => r.Y);
        // Scale so horizontal pitch stays an integer number of pixels.
        // Integer horizontal pitch so hexagon boundaries stay crisp.
        double pxPerInch = modulePixels / (hexW / 3.0);
        int hexPitchXPx = Math.Max(4, (int)Math.Round(hexW * pxPerInch, MidpointRounding.AwayFromZero));
        pxPerInch = hexPitchXPx / hexW;
        int quietPx = quietModules * hexPitchXPx;

        double maxX = result.Rects.Max(r => r.X + r.Width);
        double maxY = result.Rects.Max(r => r.Y + r.Height);
        int w = (int)Math.Ceiling((maxX - minX) * pxPerInch) + 2 * quietPx + (int)Math.Ceiling(hexW * pxPerInch);
        int h = (int)Math.Ceiling((maxY - minY) * pxPerInch) + 2 * quietPx + (int)Math.Ceiling(hexH * pxPerInch);
        var px = new byte[w * h];
        Array.Fill(px, (byte)255);

        foreach (var r in result.Rects)
        {
            float x = (float)((r.X - minX) * pxPerInch + quietPx);
            float y = (float)((r.Y - minY) * pxPerInch + quietPx);
            float hw = (float)(hexW * pxPerInch);
            float hh = (float)(hexH * pxPerInch);
            float e = (float)(rEdge * pxPerInch);
            float[] vx = { x + hw / 2f, x + hw, x + hw, x + hw / 2f, x, x };
            float[] vy = { y, y + e, y + e + (hh - 2f * e), y + hh, y + e + (hh - 2f * e), y + e };
            FillPolygon(px, w, h, vx, vy);
        }

        // Bullseye: three concentric rings (pen drawn inset inside each ellipse).
        double cx = 14.5 * hexW;
        double cy = 8.5 * hexH + 8.0 * hexPitchY;
        double centerX = cx * pxPerInch + quietPx;
        double centerY = cy * pxPerInch + quietPx;
        double penPx = penW * pxPerInch;
        foreach (double d in new[] { 0.3047244, 0.1992126, 0.09291339 })
        {
            double rOut = d / 2.0 * pxPerInch;
            double rIn = rOut - penPx;
            FillRing(px, w, h, centerX, centerY, rOut, Math.Max(0, rIn));
        }
        return PngWriter.WriteGray(w, h, px);
    }

    private static void FillPolygon(byte[] px, int w, int h, float[] vx, float[] vy)
    {
        int yMin = Math.Max(0, (int)Math.Floor(vy.Min())), yMax = Math.Min(h - 1, (int)Math.Ceiling(vy.Max()));
        for (int y = yMin; y <= yMax; y++)
        {
            double py = y + 0.5;
            for (int x = Math.Max(0, (int)Math.Floor(vx.Min())); x <= Math.Min(w - 1, (int)Math.Ceiling(vx.Max())); x++)
            {
                double pxx = x + 0.5;
                bool inside = false;
                for (int i = 0, j = 5; i < 6; j = i++)
                {
                    if ((vy[i] > py) != (vy[j] > py) && pxx < (vx[j] - vx[i]) * (py - vy[i]) / (vy[j] - vy[i]) + vx[i])
                        inside = !inside;
                }
                if (inside) px[y * w + x] = 0;
            }
        }
    }

    private static void FillRing(byte[] px, int w, int h, double cx, double cy, double rOut, double rIn)
    {
        int x0 = Math.Max(0, (int)Math.Floor(cx - rOut)), x1 = Math.Min(w - 1, (int)Math.Ceiling(cx + rOut));
        int y0 = Math.Max(0, (int)Math.Floor(cy - rOut)), y1 = Math.Min(h - 1, (int)Math.Ceiling(cy + rOut));
        double rOut2 = rOut * rOut, rIn2 = rIn * rIn;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                double dx = x + 0.5 - cx, dy = y + 0.5 - cy;
                double d2 = dx * dx + dy * dy;
                if (d2 <= rOut2 && d2 >= rIn2) px[y * w + x] = 0;
            }
    }
    private static void FillCircle(byte[] px, int w, int h, double cx, double cy, double r)
    {
        int x0 = Math.Max(0, (int)Math.Floor(cx - r)), x1 = Math.Min(w - 1, (int)Math.Ceiling(cx + r));
        int y0 = Math.Max(0, (int)Math.Floor(cy - r)), y1 = Math.Min(h - 1, (int)Math.Ceiling(cy + r));
        double r2 = r * r;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                double dx = x + 0.5 - cx, dy = y + 0.5 - cy;
                if (dx * dx + dy * dy <= r2) px[y * w + x] = 0;
            }
    }
}

/// <summary>
/// Optional encoder settings mirroring BarcodeProfessional properties. Enum parameters use
/// numeric values of the corresponding SDK enums (kept as int so the public surface stays small).
/// </summary>
public sealed class NeoEncodeOptions
{
    public int? QrEncoding;
    public int? QrErrorCorrection;
    public int? QrVersion;
    public int? MicroQrVersion;
    public bool? QrProcessTilde;
    public string QrByteEncodingName;

    public int? DataMatrixFormat;
    public int? DataMatrixEncoding;
    public bool? DataMatrixProcessTilde;
    public string DataMatrixByteEncodingName;

    public int? Pdf417Columns;
    public int? Pdf417Rows;
    public int? Pdf417ErrorCorrection;
    public string Pdf417ByteEncodingName;
    public int? MicroPdf417Version;
    public double? BarWidth;
    public double? BarHeight;
    public double? BarRatio;
    public int? SegmentsPerRow;

    public int? AztecErrorCorrection;
    public int? AztecRune;
    public int? AztecFormat;
    public string AztecByteEncodingName;
    public bool? AztecProcessTilde;

    public int? MaxiCodeMode;
    public int? MaxiCodeSymbolCount;
    public int? MaxiCodeSymbolIndex;

    public int? HanXinEncoding;
    public int? HanXinErrorCorrection;
    public int? HanXinVersion;
    public string HanXinByteEncodingName;

    public int? DotCodeModuleShape;
    public int? DotCodeColumns;
    public int? DotCodeRows;

    internal void ApplyTo(T150 e)
    {
        if (QrEncoding is { } qrEnc) e.mth_840((QRCodeEncoding)qrEnc);
        if (QrErrorCorrection is { } qrEcl) e.mth_842((QRCodeErrorCorrectionLevel)qrEcl);
        if (QrVersion is { } qrVer) e.mth_844((QRCodeVersion)qrVer);
        if (MicroQrVersion is { } mqrVer) e.mth_906((MicroQRCodeVersion)mqrVer);
        if (QrProcessTilde is { } qrTilde) e.mth_922(qrTilde);
        if (QrByteEncodingName != null) e.mth_846(QrByteEncodingName);

        if (DataMatrixFormat is { } dmFmt) e.mth_806((DataMatrixFormat)dmFmt);
        if (DataMatrixEncoding is { } dmEnc) e.mth_808((DataMatrixEncoding)dmEnc);
        if (DataMatrixProcessTilde is { } dmTilde) e.mth_804(dmTilde);
        if (DataMatrixByteEncodingName != null) e.mth_926(DataMatrixByteEncodingName);

        if (Pdf417Columns is { } pCols) e.mth_822(pCols);
        if (Pdf417Rows is { } pRows) e.mth_820(pRows);
        if (Pdf417ErrorCorrection is { } pEcl) e.mth_824((T219)pEcl);
        if (Pdf417ByteEncodingName != null) e.mth_908(Pdf417ByteEncodingName);
        if (MicroPdf417Version is { } mpv) e.mth_874((T217)mpv);
        if (BarWidth is { } bw) e.mth_728(bw);
        if (BarHeight is { } bh) e.mth_726(bh);
        if (BarRatio is { } br) e.mth_730(br);
        if (SegmentsPerRow is { } segRow) e.mth_896(segRow);

        if (AztecErrorCorrection is { } azEcc) e.mth_862(azEcc);
        if (AztecRune is { } azRune) e.mth_864(azRune);
        if (AztecFormat is { } azFmt) e.mth_860((AztecCodeFormat)azFmt);
        if (AztecByteEncodingName != null) e.mth_710(AztecByteEncodingName);
        if (AztecProcessTilde is { } azTilde) e.mth_924(azTilde);

        if (MaxiCodeMode is { } mcMode) e.mth_898((MaxiCodeModes)mcMode);
        if (MaxiCodeSymbolCount is { } mcCnt) e.mth_904(mcCnt);
        if (MaxiCodeSymbolIndex is { } mcIdx) e.mth_902(mcIdx);

        if (HanXinEncoding is { } hxEnc) e.mth_940((HanXinCodeEncoding)hxEnc);
        if (HanXinErrorCorrection is { } hxEcl) e.mth_942((HanXinCodeErrorCorrectionLevel)hxEcl);
        if (HanXinVersion is { } hxVer) e.mth_944((HanXinCodeVersion)hxVer);
        if (HanXinByteEncodingName != null) e.mth_946(HanXinByteEncodingName);

        if (DotCodeModuleShape is { } dcShape) e.mth_982((DotCodeModuleShape)dcShape);
        if (DotCodeColumns is { } dcCols) e.mth_974(dcCols);
        if (DotCodeRows is { } dcRows) e.mth_972(dcRows);
    }
}

internal static class PngWriter
{
    public static byte[] WriteGray(int width, int height, byte[] pixels)
    {
        using var ms = new MemoryStream();
        ms.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, 0, 8);
        var ihdr = new byte[13];
        WriteBE32(ihdr, 0, width); WriteBE32(ihdr, 4, height);
        ihdr[8] = 8; ihdr[9] = 0; ihdr[10] = 0; ihdr[11] = 0; ihdr[12] = 0;
        WriteChunk(ms, "IHDR", ihdr);

        var raw = new byte[(width + 1) * height];
        for (int y = 0; y < height; y++)
        {
            raw[y * (width + 1)] = 0;
            Buffer.BlockCopy(pixels, y * width, raw, y * (width + 1) + 1, width);
        }
        using (var comp = new MemoryStream())
        {
            using (var z = new ZLibStream(comp, CompressionLevel.Optimal, leaveOpen: true))
                z.Write(raw, 0, raw.Length);
            WriteChunk(ms, "IDAT", comp.ToArray());
        }
        WriteChunk(ms, "IEND", Array.Empty<byte>());
        return ms.ToArray();
    }

    private static void WriteBE32(byte[] b, int off, int v)
    {
        b[off] = (byte)(v >> 24); b[off + 1] = (byte)(v >> 16); b[off + 2] = (byte)(v >> 8); b[off + 3] = (byte)v;
    }

    private static uint Crc32(byte[] data)
    {
        uint crc = 0xFFFFFFFF;
        foreach (byte b in data)
        {
            crc ^= b;
            for (int k = 0; k < 8; k++) crc = (crc & 1) != 0 ? (0xEDB88320u ^ (crc >> 1)) : (crc >> 1);
        }
        return ~crc;
    }

    private static void WriteChunk(Stream s, string type, byte[] payload)
    {
        byte[] lenB = new byte[4]; WriteBE32(lenB, 0, payload.Length); s.Write(lenB);
        byte[] t = Encoding.ASCII.GetBytes(type);
        s.Write(t); s.Write(payload);
        byte[] crcIn = new byte[t.Length + payload.Length];
        Buffer.BlockCopy(t, 0, crcIn, 0, t.Length); Buffer.BlockCopy(payload, 0, crcIn, t.Length, payload.Length);
        byte[] crcB = new byte[4]; WriteBE32(crcB, 0, (int)Crc32(crcIn)); s.Write(crcB);
    }
}
