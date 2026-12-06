using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.Tests;

public sealed class TenantReadinessTests
{
    [Fact]
    public void Unfinished_provisioning_and_missing_owner_block_activation()
    {
        var tenant = TenantTestData.ProvisionedTenant();
        var job = TenantProvisioningJob.Start(tenant.Id, "key", "owner@example.com", "Main", TenantTestData.Now);

        var missing = TenantReadiness.FindMissing(tenant, job, hasOwner: false);

        Assert.Equal([TenantReadiness.ProvisioningIncomplete, TenantReadiness.OwnerMissing], missing);
        Assert.Equal("tenant.not_ready", Assert.Throws<BusinessRuleException>(() => TenantReadiness.EnsureReady(tenant, job, false)).Code);
    }

    [Fact]
    public void Completed_provisioning_with_an_owner_is_ready()
    {
        var tenant = TenantTestData.ProvisionedTenant();

        Assert.Empty(TenantReadiness.FindMissing(tenant, TenantTestData.CompletedJob(tenant.Id), hasOwner: true));
    }
}
