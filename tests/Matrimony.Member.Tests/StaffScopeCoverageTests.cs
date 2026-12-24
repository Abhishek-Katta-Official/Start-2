using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.Tests;

public sealed class StaffScopeCoverageTests
{
    private static readonly Guid Tenant = Guid.NewGuid();

    private static readonly Guid Branch = Guid.NewGuid();

    [Fact]
    public void BranchStaffCoverOnlyTheirBranch()
    {
        var scope = new StaffScope(false, [], [Branch], null, Branch);
        Assert.True(scope.CoversPlacement(new MemberPlacement(Tenant, Branch)));
        Assert.False(scope.CoversPlacement(new MemberPlacement(Tenant, Guid.NewGuid())));
    }

    [Fact]
    public void TenantStaffCoverEveryBranchOfTheirBureau()
    {
        var scope = new StaffScope(false, [Tenant], [], Tenant, null);
        Assert.True(scope.CoversPlacement(new MemberPlacement(Tenant, null)));
        Assert.False(scope.CoversPlacement(new MemberPlacement(Guid.NewGuid(), Branch)));
    }

    [Fact]
    public void UnplacedMembersBelongToThePlatformOnly()
    {
        Assert.False(new StaffScope(false, [Tenant], [Branch], Tenant, Branch).CoversPlacement(MemberPlacement.None));
        Assert.True(StaffScope.PlatformWide.CoversPlacement(MemberPlacement.None));
    }
}
