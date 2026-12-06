using Matrimony.Identity.Domain.Rules;

namespace Matrimony.Identity.Tests;

public sealed class TenantAccessRulesTests
{
    private static readonly Guid TenantA = Guid.NewGuid();

    private static readonly Guid TenantB = Guid.NewGuid();

    [Fact]
    public void Staff_of_only_suspended_tenants_are_blocked()
    {
        Assert.True(TenantAccessRules.IsBlocked(false, [TenantA], []));
    }

    [Fact]
    public void Staff_with_one_operational_tenant_can_sign_in()
    {
        Assert.False(TenantAccessRules.IsBlocked(false, [TenantA, TenantB], [TenantB]));
    }

    [Fact]
    public void Members_and_platform_staff_are_never_blocked()
    {
        Assert.False(TenantAccessRules.IsBlocked(false, [], []));
        Assert.False(TenantAccessRules.IsBlocked(true, [TenantA], []));
    }
}
