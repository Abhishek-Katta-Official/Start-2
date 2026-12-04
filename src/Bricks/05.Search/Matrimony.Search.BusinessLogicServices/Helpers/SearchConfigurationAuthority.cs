using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchConfigurationAuthority(IStaffScopeReader scopes, IBranchDirectory branches)
{
    public async Task<Guid?> EnsureAsync(Guid actorUserId, SearchConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken)
    {
        var staffScope = await scopes.ReadAsync(actorUserId, cancellationToken);
        var tenantId = scope == SearchConfigurationScope.Branch ? await branches.FindTenantOfActiveBranchAsync(RequireScopeId(scopeId), cancellationToken) ?? throw SearchErrors.ScopeRequired() : scopeId;
        var isAllowed = scope switch
        {
            SearchConfigurationScope.Platform => staffScope.IsPlatformWide,
            SearchConfigurationScope.Tenant => staffScope.CoversTenant(RequireScopeId(scopeId)),
            _ => staffScope.CoversBranch(tenantId!.Value, scopeId),
        };
        return isAllowed ? tenantId : throw SearchErrors.Forbidden();
    }

    private static Guid RequireScopeId(Guid? scopeId) => scopeId ?? throw SearchErrors.ScopeRequired();
}
