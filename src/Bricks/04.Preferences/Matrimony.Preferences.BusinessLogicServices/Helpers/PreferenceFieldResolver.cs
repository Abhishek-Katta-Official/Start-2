using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceFieldResolver(IPreferenceFieldSettingRepository settings, IMemberPlacementReader placements)
{
    public async Task<IReadOnlyList<EffectivePreferenceField>> ReadForMemberAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var placement = await placements.ReadAsync(memberUserId, cancellationToken);
        return await ReadAsync(placement.TenantId, placement.BranchId, cancellationToken);
    }

    public async Task<IReadOnlyList<EffectivePreferenceField>> ReadAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        PreferenceFieldConfigurationRules.Resolve(await ReadLayersAsync(tenantId, branchId, cancellationToken));

    public async Task<IReadOnlyList<IReadOnlyList<PreferenceFieldOverride>>> ReadLayersAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
    [
        await ReadLayerAsync(PreferenceConfigurationScope.Platform, null, cancellationToken),
        tenantId is { } tenant ? await ReadLayerAsync(PreferenceConfigurationScope.Tenant, tenant, cancellationToken) : [],
        branchId is { } branch ? await ReadLayerAsync(PreferenceConfigurationScope.Branch, branch, cancellationToken) : [],
    ];

    public async Task<IReadOnlyList<IReadOnlyList<PreferenceFieldOverride>>> ReadParentLayersAsync(PreferenceConfigurationScope scope, Guid? tenantId, CancellationToken cancellationToken)
    {
        if (scope == PreferenceConfigurationScope.Platform) return [];
        var platform = await ReadLayerAsync(PreferenceConfigurationScope.Platform, null, cancellationToken);
        var tenant = scope == PreferenceConfigurationScope.Branch && tenantId is { } id ? await ReadLayerAsync(PreferenceConfigurationScope.Tenant, id, cancellationToken) : [];
        return [platform, tenant];
    }

    public async Task<IReadOnlyList<PreferenceFieldOverride>> ReadLayerAsync(PreferenceConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        (await settings.ListAsync(scope, scopeId, cancellationToken)).Select(setting => setting.ToOverride()).ToList();

    public async Task<string> ReadVersionAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        $"P{await settings.FindLatestRevisionAsync(PreferenceConfigurationScope.Platform, null, cancellationToken)}"
        + $".T{(tenantId is { } tenant ? await settings.FindLatestRevisionAsync(PreferenceConfigurationScope.Tenant, tenant, cancellationToken) : 0)}"
        + $".B{(branchId is { } branch ? await settings.FindLatestRevisionAsync(PreferenceConfigurationScope.Branch, branch, cancellationToken) : 0)}";
}
