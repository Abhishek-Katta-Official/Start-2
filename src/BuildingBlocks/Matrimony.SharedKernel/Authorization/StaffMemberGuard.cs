using Matrimony.SharedKernel.Members;

namespace Matrimony.SharedKernel.Authorization;

public sealed class StaffMemberGuard(IPermissionReader permissions, IStaffScopeReader scopes, IMemberPlacementReader placements)
{
    public async Task RequireAsync(Guid staffUserId, Guid memberUserId, string permissionCode, CancellationToken cancellationToken)
    {
        var isAllowed = await permissions.HasPermissionAsync(staffUserId, permissionCode, cancellationToken) && await CoversAsync(staffUserId, memberUserId, cancellationToken);
        if (!isAllowed) throw new BusinessRuleException("staff.member_out_of_scope", "This member is not in your bureau or branch.");
    }

    public async Task<bool> CoversAsync(Guid staffUserId, Guid memberUserId, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(staffUserId, cancellationToken);
        return scope.IsPlatformWide || scope.CoversPlacement(await placements.ReadAsync(memberUserId, cancellationToken));
    }

    public async Task<IReadOnlySet<Guid>> ListCoveredAsync(Guid staffUserId, IEnumerable<Guid> memberUserIds, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(staffUserId, cancellationToken);
        var covered = new HashSet<Guid>();
        foreach (var memberUserId in memberUserIds.Distinct())
            if (scope.IsPlatformWide || scope.CoversPlacement(await placements.ReadAsync(memberUserId, cancellationToken))) covered.Add(memberUserId);
        return covered;
    }
}
