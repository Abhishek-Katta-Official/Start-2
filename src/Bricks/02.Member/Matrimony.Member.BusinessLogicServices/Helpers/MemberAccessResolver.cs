using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberAccessResolver(IMemberUserRepository links, IMemberAccessGrantRepository grants, MemberStaffScopeChecker staffScope, StaffPermissionReader permissions, MemberClock clock)
{
    public async Task<MemberAccess> ResolveAsync(Guid actorUserId, MemberAccount member, CancellationToken cancellationToken)
    {
        var actorLinks = (await links.ListActiveByUserAsync(actorUserId, cancellationToken)).Where(link => link.MemberId == member.Id).ToList();
        var actorGrants = (await grants.ListByUserAsync(actorUserId, cancellationToken)).Where(grant => grant.MemberId == member.Id && grant.IsEffective(clock.Now)).ToList();
        var isSelf = actorUserId == member.UserId || actorLinks.Any(link => link.IsSelf);
        var isStaffInScope = await staffScope.CoversAsync(actorUserId, member.Id, cancellationToken);
        var codes = isStaffInScope ? await permissions.ReadAsync(actorUserId, cancellationToken) : new HashSet<string>();
        return new MemberAccess(isStaffInScope, codes, CollectScopes(isSelf, actorLinks, actorGrants), isSelf || actorLinks.Count > 0 || actorGrants.Count > 0, isSelf);
    }

    private static IReadOnlyList<MemberAccessScope> CollectScopes(bool isSelf, IReadOnlyList<MemberUser> actorLinks, IReadOnlyList<MemberAccessGrant> actorGrants) =>
        (isSelf ? [MemberAccessScope.FullManagement] : Array.Empty<MemberAccessScope>())
            .Concat(actorLinks.SelectMany(link => link.ImpliedScopes()))
            .Concat(actorGrants.Select(grant => grant.AccessScope))
            .Distinct()
            .ToList();
}
