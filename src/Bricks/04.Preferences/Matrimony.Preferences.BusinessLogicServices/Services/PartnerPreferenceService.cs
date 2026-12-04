using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PartnerPreferenceService(
    IPartnerPreferenceRepository repository,
    PreferenceLoader loader,
    PreferenceAccessGuard access,
    PreferenceCreator creator,
    PreferenceCriteriaWriter writer,
    PreferenceCommitter committer,
    PreferenceResponseBuilder responses,
    PreferenceScopeFilter scopeFilter,
    PreferenceClock clock) : IPartnerPreferenceService
{
    public async Task<PreferenceSetResponse?> FindAsync(PreferenceCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.View, cancellationToken);
        return await loader.FindAsync(command.MemberUserId, cancellationToken) is { } preference ? await responses.BuildAsync(preference, command, cancellationToken) : null;
    }

    public Task<PreferenceSetResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken) =>
        FindAsync(new PreferenceCommand(userId, new PreferenceActor(userId, PreferenceChangeSource.System), null), cancellationToken);

    public async Task<PreferenceSetResponse> CreateAsync(PreferenceCommand command, CreatePreferenceSetRequest request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.Create, cancellationToken);
        var preference = await creator.CreateAsync(command, request.Name, request.Description, cancellationToken);
        await writer.WriteAsync(preference, PreferenceCriteriaEditor.Apply(preference.Criteria, request.Criteria ?? [], []), command, null, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildAsync(preference, command, cancellationToken);
    }

    public async Task<PreferenceSetResponse> SaveLegacyAsync(PreferenceCommand command, PartnerPreferenceRequest request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.Update, cancellationToken);
        var preference = await creator.FindOrCreateAsync(command, cancellationToken);
        await writer.WriteAsync(preference, LegacyCriteriaConversion.Merge(preference.Criteria, request.MapToFlat()), command, null, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildAsync(preference, command, cancellationToken);
    }

    public async Task<PreferenceSetResponse> ChangeSettingsAsync(PreferenceCommand command, PreferenceSettingsRequest request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.Update, cancellationToken);
        var preference = await loader.RequireAsync(command, cancellationToken);
        preference.ChangeSettings(request.MapToSettings(preference));
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildAsync(preference, command, cancellationToken);
    }

    public async Task<PreferenceValidationResponse> ValidateAsync(PreferenceCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.View, cancellationToken);
        return await responses.ValidateAsync(await loader.RequireAsync(command, cancellationToken), cancellationToken);
    }

    public async Task<IReadOnlyList<PreferenceSummaryLineResponse>> SummarizeAsync(PreferenceCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.View, cancellationToken);
        var preference = await loader.RequireAsync(command, cancellationToken);
        return preference.Criteria.MapToSummaryLines(!await access.SeesSensitiveAsync(command.Actor, cancellationToken));
    }

    public async Task<IReadOnlyList<PreferenceSetSummaryResponse>> ListAsync(Guid? staffUserId, CancellationToken cancellationToken)
    {
        var all = await repository.ListAsync(cancellationToken);
        var visible = staffUserId is { } staff ? await scopeFilter.FilterAsync(staff, all, cancellationToken) : all;
        return visible.Select(preference => preference.MapToSummary(clock.Now)).ToList();
    }

    public async Task<PartnerPreferenceStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToStatistics();

    public async Task<SharedPreferencesResponse?> FindSharedAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        await loader.FindAsync(ownerUserId, cancellationToken) is { Visibility: PreferenceVisibility.Registered } preference && preference.IsInEffect(clock.Now)
            ? new SharedPreferencesResponse(ownerUserId, preference.Name, preference.PublishedCriteria.Where(criterion => PreferenceFieldCatalogue.Find(criterion.FieldCode)?.IsSensitive != true).MapToSummaryLines(true))
            : null;
}
