using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel.Members;
using static Matrimony.Member.Tests.MemberTestData;

namespace Matrimony.Member.Tests;

public sealed class MemberAccessTests
{
    private static MemberAccess Manager(params MemberAccessScope[] scopes) => new(false, new HashSet<string>(), scopes, true, false);

    private static MemberAccess StaffWith(params string[] permissions) => new(true, permissions.ToHashSet(), [], false, false);

    [Fact]
    public void ParentWithoutProfileAccessCannotEditTheProfile()
    {
        var link = MemberUser.Link(Guid.NewGuid(), Parent, ManagerRelationship.Parent, new ManagerFlags(true, true, false, true), null, Context(Parent));
        Assert.False(Manager([.. link.ImpliedScopes()]).HoldsScope(AccessScopeRules.ForArea(MemberAccessArea.Profile)));
    }

    [Fact]
    public void ParentWithProfileAccessCanEditTheProfile()
    {
        var link = MemberUser.Link(Guid.NewGuid(), Parent, ManagerRelationship.Parent, new ManagerFlags(true, false, true, true), null, Context(Parent));
        Assert.True(Manager([.. link.ImpliedScopes()]).HoldsScope(MemberAccessScope.Profile));
    }

    [Fact]
    public void RevokedLinksGrantNothing()
    {
        var link = MemberUser.Link(Guid.NewGuid(), Parent, ManagerRelationship.Parent, new ManagerFlags(false, true, true, true), null, Context(Parent));
        link.Revoke("No longer helping", Context());
        Assert.Empty(link.ImpliedScopes());
    }

    [Fact]
    public void SelfLinksAlwaysHaveFullManagement()
    {
        var link = MemberUser.Link(Guid.NewGuid(), MemberTestData.MemberKeyUser, ManagerRelationship.Self, new ManagerFlags(true, false, false, false), null, Context(MemberTestData.MemberKeyUser));
        Assert.Equal([MemberAccessScope.FullManagement], link.ImpliedScopes());
    }

    [Fact]
    public void ManagersCannotSuspendOrLiftSuspensions()
    {
        var manager = Manager(MemberAccessScope.FullManagement);
        Assert.Equal((false, false, true), (manager.Allows(MemberOperation.Suspend), manager.Allows(MemberOperationPolicy.ForLifecycle(LifecycleAction.Reactivate, MemberAccountStatus.Suspended)), manager.Allows(MemberOperationPolicy.ForLifecycle(LifecycleAction.Reactivate, MemberAccountStatus.Inactive))));
    }

    [Fact]
    public void StaffNeedTheMatchingPermission()
    {
        var staff = StaffWith(MemberPermissions.View, MemberPermissions.Suspend);
        Assert.Equal((true, true, false), (staff.Allows(MemberOperation.View), staff.Allows(MemberOperation.Suspend), staff.Allows(MemberOperation.Merge)));
    }

    [Fact]
    public void StaffOutsideTheTenantGetNothing() =>
        Assert.False(new MemberAccess(false, new HashSet<string> { MemberPermissions.View }, [], false, false).Allows(MemberOperation.View));

    [Fact]
    public void ExpiredGrantsNoLongerAuthorize()
    {
        var grant = MemberAccessGrant.Grant(Guid.NewGuid(), Parent, MemberAccessScope.Profile, Now.AddDays(1), "Help this week", Context());
        Assert.Equal((true, false), (grant.Covers(MemberAccessScope.Profile, Now), grant.Covers(MemberAccessScope.Profile, Now.AddDays(2))));
    }

    [Fact]
    public void RevokedGrantsNoLongerAuthorize()
    {
        var grant = MemberAccessGrant.Grant(Guid.NewGuid(), Parent, MemberAccessScope.FullManagement, null, null, Context());
        grant.Revoke(Context());
        Assert.False(grant.Covers(MemberAccessScope.Membership, Now));
    }

    [Fact]
    public void FullManagementCoversEveryScope() =>
        Assert.All(Enum.GetValues<MemberAccessScope>(), scope => Assert.True(AccessScopeRules.Covers(MemberAccessScope.FullManagement, scope)));
}
