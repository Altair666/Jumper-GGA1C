namespace GGA1C.Sync.Printing.GoLabel.Ezpl;

/// <summary>Graphic.ConvertSpecialCharToASCII из GoLabel II (bReplaceSpecialCharFromDB, ChkToAscii):
/// заменяет строковые обозначения управляющих символов вида &lt;CR&gt;, &lt;GS&gt;, &lt;FNC1&gt; на сами символы ASCII.
/// Для US поддерживаются оба написания: вариант GoLabel &lt;&lt;US&gt; и обычный &lt;US&gt;.</summary>
public static class SpecialCharConverter
{
    private static readonly string[] SpecialString =
    [
        "<SOH>", "<STX>", "<ETX>", "<EOT>", "<ENQ>", "<ACK>", "<BEL>", "<BS>", "<HT>", "<LF>",
        "<VT>", "<FF>", "<CR>", "<SO>", "<SI>", "<DLE>", "<DC1>", "<DC2>", "<DC3>", "<DC4>",
        "<NAK>", "<SYN>", "<ETB>", "<CAN>", "<EM>", "<SUB>", "<ESC>", "<FS>", "<GS>", "<RS>",
        "<<US>", "<US>", "<FNC1>", "<FNC2>", "<FNC3>", "<FNC4>", "<DEL>",
    ];

    private static readonly char[] SpecialCode =
    [
        '\u0001', '\u0002', '\u0003', '\u0004', '\u0005', '\u0006', '\a', '\b', '\t', '\n',
        '\v', '\f', '\r', '\u000e', '\u000f', '\u0010', '\u0011', '\u0012', '\u0013', '\u0014',
        '\u0015', '\u0016', '\u0017', '\u0018', '\u0019', '\u001a', '\u001b', '\u001c', '\u001d', '\u001e',
        '\u001f', '\u001f', 'Ê', 'Å', 'Ä', 'É', '\u007f',
    ];

    public static string Convert(string lineData)
    {
        if (string.IsNullOrEmpty(lineData)) return lineData ?? "";
        string text = lineData;
        for (int i = 0; i < SpecialString.Length; i++)
        {
            while (true)
            {
                int idx = text.IndexOf(SpecialString[i], StringComparison.Ordinal);
                if (idx < 0) break;
                text = text[..idx] + SpecialCode[i] + text[(idx + SpecialString[i].Length)..];
            }
        }
        return text;
    }
}
