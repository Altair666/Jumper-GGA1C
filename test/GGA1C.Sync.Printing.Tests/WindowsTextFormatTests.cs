using System.Globalization;
using GGA1C.Sync.Printing.GoLabel.Ezpx;
using Xunit;

namespace GGA1C.Sync.Printing.Tests;

public sealed class WindowsTextFormatTests
{
    [Theory]
    [InlineData("Numeric", "", "1", "0", "#", "-1234", "1234")]
    [InlineData("Percent", "0", "", "", "", "1", "100%")]
    [InlineData("Date", "yDDD", "", "", "", "2026-02-01", "6032")]
    [InlineData("Time", "HH:mm:ss", "", "", "", "4:22 PM", "16:22:00")]
    [InlineData("DateTime", "yyyy/MM/dd HH:mm", "", "", "", "2026-12-22 13:15", "2026/12/22 13:15")]
    [InlineData("InsertStr", "-", "0,0", "2", "1,0", "123456", "12-3456")]
    [InlineData("InsertStr", "-", "1,0", "2", "0,0", "123456", "-12-34-56")]
    [InlineData("InsertStr", ":", "0,0", "2", "1,1", "0A0B", "10:11")]
    [InlineData("StrFmt", "2-2-2", "", "", "", "123456", "12-34-56")]
    [InlineData("Time", "HH:mm", "", "", "", "not time", "not time")]
    public void Formatted_values_follow_GoLabel_settings(string type, string p1, string p2, string p3, string p4, string data, string output)
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            Assert.Equal(output, new EzpxWindowsTextFormat(type, p1, p2, p3, p4).Apply(data, "en-US"));
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }
}
