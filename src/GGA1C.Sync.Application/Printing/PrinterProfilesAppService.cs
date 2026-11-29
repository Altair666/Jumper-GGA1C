using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GGA1C.Sync.Permissions;
using GGA1C.Sync.Printing.Profiles;
using GGA1C.Sync.Printing.Devices;
using System.Threading;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Users;

namespace GGA1C.Sync.Printing;

public interface IPrinterProfilesAppService : IApplicationService
{
    Task<PrinterProfile> ReadAsync(string printerId);
    Task<PrinterProfile> SaveAsync(string printerId, long revision, IReadOnlyDictionary<string, double> values);
    Task<PrinterProfile> SaveConnectionAsync(string printerId, long revision, PrinterConnection connection);
    Task<PrinterApplicationOptions> ReadOptionsAsync();
    Task<PrinterApplicationOptions> SaveOptionAsync(string id, bool enabled);
    Task<IReadOnlyDictionary<string, double>> ReadDraftAsync(PrinterConnection connection);
    Task<IReadOnlyDictionary<string, double>> SaveDraftFieldAsync(PrinterConnection connection, string id, double value);
    Task<IReadOnlyDictionary<string, double>> ResetDraftAsync(PrinterConnection connection);
    bool SettingsDryRun { get; }
    Task<IReadOnlyList<DiscoveredPrinter>> ScanAsync(PrinterConnection draft, CancellationToken ct);
    Task<PrinterSettingsRead> RefreshAsync(CancellationToken ct);
    Task<PrinterSettingsResult> SetAsync(IReadOnlyDictionary<string, double> values, CancellationToken ct);
    Task<PrinterSettingsResult> BuzzerAsync(CancellationToken ct);
    Task<PrinterProfile> OfferLegacyLengthsAsync(IReadOnlyList<double> lengths);
    Task<PrinterProfile> ResolveLegacyLengthsAsync(double selected);
}

[RemoteService(IsEnabled = false)]
[Authorize(SyncPermissions.Admin)]
public class PrinterProfilesAppService(PrinterProfiles profiles, GodexPrinterSettings device) : SyncAppService, IPrinterProfilesAppService
{
    public virtual Task<PrinterProfile> ReadAsync(string printerId) => profiles.ReadAsync(CurrentTenant.Id, printerId);

    public virtual Task<PrinterProfile> SaveAsync(string printerId, long revision, IReadOnlyDictionary<string, double> values) =>
        profiles.SaveAsync(CurrentTenant.Id, printerId, revision, values);

    public virtual Task<PrinterProfile> SaveConnectionAsync(string printerId, long revision, PrinterConnection connection) =>
        profiles.SaveConnectionAsync(CurrentTenant.Id, printerId, revision, connection);

    public virtual Task<PrinterApplicationOptions> ReadOptionsAsync() => profiles.ReadOptionsAsync(CurrentTenant.Id);

    public virtual Task<PrinterApplicationOptions> SaveOptionAsync(string id, bool enabled) =>
        profiles.SaveOptionAsync(CurrentTenant.Id, id, enabled);

    public virtual Task<IReadOnlyDictionary<string, double>> ReadDraftAsync(PrinterConnection connection) =>
        profiles.ReadDraftAsync(CurrentTenant.Id, CurrentUser.GetId(), connection);

    public virtual Task<IReadOnlyDictionary<string, double>> SaveDraftFieldAsync(PrinterConnection connection, string id, double value) =>
        profiles.SaveDraftFieldAsync(CurrentTenant.Id, CurrentUser.GetId(), connection, id, value);

    public virtual Task<IReadOnlyDictionary<string, double>> ResetDraftAsync(PrinterConnection connection) =>
        profiles.ResetDraftAsync(CurrentTenant.Id, CurrentUser.GetId(), connection);

    public bool SettingsDryRun => device.DryRun;

    public virtual Task<IReadOnlyList<DiscoveredPrinter>> ScanAsync(PrinterConnection draft, CancellationToken ct) =>
        device.ScanAsync(draft, ct);

    public virtual Task<PrinterSettingsRead> RefreshAsync(CancellationToken ct) => device.RefreshAsync(CurrentTenant.Id, ct);

    public virtual Task<PrinterSettingsResult> SetAsync(IReadOnlyDictionary<string, double> values, CancellationToken ct) =>
        device.SetAsync(CurrentTenant.Id, values, ct);

    public virtual Task<PrinterSettingsResult> BuzzerAsync(CancellationToken ct) => device.BuzzerAsync(CurrentTenant.Id, ct);

    public virtual Task<PrinterProfile> OfferLegacyLengthsAsync(IReadOnlyList<double> lengths) =>
        profiles.OfferLegacyLengthsAsync(CurrentTenant.Id, lengths);

    public virtual Task<PrinterProfile> ResolveLegacyLengthsAsync(double selected) =>
        profiles.ResolveLegacyLengthsAsync(CurrentTenant.Id, selected);
}

// Subscriptions are in-process renderer callbacks, not application commands or DTOs.
public sealed class PrinterProfileEvents(PrinterProfiles profiles, ICurrentTenant tenant, IPermissionChecker permissions)
    : ITransientDependency
{
    public async Task<IDisposable> ObserveAsync(Action<PrinterProfile> observer)
    {
        if (!await permissions.IsGrantedAsync(SyncPermissions.Admin))
            throw new AbpAuthorizationException();
        return profiles.Observe(tenant.Id, observer);
    }
}
