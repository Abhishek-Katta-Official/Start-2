using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Tenancy;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.Tests;

public sealed class TenantScopeResolutionTests
{
    private static readonly Guid TenantA = Guid.Parse("0193a000-0000-7000-8000-00000000a001");

    private static readonly Guid TenantB = Guid.Parse("0193a000-0000-7000-8000-00000000b001");

    private static readonly StaffScope BranchStaffOfA = new(false, [], [Guid.NewGuid()], TenantA, null);

    [Fact]
    public void Platform_admin_gets_explicit_platform_scope()
    {
        var resolution = TenantScopeRules.Select(StaffScope.PlatformWide, isStaff: true, requestedTenantId: null);

        Assert.Equal(TenantScopeKind.Platform, resolution.Kind);
        Assert.Null(resolution.ContextTenantId);
    }

    [Fact]
    public void Member_without_tenant_gets_platform_scope()
    {
        Assert.Equal(TenantScopeKind.Platform, TenantScopeRules.Select(StaffScope.None, isStaff: false, requestedTenantId: null).Kind);
    }

    [Fact]
    public void Staff_is_scoped_to_the_default_tenant()
    {
        var resolution = TenantScopeRules.Select(BranchStaffOfA, isStaff: true, requestedTenantId: null);

        Assert.Equal(TenantScopeKind.Tenant, resolution.Kind);
        Assert.Equal(TenantA, resolution.ContextTenantId);
    }

    [Fact]
    public void Staff_without_a_tenant_never_widens_to_all_tenants()
    {
        var resolution = TenantScopeRules.Select(StaffScope.None, isStaff: true, requestedTenantId: null);

        Assert.Equal(TenantScopeKind.Denied, resolution.Kind);
        Assert.Equal(Guid.Empty, resolution.ContextTenantId);
        Assert.False(resolution.IsRefused);
    }

    [Fact]
    public void Substituting_another_tenant_id_is_refused()
    {
        var resolution = TenantScopeRules.Select(BranchStaffOfA, isStaff: true, requestedTenantId: TenantB);

        Assert.True(resolution.IsRefused);
        Assert.Equal(TenantScopeRules.ForbiddenCode, resolution.DenialCode);
        Assert.Equal(Guid.Empty, resolution.ContextTenantId);
    }

    [Fact]
    public void Selecting_an_own_tenant_or_any_tenant_as_platform_admin_is_allowed()
    {
        Assert.Equal(TenantA, TenantScopeRules.Select(BranchStaffOfA, true, TenantA).ContextTenantId);
        Assert.Equal(TenantB, TenantScopeRules.Select(StaffScope.PlatformWide, true, TenantB).ContextTenantId);
    }

    [Fact]
    public void Suspended_tenant_refuses_its_staff_but_not_platform_support()
    {
        var selected = TenantResolution.For(TenantA);

        Assert.Equal(TenantScopeRules.SuspendedCode, TenantScopeRules.ApplyStatus(selected, isOperational: false, isPlatformWide: false).DenialCode);
        Assert.Equal(selected, TenantScopeRules.ApplyStatus(selected, isOperational: false, isPlatformWide: true));
        Assert.Equal(selected, TenantScopeRules.ApplyStatus(selected, isOperational: true, isPlatformWide: false));
    }

    [Fact]
    public void Tenant_level_access_covers_only_its_own_tenants()
    {
        var tenantAdminOfA = new StaffScope(false, [TenantA], [], TenantA, null);

        Assert.True(TenantScopeRules.Covers(tenantAdminOfA, TenantA));
        Assert.False(TenantScopeRules.Covers(tenantAdminOfA, TenantB));
        Assert.True(TenantScopeRules.Covers(StaffScope.PlatformWide, TenantB));
    }
}
