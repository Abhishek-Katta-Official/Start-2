using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Values;

namespace Matrimony.Tenant.Tests;

public static class TenantTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);

    public static TenantDetails Details() =>
        new("Sri Rama Marriage Bureau Pvt Ltd", "Sri Rama Bureau", "Vijayawada", "in", "inr", "Asia/Kolkata", "en-IN", "Rama Rao", "Owner@Example.com", "+919800000000", "U12345AP");

    public static BureauTenant ProvisionedTenant() => BureauTenant.Provision(" srrb ", TenantType.Bureau, Details(), Now);

    public static BureauTenant ActiveTenant()
    {
        var tenant = ProvisionedTenant();
        tenant.Apply(TenantLifecycleAction.Activate, null, Now);
        return tenant;
    }

    public static BureauTenant SuspendedTenant()
    {
        var tenant = ActiveTenant();
        tenant.Apply(TenantLifecycleAction.Suspend, "Unpaid invoices", Now);
        return tenant;
    }

    public static TenantProvisioningJob CompletedJob(Guid tenantId)
    {
        var job = TenantProvisioningJob.Start(tenantId, "key-1", "owner@example.com", "Vijayawada main branch", Now);
        while (!job.IsFinished) job.CompleteStep(Now);
        return job;
    }

    public static TenantProvisioningJob FailedJobAfterFirstStep(string errorCode)
    {
        var job = TenantProvisioningJob.Start(Guid.NewGuid(), "key", "owner@example.com", "Main", Now);
        job.CompleteStep(Now);
        job.Fail(errorCode);
        return job;
    }

    public static TenantInvitation PendingInvitation() =>
        TenantInvitation.Issue(Guid.NewGuid(), "owner@example.com", TenantInvitation.OwnerRoleCode, "HASH", null, Now);
}
