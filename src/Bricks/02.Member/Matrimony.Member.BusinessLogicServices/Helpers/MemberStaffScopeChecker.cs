using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberStaffScopeChecker(IMemberTenantRepository tenants, MemberScopeResolver scopes)
{
    public async Task<bool> CoversAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(actorUserId, cancellationToken);
        if (scope.IsPlatformWide) return true;
        if (scope.TenantIds.Count == 0 && scope.BranchIds.Count == 0) return false;
        return await CoversMemberAsync(scope, memberId, cancellationToken);
    }

    private async Task<bool> CoversMemberAsync(StaffScope scope, Guid memberId, CancellationToken cancellationToken)
    {
        var memberships = (await tenants.ListByMemberAsync(memberId, cancellationToken)).Where(membership => membership.IsActive).ToList();
        var branches = (await tenants.ListBranchHistoryAsync(memberId, cancellationToken)).Where(assignment => assignment.IsCurrent).Select(assignment => assignment.BranchId).ToList();
        return memberships.Any(membership => scope.TenantIds.Contains(membership.TenantId)) || branches.Any(scope.BranchIds.Contains);
    }
}
