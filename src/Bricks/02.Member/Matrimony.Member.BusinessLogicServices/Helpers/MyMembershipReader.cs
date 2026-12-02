using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MyMembershipReader(IMemberAccountRepository accounts, IMemberUserRepository links, IMemberAccessGrantRepository grants, IMemberStatusHistoryRepository history, MemberAccessGuard guard, MemberDetailsReader details, MemberClock clock)
{
    public async Task<IReadOnlyList<MyMembershipResponse>> ListAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        var linkedIds = (await links.ListActiveByUserAsync(actorUserId, cancellationToken)).Select(link => link.MemberId);
        var grantedIds = (await grants.ListByUserAsync(actorUserId, cancellationToken)).Where(grant => grant.IsEffective(clock.Now)).Select(grant => grant.MemberId);
        var ownId = (await accounts.FindByUserAsync(actorUserId, cancellationToken))?.Id;
        var members = await accounts.ListByIdsAsync(linkedIds.Concat(grantedIds).Append(ownId ?? Guid.Empty).Distinct().ToList(), cancellationToken);
        var visible = members.Where(member => member.Status != MemberAccountStatus.Merged).OrderBy(member => member.RegisteredOn).ToList();
        return await ReadAllAsync(actorUserId, visible, cancellationToken);
    }

    private async Task<IReadOnlyList<MyMembershipResponse>> ReadAllAsync(Guid actorUserId, IReadOnlyList<MemberAccount> members, CancellationToken cancellationToken)
    {
        var memberships = new List<MyMembershipResponse>();
        foreach (var member in members)
        {
            memberships.Add(await ReadAsync(actorUserId, member, cancellationToken));
        }
        return memberships;
    }

    private async Task<MyMembershipResponse> ReadAsync(Guid actorUserId, MemberAccount member, CancellationToken cancellationToken)
    {
        var guarded = await guard.EnsureAsync(actorUserId, member, MemberOperation.View, cancellationToken);
        var memberLinks = await links.ListByMemberAsync(member.Id, cancellationToken);
        var actorGrants = (await grants.ListByMemberAsync(member.Id, cancellationToken)).Where(grant => grant.IdentityUserId == actorUserId);
        var recent = (await history.ListByMemberAsync(member.Id, cancellationToken)).Take(5);
        return new MyMembershipResponse(await details.ReadAsync(guarded, cancellationToken), memberLinks.FirstOrDefault(link => link.IdentityUserId == actorUserId && link.IsActive)?.MapToResponse(),
            actorGrants.MapToResponses(clock.Now), guarded.Access.Allows(MemberOperation.ViewUsers) ? memberLinks.MapToResponses() : [], recent.MapToResponses());
    }
}
