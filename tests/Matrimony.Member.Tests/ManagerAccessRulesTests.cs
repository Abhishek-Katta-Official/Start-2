using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;
using static Matrimony.Member.Tests.MemberTestData;

namespace Matrimony.Member.Tests;

public sealed class ManagerAccessRulesTests
{
    private static readonly Guid MemberId = Guid.NewGuid();

    private static readonly ManagerFlags Reader = new(false, false, false, true);

    private static LinkActor Manager(bool isPrimary, params MemberAccessScope[] scopes) => new(new MemberAccess(false, new HashSet<string>(), scopes, true, false), isPrimary);

    private static MemberUser LinkOf(ManagerRelationship relationship, ManagerFlags flags) => MemberUser.Link(MemberId, Parent, relationship, flags, null, Context());

    private static string CodeOf(Action change) => Assert.Throws<BusinessRuleException>(change).Code;

    [Fact]
    public void AMembershipManagerCannotGiveProfileAccess() =>
        Assert.Equal("member.grant_beyond_access", CodeOf(() => ManagerAccessRules.EnsureCanChange(Manager(true, MemberAccessScope.Membership), LinkOf(ManagerRelationship.Parent, Reader), ManagerRelationship.Parent, Reader with { CanEditProfile = true })));

    [Fact]
    public void AMembershipManagerCannotInviteSomeoneWithProfileAccess() =>
        Assert.Equal("member.grant_beyond_access", CodeOf(() => ManagerAccessRules.EnsureCanInvite(Manager(true, MemberAccessScope.Membership), [], ManagerRelationship.Parent, Reader with { CanEditProfile = true })));

    [Fact]
    public void ASecondManagerCannotMakeThemselvesPrimary() =>
        Assert.Equal("member.grant_beyond_access", CodeOf(() => ManagerAccessRules.EnsureCanChange(Manager(false, MemberAccessScope.Membership), LinkOf(ManagerRelationship.Parent, Reader), ManagerRelationship.Parent, Reader with { IsPrimary = true })));

    [Fact]
    public void AManagerCannotTurnTheirLinkIntoTheMembersOwn() =>
        Assert.Equal("member.own_link_protected", CodeOf(() => ManagerAccessRules.EnsureCanChange(Manager(true, MemberAccessScope.Membership), LinkOf(ManagerRelationship.Parent, Reader), ManagerRelationship.Self, Reader)));

    [Fact]
    public void AManagerCannotRemoveTheMembersOwnLink() =>
        Assert.Equal("member.own_link_protected", CodeOf(() => ManagerAccessRules.EnsureCanRevoke(Manager(true, MemberAccessScope.Membership), LinkOf(ManagerRelationship.Self, Reader))));

    [Fact]
    public void AnExistingFlagMayStayWhenAnotherOneChanges() =>
        ManagerAccessRules.EnsureCanChange(Manager(true, MemberAccessScope.Membership), LinkOf(ManagerRelationship.Parent, Reader with { CanEditProfile = true }), ManagerRelationship.Parent, new ManagerFlags(false, true, true, true));

    [Fact]
    public void ThePrimaryManagerMayInviteTheMemberOnce()
    {
        ManagerAccessRules.EnsureCanInvite(Manager(true, MemberAccessScope.Membership), [], ManagerRelationship.Self, Reader);
        Assert.Equal("member.own_link_protected", CodeOf(() => ManagerAccessRules.EnsureCanInvite(Manager(true, MemberAccessScope.Membership), [LinkOf(ManagerRelationship.Self, Reader)], ManagerRelationship.Self, Reader)));
    }

    [Fact]
    public void TheMemberMayGiveAnyAccess() =>
        ManagerAccessRules.EnsureCanChange(Manager(false, MemberAccessScope.FullManagement), LinkOf(ManagerRelationship.Parent, Reader), ManagerRelationship.Parent, new ManagerFlags(true, true, true, true));
}
