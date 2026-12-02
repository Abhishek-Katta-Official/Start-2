using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberMergeLinkMover(IMemberUserRepository links, IMemberAccessGrantRepository grants)
{
    public async Task<int> MoveLinksAsync(Guid sourceId, Guid targetId, ChangeContext context, CancellationToken cancellationToken)
    {
        var targetUsers = (await links.ListByMemberAsync(targetId, cancellationToken)).Where(link => link.IsActive).Select(link => link.IdentityUserId).ToHashSet();
        var sourceLinks = (await links.ListByMemberAsync(sourceId, cancellationToken)).Where(link => link.Status != MemberUserStatus.Revoked).ToList();
        var movable = sourceLinks.Where(link => link.IsActive && !targetUsers.Contains(link.IdentityUserId)).ToList();
        sourceLinks.Except(movable).ToList().ForEach(link => link.Revoke("Merged into another member", context));
        movable.ForEach(link => MoveLink(link, targetId));
        return movable.Count;
    }

    public async Task<int> MoveGrantsAsync(Guid sourceId, Guid targetId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var movable = (await grants.ListByMemberAsync(sourceId, cancellationToken)).Where(grant => grant.IsEffective(now)).ToList();
        movable.ForEach(grant => grant.MoveTo(targetId));
        return movable.Count;
    }

    private static void MoveLink(MemberUser link, Guid targetId)
    {
        link.ReleasePrimary();
        link.MoveTo(targetId);
    }
}
