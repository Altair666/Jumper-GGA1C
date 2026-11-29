namespace GGA1C.Sync.Printing.Profiles;

/// <summary>The last complete read from a specific LAN endpoint, never a draft.</summary>
public sealed record PrinterSettingsSnapshot(string IPv4, int Port, DateTimeOffset ReadAtUtc,
    IReadOnlyDictionary<string, double> Values, double MeasuredLengthMm)
{
    internal bool Matches(PrinterConnection connection) => IPv4 == connection.IPv4 && Port == connection.Port;
}

internal sealed record PrinterSettingsDraftData(string IPv4, int Port, Dictionary<string, double> Values, int SchemaVersion = 1)
{
    internal bool Matches(PrinterConnection connection) => IPv4 == connection.IPv4 && Port == connection.Port;
}
