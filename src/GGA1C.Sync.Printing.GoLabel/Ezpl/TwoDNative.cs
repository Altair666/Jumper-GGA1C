// Нативные команды EZPL 2D-штрихкодов Godex (W, XRB, P/PH, PM, Z, M, B5x, B6x, B053, B052) —
// перенесены из MyToStringEZPL/PrintMyToString классов QLabelSDK 1.5 (QRCode.cs, DataMatrix.cs,
// Pdf417.cs, MicroPdf417.cs, Aztec.cs, MaxiCode.cs, GS1DataBar.cs, GS1Composite.cs, DotCode.cs,
// CodaBlockF.cs). Те объекты, которые GoLabel печатает растром (Han Xin всегда, а также
// подпись/Logo у QR, GraphicMode/подпись у DataMatrix, подпись/GraphicMode у GS1DataBar,
// bBuiltinFont=false у DotCode), возвращают false — их печатает растровый рендерер (Q) ядром NeoEncoderCore.
using System.Globalization;
using System.Text;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using GGA1C.Sync.Printing.GoLabel.Raster;

namespace GGA1C.Sync.Printing.GoLabel.Ezpl;

internal static class TwoDNative
{
    public static bool TryWrite(EzplJob job, EzpxRasterShape shape, float offsetX, float offsetY, EzplWriter output)
    {
        if (!TwoDBarcode.PrintsNative(shape)) return false;

        if (!string.IsNullOrEmpty(shape.DateFormat)) output.WriteLine("D" + shape.DateFormat);
        if (!string.IsNullOrEmpty(shape.TimeFormat)) output.WriteLine("T" + shape.TimeFormat);

        var e = shape.Element;
        var type = shape.TypeName;
        var px = shape.XInPixel + (int)Math.Round(offsetX, 0);
        var py = shape.YInPixel + (int)Math.Round(offsetY, 0);
        var dir = (int)shape.Direction;
        var name = string.IsNullOrEmpty(shape.Name) || shape.Name == "None" ? DefaultName(type) : shape.Name;
        var ci = CultureInfo.InvariantCulture;

        string Num(float v) => ((int)Math.Round(v, 0)).ToString(ci);

        switch (type)
        {
            case "QRCode":
            {
                // QRCode.MyToStringEZPL(x, y) + PrintMyToString (кодировка потока зависит от IsUTF8).
                var data = job.FillPrintingData(shape, bformat: true);
                var isUtf8 = TwoDBarcode.BoolVal(e, "IsUTF8", true);
                var enc = isUtf8 ? Encoding.UTF8 : TwoDBarcode.EncodingOf(TwoDBarcode.IntVal(e, "CodePage", 0));
                var gs1 = TwoDBarcode.BoolVal(e, "bGS1", false);
                var byteCount = enc.GetByteCount(data) + (gs1 ? 2 : 0);
                var mode = TwoDBarcode.QrModeInt(e);
                var qrType = TwoDBarcode.IntVal(e, "Type", 1);
                var ecc = TwoDBarcode.QrEccChar(e);
                var ver = TwoDBarcode.IntVal(e, "QrcodeVersion", 0);
                var mask = TwoDBarcode.IntVal(e, "Mask", 8);
                var mult = TwoDBarcode.IntVal(e, "Multiple", 5);
                var cmd = $"{name}{px.ToString(ci)},{py.ToString(ci)},{mode.ToString(ci)},{qrType.ToString(ci)},{ecc}{ver.ToString(ci)},{mask.ToString(ci)},{mult.ToString(ci)},{byteCount.ToString(ci)},{dir.ToString(ci)}\r\n{(gs1 ? "~1" : "")}{data}";
                output.WriteBytes(enc.GetBytes(cmd));
                output.Write("\r\n");
                return true;
            }
            case "DataMatrix":
            {
                // DataMatrix.MyToStringEZPL + GetCmd_EZPL + DMPrintMyToString.
                var data = job.FillPrintingData(shape, bformat: true, bcmd: true);
                var cp = TwoDBarcode.IntVal(e, "CodePage", 65001);
                var enc = TwoDBarcode.EncodingOf(cp == 0 ? 65001 : cp);
                var gs1 = TwoDBarcode.BoolVal(e, "bGS1", false);
                var byteCount = enc.GetByteCount(data) + (gs1 ? 2 : 0);
                var mult = TwoDBarcode.IntVal(e, "Multiple", 4);
                var sizeCode = TwoDBarcode.DataMatrixSizeCode(e);
                var cmd = $"{name}{px.ToString(ci)},{py.ToString(ci)},{mult.ToString(ci)},{dir.ToString(ci)}{sizeCode},{byteCount.ToString(ci)}\r\n{(gs1 ? "~1" : "")}{data}";
                output.WriteBytes(enc.GetBytes(cmd));
                output.Write("\r\n");
                return true;
            }
            case "Pdf417":
            {
                // Pdf417.MyToStringEZPL / GetCmd_EZPL (не переопределяет PrintMyToString -> шлёт UTF-8 строку + \r\n).
                var data = job.FillPrintingData(shape, bformat: true);
                var w = (int)Math.Round(TwoDBarcode.FloatVal(e, "Width", 2), 0);
                var h = (int)Math.Round(TwoDBarcode.FloatVal(e, "Height", 4), 0);
                var rows = TwoDBarcode.IntVal(e, "Rows", 3);
                var cols = TwoDBarcode.IntVal(e, "Columns", 3);
                var ecc = TwoDBarcode.IntVal(e, "ErrorCorrectionLevel", 1);
                var len = TwoDBarcode.ByteLenEzpl(data);
                if (TwoDBarcode.Val(e, "Symbology", "Pdf417") == "MacroPdf417")
                {
                    var mox = TwoDBarcode.IntVal(e, "MacroOffsetX", 0);
                    var moy = TwoDBarcode.IntVal(e, "MacroOffsetY", 0);
                    output.WriteLine($"PH{px.ToString(ci)},{py.ToString(ci)},{w.ToString(ci)},{h.ToString(ci)},{rows.ToString(ci)},{cols.ToString(ci)},{ecc.ToString(ci)},{len.ToString(ci)},{dir.ToString(ci)},{mox.ToString(ci)},{moy.ToString(ci)}\r\n{data}");
                }
                else
                {
                    output.WriteLine($"{name}{px.ToString(ci)},{py.ToString(ci)},{w.ToString(ci)},{h.ToString(ci)},{rows.ToString(ci)},{cols.ToString(ci)},{ecc.ToString(ci)},{len.ToString(ci)},{dir.ToString(ci)}\r\n{data}");
                }
                return true;
            }
            case "MicroPdf417":
            {
                var data = job.FillPrintingData(shape, bformat: true);
                var w = (int)Math.Round(TwoDBarcode.FloatVal(e, "Width", 2), 0);
                var h = (int)Math.Round(TwoDBarcode.FloatVal(e, "Height", 4), 0);
                var mode = TwoDBarcode.IntVal(e, "Mode", 3);
                var len = TwoDBarcode.ByteLenEzpl(data);
                output.WriteLine($"{name}{px.ToString(ci)},{py.ToString(ci)},{w.ToString(ci)},{h.ToString(ci)},{mode.ToString(ci)},{len.ToString(ci)},{dir.ToString(ci)}\r\n{data}");
                return true;
            }
            case "Aztec":
            {
                var data = job.FillPrintingData(shape, bformat: true, bcmd: true);
                var cp = TwoDBarcode.IntVal(e, "CodePage", 65001);
                var enc = TwoDBarcode.EncodingOf(cp == 0 ? 65001 : cp);
                var byteCount = enc.GetByteCount(data);
                var mult = TwoDBarcode.IntVal(e, "Multiple", 4);
                var ecic = TwoDBarcode.BoolVal(e, "bECIC", false) ? "Y" : "N";
                var ecc = TwoDBarcode.IntVal(e, "ErrorCorrectionLevel", 0);
                var menu = TwoDBarcode.BoolVal(e, "bMenu", false) ? "Y" : "N";
                var cmd = $"{name}{px.ToString(ci)},{py.ToString(ci)},{dir.ToString(ci)},{mult.ToString(ci)},{ecic},{ecc.ToString(ci)},{menu},{byteCount.ToString(ci)}\r\n{data}";
                output.WriteBytes(enc.GetBytes(cmd));
                output.Write("\r\n");
                return true;
            }
            case "MaxiCode":
            {
                var data = job.FillPrintingData(shape, bformat: true);
                var cnt = TwoDBarcode.IntVal(e, "SymbolCount", 1);
                var idx = TwoDBarcode.IntVal(e, "SymbolIndex", 1);
                var mode = TwoDBarcode.IntVal(e, "Mode", 4);
                var country = TwoDBarcode.Val(e, "CountryCode", "840");
                var postal = TwoDBarcode.Val(e, "PostalCode", "068107317");
                var @class = TwoDBarcode.Val(e, "Class", "666");
                output.WriteLine($"{name}{px.ToString(ci)},{py.ToString(ci)},{cnt.ToString(ci)},{idx.ToString(ci)},{mode.ToString(ci)},{country},{postal},{@class},{dir.ToString(ci)},{data}");
                return true;
            }
            case "GS1DataBar":
            {
                var data = job.FillPrintingData(shape, bformat: true);
                var sym = TwoDBarcode.DataBarSymbol(e);
                var narrow = Num(TwoDBarcode.FloatVal(e, "Narrow", 2));
                var seg = TwoDBarcode.IntVal(e, "SegmentsPerRow", 4);
                var height = Num(TwoDBarcode.FloatVal(e, "Height", 24));
                var cap = (int)TwoDBarcode.CaptionAlignmentOf(shape);
                output.WriteLine($"{name}{sym},{px.ToString(ci)},{py.ToString(ci)},{narrow},{seg.ToString(ci)},{height},{dir.ToString(ci)},{cap.ToString(ci)},{data}");
                return true;
            }
            case "GS1Composite":
            {
                var data = job.FillPrintingData(shape, bformat: true);
                var sym = TwoDBarcode.CompositeSymbol(e);
                var narrow = Num(TwoDBarcode.FloatVal(e, "Narrow", 2));
                var seg = TwoDBarcode.IntVal(e, "SegmentsPerRow", 4);
                var height = Num(TwoDBarcode.FloatVal(e, "Height", 0));
                var cap = (int)TwoDBarcode.CaptionAlignmentOf(shape);
                output.WriteLine($"{name}{sym},{px.ToString(ci)},{py.ToString(ci)},{narrow},{seg.ToString(ci)},{height},{dir.ToString(ci)},{cap.ToString(ci)},{data}");
                return true;
            }
            case "DotCode":
            {
                var data = job.FillPrintingData(shape, bformat: true, bcmd: true);
                var mult = TwoDBarcode.IntVal(e, "Multiple", 4);
                var len = TwoDBarcode.ByteLenEzpl(data);
                output.WriteLine($"{name},{px.ToString(ci)},{py.ToString(ci)},{mult.ToString(ci)},{len.ToString(ci)},{dir.ToString(ci)}\r\n{data}");
                return true;
            }
            case "CodaBlockF":
            {
                var data = job.FillPrintingData(shape, bformat: true);
                var narrow = Num(TwoDBarcode.FloatVal(e, "Narrow", 2));
                var height = Num(TwoDBarcode.FloatVal(e, "Height", 24));
                var cols = TwoDBarcode.IntVal(e, "ColsPerRow", 4);
                var rows = TwoDBarcode.IntVal(e, "Rows", 2);
                output.WriteLine($"{name},{px.ToString(ci)},{py.ToString(ci)},{narrow},2,{height},{dir.ToString(ci)},0,{cols.ToString(ci)},{rows.ToString(ci)},F,{data}");
                return true;
            }
            default:
                return false;
        }
    }

    private static string DefaultName(string typeName) => typeName switch
    {
        "QRCode" => "W",
        "DataMatrix" => "XRB",
        "Aztec" => "Z",
        "Pdf417" => "P",
        "MicroPdf417" => "PM",
        "MaxiCode" => "M",
        "GS1DataBar" => "B5",
        "GS1Composite" => "B6",
        "DotCode" => "B053",
        "CodaBlockF" => "B052",
        _ => typeName,
    };
}
