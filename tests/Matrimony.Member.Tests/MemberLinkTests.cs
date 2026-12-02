using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;
using static Matrimony.Member.Tests.MemberTestData;

namespace Matrimony.Member.Tests;

public sealed class MemberLinkTests
{
    private static readonly Guid MemberId = Guid.NewGuid();

    private static MemberUser Primary(Guid userId) => MemberUser.Link(MemberId, userId, ManagerRelationship.Parent, new ManagerFlags(true, true, true, true), null, Context());

    [Fact]
    public void RevokingTheOnlyPrimaryManagerIsRejected()
    {
        var primary = Primary(Parent);
        Assert.Equal("member.last_primary_manager", Assert.Throws<BusinessRuleException>(() => MemberLinkRules.EnsurePrimaryRemains([primary], primary, false)).Code);
    }

    [Fact]
    public void AnotherPrimaryLetsTheFirstStepDown()
    {
        var first = Primary(Parent);
        var second = Primary(Staff);
        MemberLinkRules.EnsurePrimaryRemains([first, second], first, false);
        Assert.True(second.IsPrimary);
    }

    [Fact]
    public void MakingSomeonePrimaryReleasesTheOthers()
    {
        var first = Primary(Parent);
        var second = Primary(Staff);
        MemberLinkRules.ReleaseOtherPrimaries([first, second], second.Id);
        Assert.Equal((false, true), (first.IsPrimary, second.IsPrimary));
    }

    [Fact]
    public void LinkingTheSamePersonTwiceIsRejected() =>
        Assert.Equal("member.user_already_linked", Assert.Throws<BusinessRuleException>(() => MemberLinkRules.EnsureNotLinked([Primary(Parent)], Parent)).Code);

    [Fact]
    public void InvitationsActivateWhenAccepted()
    {
        var invitation = MemberUser.Invite(MemberId, ManagerRelationship.Self, new ManagerFlags(false, false, false, true), "HASH", Context());
        invitation.Accept(MemberTestData.MemberKeyUser, Now.AddDays(1));
        Assert.Equal((MemberUserStatus.Active, MemberTestData.MemberKeyUser, (string?)null), (invitation.Status, invitation.IdentityUserId!.Value, invitation.InvitationCodeHash));
    }

    [Fact]
    public void ExpiredInvitationsAreRejected()
    {
        var invitation = MemberUser.Invite(MemberId, ManagerRelationship.Parent, new ManagerFlags(false, true, false, true), "HASH", Context());
        Assert.Equal("member.invitation_invalid", Assert.Throws<BusinessRuleException>(() => invitation.Accept(Parent, Now.AddDays(15))).Code);
    }

    [Fact]
    public void RevokedLinksStayInHistory()
    {
        var link = Primary(Parent);
        link.Revoke("Moved abroad", Context());
        Assert.Equal((MemberUserStatus.Revoked, "Moved abroad", Now), (link.Status, link.RevocationReason, link.RevokedOn!.Value));
    }
}
