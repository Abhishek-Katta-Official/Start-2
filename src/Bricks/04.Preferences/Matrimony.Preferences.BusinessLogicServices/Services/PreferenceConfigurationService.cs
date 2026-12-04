using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceConfigurationService(
    IPreferenceFieldSettingRepository settings,
    IMemberPlacementReader placements,
    PreferenceFieldResolver resolver,
    PreferenceAccessGuard access,
    PreferenceConfigurationAuthority authority,
    PreferenceFieldSettingWriter writer,
    PreferenceCommitter committer) : IPreferenceConfigurationService
{
    public async Task<PreferenceConfigurationResponse> ReadEffectiveAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        new(await resolver.ReadVersionAsync(tenantId, branchId, cancellationToken), ListSections(), (await resolver.ReadAsync(tenantId, branchId, cancellationToken)).MapToResponses());

    public async Task<PreferenceConfigurationResponse> ReadForMemberAsync(PreferenceCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.View, cancellationToken);
        var placement = await placements.ReadAsync(command.MemberUserId, cancellationToken);
        return await ReadEffectiveAsync(placement.TenantId, placement.BranchId, cancellationToken);
    }

    public IReadOnlyList<PreferenceSectionResponse> ListSections() => PreferenceSectionCatalogue.All.Select(section => section.MapToResponse()).ToList();

    public async Task<PreferenceScopeConfigurationResponse> ReadScopeAsync(string scope, Guid? scopeId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var level = EnumReader.Read<PreferenceConfigurationScope>(scope, "Scope");
        var tenantOfScope = await authority.EnsureAsync(actorUserId, level, scopeId, cancellationToken);
        return await BuildScopeAsync(level, level == PreferenceConfigurationScope.Platform ? null : scopeId, tenantOfScope, cancellationToken);
    }

    public async Task<PreferenceScopeConfigurationResponse> ReplaceScopeAsync(string scope, Guid? scopeId, ReplacePreferenceFieldOverridesRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var level = EnumReader.Read<PreferenceConfigurationScope>(scope, "Scope");
        var tenantOfScope = await authority.EnsureAsync(actorUserId, level, scopeId, cancellationToken);
        var ownScopeId = level == PreferenceConfigurationScope.Platform ? null : scopeId;
        var change = new PreferenceScopeChange(level, ownScopeId, (request.Fields ?? []).Select(field => field.MapToOverride()).ToList(), request.Summary.TrimToNull() ?? $"{level} preference fields changed", actorUserId);
        await writer.ReplaceAsync(change, PreferenceFieldConfigurationRules.Resolve(await resolver.ReadParentLayersAsync(level, tenantOfScope, cancellationToken)), cancellationToken);
        return await CommitAndBuildAsync(level, ownScopeId, tenantOfScope, cancellationToken);
    }

    private async Task<PreferenceScopeConfigurationResponse> CommitAndBuildAsync(PreferenceConfigurationScope level, Guid? scopeId, Guid? tenantOfScope, CancellationToken cancellationToken)
    {
        await committer.CommitAsync(cancellationToken);
        return await BuildScopeAsync(level, scopeId, tenantOfScope, cancellationToken);
    }

    private async Task<PreferenceScopeConfigurationResponse> BuildScopeAsync(PreferenceConfigurationScope level, Guid? scopeId, Guid? tenantOfScope, CancellationToken cancellationToken)
    {
        var parents = await resolver.ReadParentLayersAsync(level, tenantOfScope, cancellationToken);
        var own = await settings.ListAsync(level, scopeId, cancellationToken);
        var effective = PreferenceFieldConfigurationRules.Resolve([.. parents, own.Select(setting => setting.ToOverride()).ToList()]);
        return new PreferenceScopeConfigurationResponse(level.ToString(), scopeId, await settings.FindLatestRevisionAsync(level, scopeId, cancellationToken),
            PreferenceFieldConfigurationRules.Resolve(parents).MapToResponses(), own.Select(setting => setting.MapToResponse()).ToList(), effective.MapToResponses(),
            (await settings.ListRevisionsAsync(level, scopeId, cancellationToken)).Select(revision => revision.MapToResponse()).ToList());
    }
}
