using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchFieldResolver(ISearchFieldSettingRepository settings)
{
    public async Task<IReadOnlyList<EffectiveSearchField>> ReadForContextAsync(SearchContext context, CancellationToken cancellationToken)
    {
        var fields = await ReadAsync(context.TenantId, context.BranchId, cancellationToken);
        return context.IsMemberContext ? SearchFieldConfigurationRules.ForMembers(fields) : fields;
    }

    public async Task<IReadOnlyList<EffectiveSearchField>> ReadAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        SearchFieldConfigurationRules.Resolve(await ReadLayersAsync(tenantId, branchId, cancellationToken));

    public async Task<IReadOnlyList<IReadOnlyList<SearchFieldOverride>>> ReadLayersAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
    [
        await ReadLayerAsync(SearchConfigurationScope.Platform, null, cancellationToken),
        tenantId is { } tenant ? await ReadLayerAsync(SearchConfigurationScope.Tenant, tenant, cancellationToken) : [],
        branchId is { } branch ? await ReadLayerAsync(SearchConfigurationScope.Branch, branch, cancellationToken) : [],
    ];

    public async Task<IReadOnlyList<IReadOnlyList<SearchFieldOverride>>> ReadParentLayersAsync(SearchConfigurationScope scope, Guid? tenantId, CancellationToken cancellationToken) =>
        scope == SearchConfigurationScope.Platform ? []
        : [await ReadLayerAsync(SearchConfigurationScope.Platform, null, cancellationToken), scope == SearchConfigurationScope.Branch && tenantId is { } id ? await ReadLayerAsync(SearchConfigurationScope.Tenant, id, cancellationToken) : []];

    public async Task<IReadOnlyList<SearchFieldOverride>> ReadLayerAsync(SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        (await settings.ListAsync(scope, scopeId, cancellationToken)).Select(setting => setting.ToOverride()).ToList();

    public async Task<string> ReadVersionAsync(SearchContext context, CancellationToken cancellationToken) =>
        $"P{await settings.FindLatestRevisionAsync(SearchConfigurationScope.Platform, null, cancellationToken)}"
        + $".T{(context.TenantId is { } tenant ? await settings.FindLatestRevisionAsync(SearchConfigurationScope.Tenant, tenant, cancellationToken) : 0)}"
        + $".B{(context.BranchId is { } branch ? await settings.FindLatestRevisionAsync(SearchConfigurationScope.Branch, branch, cancellationToken) : 0)}";
}
