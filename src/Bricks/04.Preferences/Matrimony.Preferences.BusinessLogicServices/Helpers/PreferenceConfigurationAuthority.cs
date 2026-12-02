using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceConfigurationAuthority(IStaffScopeReader scopes, IBranchDirectory branches)
{
    public async Task<Guid?> EnsureAsync(Guid actorUserId, PreferenceConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken)
    {
        var staffScope = await scopes.ReadAsync(actorUserId, cancellationToken);
        var tenantId = scope == PreferenceConfigurationScope.Branch ? await branches.FindTenantOfActiveBranchAsync(RequireScopeId(scopeId), cancellationToken) ?? throw PreferenceErrors.ScopeRequired() : scopeId;
        var isAllowed = scope switch
        {
            PreferenceConfigurationScope.Platform => staffScope.IsPlatformWide,
            PreferenceConfigurationScope.Tenant => staffScope.CoversTenant(RequireScopeId(scopeId)),
            _ => staffScope.CoversBranch(tenantId!.Value, scopeId),
        };
        return isAllowed ? tenantId : throw PreferenceErrors.Forbidden();
    }

    private static Guid RequireScopeId(Guid? scopeId) => scopeId ?? throw PreferenceErrors.ScopeRequired();
}
