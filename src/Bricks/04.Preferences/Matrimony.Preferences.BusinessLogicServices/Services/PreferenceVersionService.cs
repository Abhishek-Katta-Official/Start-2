using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceVersionService(
    IPreferenceVersionRepository versions,
    IPreferenceChangeAuditRepository audits,
    PreferenceLoader loader,
    PreferenceAccessGuard access,
    PreferenceCriteriaWriter writer,
    PreferenceCommitter committer,
    PreferenceResponseBuilder responses) : IPreferenceVersionService
{
    public const int HistoryLimit = 200;

    public async Task<IReadOnlyList<PreferenceVersionResponse>> ListVersionsAsync(PreferenceCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.HistoryView, cancellationToken);
        var preference = await loader.RequireAsync(command, cancellationToken);
        return (await versions.ListAsync(preference.Id, cancellationToken)).Select(version => version.MapToResponse(preference.CurrentVersionNumber)).ToList();
    }

    public async Task<PreferenceVersionDetailResponse> FindVersionAsync(PreferenceCommand command, int versionNumber, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.HistoryView, cancellationToken);
        var preference = await loader.RequireAsync(command, cancellationToken);
        var version = await versions.FindAsync(preference.Id, versionNumber, cancellationToken) ?? throw PreferenceErrors.VersionNotFound();
        return version.MapToDetail(preference.CurrentVersionNumber, !await access.SeesSensitiveAsync(command.Actor, cancellationToken));
    }

    public async Task<PreferenceVersionDetailResponse?> FindActiveVersionAsync(PreferenceCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.View, cancellationToken);
        var preference = await loader.RequireAsync(command, cancellationToken);
        var version = preference.CurrentVersionNumber is { } number ? await versions.FindAsync(preference.Id, number, cancellationToken) : null;
        return version?.MapToDetail(preference.CurrentVersionNumber, !await access.SeesSensitiveAsync(command.Actor, cancellationToken));
    }

    public async Task<PreferenceSetResponse> RestoreVersionAsync(PreferenceCommand command, int versionNumber, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.VersionRestore, cancellationToken);
        var preference = await loader.RequireAsync(command, cancellationToken);
        var version = await versions.FindAsync(preference.Id, versionNumber, cancellationToken) ?? throw PreferenceErrors.VersionNotFound();
        await writer.WriteAsync(preference, version.Criteria, command, $"Restored from version {versionNumber}", cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildAsync(preference, command, cancellationToken);
    }

    public async Task<IReadOnlyList<PreferenceChangeResponse>> ListHistoryAsync(PreferenceCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.HistoryView, cancellationToken);
        var preference = await loader.RequireAsync(command, cancellationToken);
        var redact = !await access.SeesSensitiveAsync(command.Actor, cancellationToken);
        return (await audits.ListAsync(preference.Id, HistoryLimit, cancellationToken)).Select(audit => audit.MapToResponse(redact)).ToList();
    }
}
