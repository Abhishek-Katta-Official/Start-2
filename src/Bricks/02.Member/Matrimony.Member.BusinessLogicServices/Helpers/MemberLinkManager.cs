using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberLinkManager(IMemberUserRepository links, IUserDirectory users)
{
    public async Task<(MemberUser Link, string? InvitationCode)> LinkAsync(GuardedMember guarded, LinkUserRequest request, ChangeContext context, CancellationToken cancellationToken)
    {
        var relationship = EnumReader.Read<ManagerRelationship>(request.RelationshipType, "Relationship");
        var flags = new ManagerFlags(request.IsPrimary, request.CanManageMembership, request.CanEditProfile, request.CanReceiveNotifications);
        return request.IdentityUserId is { } userId && guarded.Access.IsStaffInScope
            ? (await LinkDirectAsync(guarded.Member, userId, relationship, flags, request.Reason, context, cancellationToken), null)
            : Invite(guarded.Member.Id, relationship, flags, context);
    }

    public async Task<MemberUser> AcceptAsync(Guid actorUserId, string code, ChangeContext context, CancellationToken cancellationToken)
    {
        var link = await links.FindPendingByInvitationAsync(InvitationCodes.Hash(code), cancellationToken) ?? throw LinkErrors.InvitationInvalid();
        var existing = await links.ListByMemberAsync(link.MemberId, cancellationToken);
        MemberLinkRules.EnsureNotLinked(existing, actorUserId);
        link.Accept(actorUserId, context.Now);
        MemberLinkRules.KeepSinglePrimary(existing, link);
        return link;
    }

    public async Task<MemberUser> UpdateAsync(MemberUser link, UpdateLinkRequest request, CancellationToken cancellationToken)
    {
        var existing = await links.ListByMemberAsync(link.MemberId, cancellationToken);
        MemberLinkRules.EnsurePrimaryRemains(existing, link, request.IsPrimary);
        link.ChangeRelationship(EnumReader.Read<ManagerRelationship>(request.RelationshipType, "Relationship"));
        link.ChangeFlags(new ManagerFlags(request.IsPrimary, request.CanManageMembership, request.CanEditProfile, request.CanReceiveNotifications));
        MemberLinkRules.KeepSinglePrimary(existing, link);
        return link;
    }

    public async Task<MemberUser> RevokeAsync(MemberAccount member, MemberUser link, string? reason, ChangeContext context, CancellationToken cancellationToken)
    {
        MemberLinkRules.EnsurePrimaryRemains(await links.ListByMemberAsync(member.Id, cancellationToken), link, false);
        link.Revoke(reason, context);
        if (link.IdentityUserId is { } userId) member.RecordEvent(MemberEventTypes.MemberUserUnlinked, context, userId, ("reason", reason));
        return link;
    }

    public (MemberUser Link, string InvitationCode) Reissue(MemberUser link, DateTimeOffset now)
    {
        var code = InvitationCodes.Generate();
        link.ReissueInvitation(InvitationCodes.Hash(code), now);
        return (link, code);
    }

    private async Task<MemberUser> LinkDirectAsync(MemberAccount member, Guid userId, ManagerRelationship relationship, ManagerFlags flags, string? reason, ChangeContext context, CancellationToken cancellationToken)
    {
        var existing = await EnsureLinkableAsync(member.Id, userId, reason, cancellationToken);
        var link = links.Add(MemberUser.Link(member.Id, userId, relationship, flags, reason, context));
        if (flags.IsPrimary) MemberLinkRules.ReleaseOtherPrimaries(existing, link.Id);
        member.RecordEvent(MemberEventTypes.MemberUserLinked, context, userId, ("relationship", relationship.ToString()), ("isPrimary", flags.IsPrimary.ToString()));
        return link;
    }

    private async Task<IReadOnlyList<MemberUser>> EnsureLinkableAsync(Guid memberId, Guid userId, string? reason, CancellationToken cancellationToken)
    {
        ReasonText.Require(reason);
        if (!await users.ExistsAsync(userId, cancellationToken)) throw new BusinessRuleException("member.user_not_found", "The person to link has no account.");
        var existing = await links.ListByMemberAsync(memberId, cancellationToken);
        MemberLinkRules.EnsureNotLinked(existing, userId);
        return existing;
    }

    private (MemberUser Link, string? InvitationCode) Invite(Guid memberId, ManagerRelationship relationship, ManagerFlags flags, ChangeContext context)
    {
        var code = InvitationCodes.Generate();
        return (links.Add(MemberUser.Invite(memberId, relationship, flags, InvitationCodes.Hash(code), context)), code);
    }
}
