using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberUser : AuditableEntity
{
    public static readonly TimeSpan InvitationLifetime = TimeSpan.FromDays(14);

    private MemberUser()
    {
    }

    public Guid MemberId { get; private set; }

    public Guid? IdentityUserId { get; private set; }

    public ManagerRelationship RelationshipType { get; private set; }

    public bool IsPrimary { get; private set; }

    public bool CanManageMembership { get; private set; }

    public bool CanEditProfile { get; private set; }

    public bool CanReceiveNotifications { get; private set; }

    public MemberUserStatus Status { get; private set; }

    public DateTimeOffset? LinkedOn { get; private set; }

    public DateTimeOffset? RevokedOn { get; private set; }

    public Guid? RevokedByUserId { get; private set; }

    public string? RevocationReason { get; private set; }

    public string? LinkReason { get; private set; }

    public Guid? CreatedByUserId { get; private set; }

    public string? InvitationCodeHash { get; private set; }

    public DateTimeOffset? InvitationSentOn { get; private set; }

    public bool IsActive => Status == MemberUserStatus.Active;

    public bool IsSelf => RelationshipType == ManagerRelationship.Self;

    public static MemberUser Link(Guid memberId, Guid identityUserId, ManagerRelationship relationship, ManagerFlags flags, string? reason, ChangeContext context)
    {
        var link = new MemberUser { MemberId = memberId, IdentityUserId = identityUserId, RelationshipType = relationship, Status = MemberUserStatus.Active, LinkedOn = context.Now, LinkReason = reason, CreatedByUserId = context.ActorUserId };
        link.ChangeFlags(flags);
        return link;
    }

    public static MemberUser Invite(Guid memberId, ManagerRelationship relationship, ManagerFlags flags, string invitationCodeHash, ChangeContext context)
    {
        var link = new MemberUser { MemberId = memberId, RelationshipType = relationship, Status = MemberUserStatus.Pending, InvitationCodeHash = invitationCodeHash, InvitationSentOn = context.Now, CreatedByUserId = context.ActorUserId };
        link.ChangeFlags(flags);
        return link;
    }

    public void ChangeFlags(ManagerFlags flags)
    {
        IsPrimary = flags.IsPrimary;
        CanManageMembership = IsSelf || flags.CanManageMembership;
        CanEditProfile = IsSelf || flags.CanEditProfile;
        CanReceiveNotifications = flags.CanReceiveNotifications;
    }

    public ManagerFlags ReadFlags() => new(IsPrimary, CanManageMembership, CanEditProfile, CanReceiveNotifications);

    public void ChangeRelationship(ManagerRelationship relationship) => RelationshipType = relationship;

    public void ReleasePrimary() => IsPrimary = false;

    public void Accept(Guid identityUserId, DateTimeOffset now)
    {
        if (Status != MemberUserStatus.Pending || InvitationSentOn + InvitationLifetime < now) throw LinkErrors.InvitationInvalid();
        (IdentityUserId, Status, LinkedOn, InvitationCodeHash) = (identityUserId, MemberUserStatus.Active, now, null);
    }

    public void ReissueInvitation(string invitationCodeHash, DateTimeOffset now)
    {
        if (Status != MemberUserStatus.Pending) throw LinkErrors.InvitationInvalid();
        (InvitationCodeHash, InvitationSentOn) = (invitationCodeHash, now);
    }

    public void Revoke(string? reason, ChangeContext context)
    {
        if (Status == MemberUserStatus.Revoked) throw LinkErrors.LinkClosed();
        (Status, RevokedOn, RevokedByUserId, RevocationReason, IsPrimary, InvitationCodeHash) = (MemberUserStatus.Revoked, context.Now, context.ActorUserId, reason, false, null);
    }

    public void MoveTo(Guid memberId) => MemberId = memberId;

    public IReadOnlyList<MemberAccessScope> ImpliedScopes() =>
        IsActive ? AccessScopeRules.FromFlags(IsSelf, CanManageMembership, CanEditProfile) : [];
}
