using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestPolicyAuthority(InterestStaffScope staff, IBranchDirectory branches, InterestPolicyReader policies)
{
    public async Task EnsureCanManageAsync(Guid userId, InterestPolicyScope scope, Guid? scopeId, CancellationToken cancellationToken)
    {
        var staffScope = await staff.ReadScopeAsync(userId, cancellationToken);
        var tenantId = scope == InterestPolicyScope.Branch && scopeId is { } branchId ? await branches.FindTenantOfActiveBranchAsync(branchId, cancellationToken) : scopeId;
        var isAllowed = scope switch
        {
            InterestPolicyScope.Platform => staffScope.IsPlatformWide,
            InterestPolicyScope.Tenant => tenantId is { } tenant && staffScope.CoversTenant(tenant),
            _ => tenantId is { } tenant && staffScope.CoversBranch(tenant, scopeId),
        };
        if (!isAllowed) throw InterestErrors.Forbidden();
    }

    public async Task EnsureTightensParentAsync(InterestPolicy policy, CancellationToken cancellationToken)
    {
        if (policy.Scope == InterestPolicyScope.Platform) return;
        InterestPolicyRules.EnsureOnlyTightens(await ReadParentAsync(policy.Scope, policy.ScopeId, cancellationToken), policy.Settings);
    }

    public async Task<InterestPolicySettings> ReadParentAsync(InterestPolicyScope scope, Guid? scopeId, CancellationToken cancellationToken)
    {
        var tenantId = scope == InterestPolicyScope.Branch && scopeId is { } branchId ? await branches.FindTenantOfActiveBranchAsync(branchId, cancellationToken) : null;
        return InterestPolicyRules.ParentFor(await policies.ReadLayersAsync(tenantId, null, cancellationToken), scope);
    }
}
