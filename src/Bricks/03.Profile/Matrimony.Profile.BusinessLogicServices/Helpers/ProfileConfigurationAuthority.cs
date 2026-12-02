using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileConfigurationAuthority(IStaffScopeReader scopes, IBranchDirectory branches)
{
    public async Task<Guid?> EnsureAsync(Guid actorUserId, ConfigurationScope scope, Guid? scopeId, CancellationToken cancellationToken)
    {
        var staffScope = await scopes.ReadAsync(actorUserId, cancellationToken);
        var tenantId = scope == ConfigurationScope.Branch ? await branches.FindTenantOfActiveBranchAsync(RequireScopeId(scopeId), cancellationToken) ?? throw ProfileErrors.ConfigurationRejected("The branch does not exist or is not active.") : scopeId;
        var isAllowed = scope switch
        {
            ConfigurationScope.Platform => staffScope.IsPlatformWide,
            ConfigurationScope.Tenant => staffScope.CoversTenant(RequireScopeId(scopeId)),
            _ => staffScope.CoversBranch(tenantId!.Value, scopeId),
        };
        return isAllowed ? tenantId : throw ProfileErrors.Forbidden();
    }

    private static Guid RequireScopeId(Guid? scopeId) => scopeId ?? throw ProfileErrors.ConfigurationRejected("Choose the bureau or branch to configure.");
}
