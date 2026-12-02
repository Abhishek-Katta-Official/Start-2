using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileFieldConfigurationResolver(IProfileFieldSettingRepository settings, IMemberPlacementReader placements)
{
    public async Task<IReadOnlyList<EffectiveProfileField>> ResolveForMemberAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var placement = await placements.ReadAsync(memberUserId, cancellationToken);
        return await ResolveAsync(placement.TenantId, placement.BranchId, cancellationToken);
    }

    public async Task<IReadOnlyList<EffectiveProfileField>> ResolveAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken)
    {
        var platform = await ReadLayerAsync(ConfigurationScope.Platform, null, cancellationToken);
        var tenant = tenantId is { } tenantScope ? await ReadLayerAsync(ConfigurationScope.Tenant, tenantScope, cancellationToken) : [];
        var branch = branchId is { } branchScope ? await ReadLayerAsync(ConfigurationScope.Branch, branchScope, cancellationToken) : [];
        return ProfileFieldConfigurationRules.Resolve([platform, tenant, branch]);
    }

    public async Task<IReadOnlyList<ProfileFieldOverride>> ReadLayerAsync(ConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        (await settings.ListAsync(scope, scopeId, cancellationToken)).Select(setting => setting.ToOverride()).ToList();
}
