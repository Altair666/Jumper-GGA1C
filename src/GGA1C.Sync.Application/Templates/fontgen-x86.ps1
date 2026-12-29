param(
    [Parameter(Mandatory = $true)][string]$Mode,
    [string]$Lang = "",
    [Parameter(Mandatory = $true)][string]$FaceB64,
    [string]$CustomB64 = "",
    [Parameter(Mandatory = $true)][int]$PointSize,
    [Parameter(Mandatory = $true)][string]$SlotChar,
    [Parameter(Mandatory = $true)][string]$OutFile,
    [int]$Weight = 400,
    [int]$Italic = 0,
    [int]$Dpi = 96
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
$src = @'
using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

public class FontGenRunner
{
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool SetDllDirectory(string s);
    [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr LoadLibrary(string s);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc cb, IntPtr l);
    [DllImport("user32.dll")] static extern void GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder sb, int n);
    [DllImport("user32.dll")] static extern IntPtr GetDlgItem(IntPtr hDlg, int nIDDlgItem);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
    delegate bool EnumProc(IntPtr h, IntPtr l);

    [DllImport("FontFile.dll", EntryPoint = "CreateDownloadFontFile")]
    static extern int CreateDownloadFontFile(IntPtr hwnd, byte[] filename, IntPtr useFont, int charset, char charIndex);

    [DllImport("FontFile.dll", EntryPoint = "CreateCTFontFile")]
    static extern int CreateCTFontFile(IntPtr hwnd, byte[] filename, byte[] lpfacename, byte[] downloadName, int charset, int fontSize, IntPtr logfont, char charIndex);
    [DllImport("FontFile.dll", EntryPoint = "CreateCNFontFile")]
    static extern int CreateCNFontFile(IntPtr hwnd, byte[] filename, byte[] lpfacename, byte[] downloadName, int charset, int fontSize, IntPtr logfont, char charIndex);
    [DllImport("FontFile.dll", EntryPoint = "CreateJPFontFile")]
    static extern int CreateJPFontFile(IntPtr hwnd, byte[] filename, byte[] lpfacename, byte[] downloadName, int charset, int fontSize, IntPtr logfont, char charIndex);
    [DllImport("FontFile.dll", EntryPoint = "CreateKOFontFile")]
    static extern int CreateKOFontFile(IntPtr hwnd, byte[] filename, byte[] lpfacename, byte[] downloadName, int charset, int fontSize, IntPtr logfont, char charIndex);

    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr h);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    class LOGFONTW
    {
        public int lfHeight = 100, lfWidth = 0, lfEscapement = 0, lfOrientation = 0, lfWeight = 400;
        public byte lfItalic = 0, lfUnderline = 0, lfStrikeOut = 0, lfCharSet = 0, lfOutPrecision = 0, lfClipPrecision = 0, lfQuality = 0, lfPitchAndFamily = 0;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string lfFaceName = "";
    }

    static byte[] Ansi(string s, int cp)
    {
        var raw = Encoding.GetEncoding(cp).GetBytes(s);
        var b = new byte[raw.Length + 128];
        Array.Copy(raw, b, raw.Length);
        return b;
    }

    static bool FontExists(string family)
    {
        using (var ifc = new InstalledFontCollection())
        {
            foreach (var f in ifc.Families)
                if (string.Equals(f.Name, family, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    // faceSpec is candidates separated by | (e.g. "MS Mincho|MS Gothic"); pick first installed.
    public static string Run(string mode, string lang, string faceSpec, string custom, int pointSize, string slot, string outFile, int weight, int italic, int dpi, string gDir)
    {
        string face = null;
        foreach (var cand in faceSpec.Split('|'))
        {
            string c = cand.Trim();
            if (c.Length > 0 && FontExists(c)) { face = c; break; }
        }
        if (face == null) return "{\"rc\":-98,\"face\":\"\",\"height\":0,\"size\":0,\"err\":\"" + B64("FontNotInstalled:" + faceSpec) + "\",\"diag\":\"\"}";

        SetDllDirectory(gDir);
        IntPtr lib = LoadLibrary(Path.Combine(gDir, "FontFile.dll"));
        if (lib == IntPtr.Zero) return "{\"rc\":-99,\"face\":\"\",\"height\":0,\"size\":0,\"err\":\"LoadLibrary failed\",\"diag\":\"\"}";

        var done = new ManualResetEventSlim(false);
        int rc = -1; string faceOut = ""; int hOut = pointSize; string err = ""; string diag = "";
        IntPtr hFont = IntPtr.Zero;
        Font sysFont = null;
        using (var form = new Form { Width = 200, Height = 100, ShowInTaskbar = false, WindowState = FormWindowState.Minimized })
        {
            form.Load += (s, e) =>
            {
                form.Hide();
                try
                {
                    if (mode == "soft")
                    {
                        FontStyle st = FontStyle.Regular;
                        if (weight >= 600) st |= FontStyle.Bold;
                        if (italic != 0) st |= FontStyle.Italic;
                        sysFont = new Font(face, pointSize, st, GraphicsUnit.Point);
                        hFont = sysFont.ToHfont();
                        if (hFont == IntPtr.Zero) throw new Exception("ToHfont failed");
                        rc = CreateDownloadFontFile(form.Handle, Ansi(outFile, 1252), hFont, 1, slot[0]);
                        faceOut = face;
                        hOut = pointSize;
                    }
                    else
                    {
                        // In session 0 (S4U) IsWindowVisible is false on non-interactive window stations,
                        // so filter only by own PID + #32770 and click the OK button via BM_CLICK.
                        string seen = "";
                        int clicks = 0;
                        var w = new Thread(() => {
                            var sw = System.Diagnostics.Stopwatch.StartNew();
                            while (sw.Elapsed.TotalSeconds < 50 && !done.IsSet)
                            {
                                bool closeOnly = sw.Elapsed.TotalSeconds >= 30;
                                EnumWindows((h, l) => {
                                    uint pid; GetWindowThreadProcessId(h, out pid);
                                    if (pid == (uint)System.Diagnostics.Process.GetCurrentProcess().Id)
                                    {
                                        var cls = new StringBuilder(64); GetClassName(h, cls, 64);
                                        string cname = cls.ToString();
                                        if (!seen.Contains("[" + cname + "]") && seen.Length < 300) seen += "[" + cname + "]";
                                        if (cname == "#32770")
                                        {
                                            if (closeOnly)
                                            {
                                                PostMessage(h, 0x0010, IntPtr.Zero, IntPtr.Zero);
                                            }
                                            else
                                            {
                                                IntPtr btn = GetDlgItem(h, 1);
                                                if (btn != IntPtr.Zero && IsWindow(btn)) SendMessage(btn, 0x00F5, IntPtr.Zero, IntPtr.Zero);
                                                if (!done.IsSet) PostMessage(h, 0x0111, (IntPtr)1, btn);
                                                if (IsWindow(h)) { clicks++; }
                                            }
                                        }
                                    }
                                    return true;
                                }, IntPtr.Zero);
                                Thread.Sleep(250);
                            }
                        }) { IsBackground = true };
                        w.Start();
                        IntPtr p = Marshal.AllocHGlobal(92);
                        for (int z = 0; z < 92; z++) Marshal.WriteByte(p, z, 0);
                        Marshal.StructureToPtr(new LOGFONTW(), p, false);
                        int cs = lang == "CT" ? 136 : lang == "CN" ? 134 : lang == "JP" ? 128 : 129;
                        char ch = slot.Length > 0 ? slot[0] : '1';
                        if (lang == "CT") rc = CreateCTFontFile(form.Handle, Ansi(outFile, 1252), Ansi(face, 1252), Ansi(custom, 1252), cs, pointSize, p, ch);
                        else if (lang == "CN") rc = CreateCNFontFile(form.Handle, Ansi(outFile, 1252), Ansi(face, 1252), Ansi(custom, 1252), cs, pointSize, p, ch);
                        else if (lang == "JP") rc = CreateJPFontFile(form.Handle, Ansi(outFile, 1252), Ansi(face, 1252), Ansi(custom, 1252), cs, pointSize, p, ch);
                        else rc = CreateKOFontFile(form.Handle, Ansi(outFile, 1252), Ansi(face, 1252), Ansi(custom, 1252), cs, pointSize, p, ch);
                        done.Set();
                        Thread.Sleep(300);
                        var res = (LOGFONTW)Marshal.PtrToStructure(p, typeof(LOGFONTW));
                        faceOut = res.lfFaceName; hOut = res.lfHeight;
                        Marshal.FreeHGlobal(p);
                        diag = "faceUsed=" + face + "; classes=" + seen + "; okSent=" + clicks;
                    }
                }
                catch (Exception ex) { err = ex.Message; }
                done.Set();
                form.Close();
            };
            Application.Run(form);
        }
        if (hFont != IntPtr.Zero) DeleteObject(hFont);
        if (sysFont != null) sysFont.Dispose();
        int fsize = File.Exists(outFile) ? (int)new FileInfo(outFile).Length : 0;
        return "{\"rc\":" + rc + ",\"face\":\"" + B64(faceOut) + "\",\"height\":" + hOut + ",\"size\":" + fsize + ",\"err\":\"" + B64(err) + "\",\"diag\":\"" + B64(diag) + "\"}";
    }

    static string B64(string s) { return Convert.ToBase64String(Encoding.UTF8.GetBytes(s ?? "")); }
}
'@
Add-Type -TypeDefinition $src -ReferencedAssemblies @('System.Windows.Forms.dll','System.Drawing.dll','System.dll','System.Core.dll') -IgnoreWarnings
$face = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($FaceB64))
$custom = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($CustomB64))
$json = [FontGenRunner]::Run($Mode, $Lang, $face, $custom, $PointSize, $SlotChar, $OutFile, $Weight, $Italic, $Dpi, 'C:\Program Files (x86)\GoDEX\GoLabel II')
[Console]::Out.WriteLine($json)
