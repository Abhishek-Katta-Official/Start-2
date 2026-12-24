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
            ? (await LinkDirectAsync(guarded, userId, relationship, flags, request.Reason, context, cancellationToken), null)
            : await InviteAsync(guarded, relationship, flags, context, cancellationToken);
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

    public async Task<MemberUser> UpdateAsync(MemberAccess access, Guid actorUserId, MemberUser link, UpdateLinkRequest request, CancellationToken cancellationToken)
    {
        var existing = await links.ListByMemberAsync(link.MemberId, cancellationToken);
        var (relationship, flags) = ReadChange(request);
        EnsureCanChange(LinkActor.From(access, actorUserId, existing), link, relationship, flags);
        ApplyChange(existing, link, relationship, flags);
        return link;
    }

    private static void EnsureCanChange(LinkActor actor, MemberUser link, ManagerRelationship relationship, ManagerFlags flags)
    {
        if (link.RelationshipType != relationship) StaffAccessRules.EnsureCanName(actor.Access, relationship);
        ManagerAccessRules.EnsureCanChange(actor, link, relationship, flags);
    }

    private static (ManagerRelationship Relationship, ManagerFlags Flags) ReadChange(UpdateLinkRequest request) =>
        (EnumReader.Read<ManagerRelationship>(request.RelationshipType, "Relationship"), new ManagerFlags(request.IsPrimary, request.CanManageMembership, request.CanEditProfile, request.CanReceiveNotifications));

    private static void ApplyChange(IReadOnlyList<MemberUser> existing, MemberUser link, ManagerRelationship relationship, ManagerFlags flags)
    {
        MemberLinkRules.EnsurePrimaryRemains(existing, link, flags.IsPrimary);
        link.ChangeRelationship(relationship);
        link.ChangeFlags(flags);
        MemberLinkRules.KeepSinglePrimary(existing, link);
    }

    public async Task<MemberUser> RevokeAsync(GuardedMember guarded, MemberUser link, string? reason, ChangeContext context, CancellationToken cancellationToken)
    {
        var existing = await links.ListByMemberAsync(guarded.Member.Id, cancellationToken);
        ManagerAccessRules.EnsureCanRevoke(LinkActor.From(guarded.Access, context.ActorUserId ?? Guid.Empty, existing), link);
        MemberLinkRules.EnsurePrimaryRemains(existing, link, false);
        EndLink(guarded.Member, link, reason, context);
        return link;
    }

    private static void EndLink(MemberAccount member, MemberUser link, string? reason, ChangeContext context)
    {
        link.Revoke(reason, context);
        if (link.IdentityUserId is { } userId) member.RecordEvent(MemberEventTypes.MemberUserUnlinked, context, userId, ("reason", reason));
    }

    public (MemberUser Link, string InvitationCode) Reissue(MemberUser link, DateTimeOffset now)
    {
        var code = InvitationCodes.Generate();
        link.ReissueInvitation(InvitationCodes.Hash(code), now);
        return (link, code);
    }

    private async Task<MemberUser> LinkDirectAsync(GuardedMember guarded, Guid userId, ManagerRelationship relationship, ManagerFlags flags, string? reason, ChangeContext context, CancellationToken cancellationToken)
    {
        await EnsureRecipientAsync(guarded.Access, relationship, userId, context, cancellationToken);
        return RecordLink(guarded.Member, await EnsureLinkableAsync(guarded.Member.Id, userId, reason, cancellationToken), userId, relationship, flags, reason, context);
    }

    private MemberUser RecordLink(MemberAccount member, IReadOnlyList<MemberUser> existing, Guid userId, ManagerRelationship relationship, ManagerFlags flags, string? reason, ChangeContext context)
    {
        var link = links.Add(MemberUser.Link(member.Id, userId, relationship, flags, reason, context));
        if (flags.IsPrimary) MemberLinkRules.ReleaseOtherPrimaries(existing, link.Id);
        member.RecordEvent(MemberEventTypes.MemberUserLinked, context, userId, ("relationship", relationship.ToString()), ("isPrimary", flags.IsPrimary.ToString()));
        return link;
    }

    private async Task EnsureRecipientAsync(MemberAccess access, ManagerRelationship relationship, Guid userId, ChangeContext context, CancellationToken cancellationToken)
    {
        StaffAccessRules.EnsureCanName(access, relationship);
        StaffAccessRules.EnsureRecipient(access, context.ActorUserId, userId, await users.IsStaffAsync(userId, cancellationToken));
    }

    private async Task<IReadOnlyList<MemberUser>> EnsureLinkableAsync(Guid memberId, Guid userId, string? reason, CancellationToken cancellationToken)
    {
        ReasonText.Require(reason);
        if (!await users.ExistsAsync(userId, cancellationToken)) throw new BusinessRuleException("member.user_not_found", "The person to link has no account.");
        var existing = await links.ListByMemberAsync(memberId, cancellationToken);
        MemberLinkRules.EnsureNotLinked(existing, userId);
        return existing;
    }

    private async Task<(MemberUser Link, string? InvitationCode)> InviteAsync(GuardedMember guarded, ManagerRelationship relationship, ManagerFlags flags, ChangeContext context, CancellationToken cancellationToken)
    {
        var existing = await links.ListByMemberAsync(guarded.Member.Id, cancellationToken);
        ManagerAccessRules.EnsureCanInvite(LinkActor.From(guarded.Access, context.ActorUserId ?? Guid.Empty, existing), existing, relationship, flags);
        var code = InvitationCodes.Generate();
        return (links.Add(MemberUser.Invite(guarded.Member.Id, relationship, flags, InvitationCodes.Hash(code), context)), code);
    }
}
