using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Tenancy;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Events;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.Tests;

public sealed class TenantLifecycleTests
{
    [Fact]
    public void Provision_starts_in_provisioning_with_normalized_code_and_created_event()
    {
        var tenant = TenantTestData.ProvisionedTenant();

        Assert.Equal(BureauTenantStatus.Provisioning, tenant.Status);
        Assert.Equal("SRRB", tenant.Code);
        Assert.Equal("IN", tenant.CountryCode);
        Assert.Equal(TenantEventTypes.TenantCreated, Assert.IsType<TenantDomainEvent>(Assert.Single(tenant.DomainEvents)).EventType);
    }

    [Theory]
    [InlineData(BureauTenantStatus.Provisioning, TenantLifecycleAction.Activate, BureauTenantStatus.Active)]
    [InlineData(BureauTenantStatus.Active, TenantLifecycleAction.Suspend, BureauTenantStatus.Suspended)]
    [InlineData(BureauTenantStatus.Suspended, TenantLifecycleAction.Reactivate, BureauTenantStatus.Active)]
    [InlineData(BureauTenantStatus.Active, TenantLifecycleAction.RequestClosure, BureauTenantStatus.ClosurePending)]
    [InlineData(BureauTenantStatus.ClosurePending, TenantLifecycleAction.CompleteClosure, BureauTenantStatus.Closed)]
    public void Allowed_transitions_reach_the_expected_status(BureauTenantStatus from, TenantLifecycleAction action, BureauTenantStatus expected)
    {
        Assert.Equal(expected, TenantLifecycle.Resolve(from, action, "Reason given").To);
    }

    [Theory]
    [InlineData(BureauTenantStatus.Provisioning, TenantLifecycleAction.Suspend)]
    [InlineData(BureauTenantStatus.Active, TenantLifecycleAction.Activate)]
    [InlineData(BureauTenantStatus.Active, TenantLifecycleAction.Reactivate)]
    [InlineData(BureauTenantStatus.Closed, TenantLifecycleAction.Reactivate)]
    [InlineData(BureauTenantStatus.Active, TenantLifecycleAction.CompleteClosure)]
    public void Disallowed_transitions_are_rejected(BureauTenantStatus from, TenantLifecycleAction action)
    {
        var error = Assert.Throws<BusinessRuleException>(() => TenantLifecycle.Resolve(from, action, "Reason given"));

        Assert.Equal("tenant.invalid_transition", error.Code);
    }

    [Theory]
    [InlineData(TenantLifecycleAction.Suspend)]
    [InlineData(TenantLifecycleAction.RequestClosure)]
    public void Suspension_and_closure_need_a_reason(TenantLifecycleAction action)
    {
        var error = Assert.Throws<BusinessRuleException>(() => TenantLifecycleTestsHelper.ApplyToActive(action, " "));

        Assert.Equal("tenant.reason_required", error.Code);
    }

    [Fact]
    public void Suspension_keeps_tenant_data_and_records_the_time()
    {
        var tenant = TenantTestData.SuspendedTenant();

        Assert.Equal(BureauTenantStatus.Suspended, tenant.Status);
        Assert.Equal(TenantTestData.Now, tenant.SuspendedOn);
        Assert.Equal("Sri Rama Bureau", tenant.DisplayName);
        Assert.False(tenant.IsOperational);
    }

    [Fact]
    public void Reactivation_clears_the_suspension_and_raises_reactivated()
    {
        var tenant = TenantTestData.ActiveTenant();
        tenant.Apply(TenantLifecycleAction.Suspend, "Review", TenantTestData.Now);
        tenant.ClearDomainEvents();

        tenant.Apply(TenantLifecycleAction.Reactivate, "Cleared", TenantTestData.Now);

        Assert.Null(tenant.SuspendedOn);
        Assert.Equal(TenantEventTypes.TenantReactivated, Assert.IsType<TenantDomainEvent>(Assert.Single(tenant.DomainEvents)).EventType);
    }

    [Fact]
    public void Closed_tenant_cannot_change_details()
    {
        var tenant = TenantTestData.ActiveTenant();
        tenant.Apply(TenantLifecycleAction.RequestClosure, "Bureau shut down", TenantTestData.Now);
        tenant.Apply(TenantLifecycleAction.CompleteClosure, "Export done", TenantTestData.Now);

        var error = Assert.Throws<BusinessRuleException>(() => tenant.UpdateDetails(TenantTestData.Details(), TenantTestData.Now));

        Assert.Equal("tenant.closed", error.Code);
    }

    [Fact]
    public void Available_actions_follow_the_status()
    {
        Assert.Equal([TenantLifecycleAction.Activate, TenantLifecycleAction.RequestClosure], TenantLifecycle.AvailableActions(BureauTenantStatus.Provisioning));
        Assert.Empty(TenantLifecycle.AvailableActions(BureauTenantStatus.Closed));
    }

    [Theory]
    [InlineData(TenantLifecycleAction.Activate, "TENANT.ACTIVATE")]
    [InlineData(TenantLifecycleAction.Suspend, "TENANT.SUSPEND")]
    [InlineData(TenantLifecycleAction.Reactivate, "TENANT.REACTIVATE")]
    [InlineData(TenantLifecycleAction.CompleteClosure, "TENANT.CLOSE")]
    public void Each_action_needs_its_own_permission(TenantLifecycleAction action, string permission)
    {
        Assert.Equal(permission, TenantPermissions.ForAction(action));
    }
}
