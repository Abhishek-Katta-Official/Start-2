using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Infrastructure.Persistence;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Member.Infrastructure.Repositories.Querying;

public static class MemberScopeQueryExtensions
{
    public static IQueryable<MemberAccount> WithinScope(this IQueryable<MemberAccount> members, MemberDbContext context, StaffScope scope)
    {
        var tenantIds = scope.TenantIds.ToList();
        var branchIds = scope.BranchIds.ToList();
        return scope.IsPlatformWide
            ? members
            : members.Where(member =>
                context.MemberTenants.Any(membership => membership.MemberId == member.Id && membership.MembershipStatus == TenantMembershipStatus.Active && tenantIds.Contains(membership.TenantId))
                || context.MemberBranchHistory.Any(assignment => assignment.MemberId == member.Id && assignment.UnassignedOn == null && branchIds.Contains(assignment.BranchId)));
    }
}
