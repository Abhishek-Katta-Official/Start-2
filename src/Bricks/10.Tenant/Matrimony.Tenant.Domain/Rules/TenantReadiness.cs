using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.Domain.Rules;

public static class TenantReadiness
{
    public const string DetailsIncomplete = "details.incomplete";

    public const string ProvisioningIncomplete = "provisioning.incomplete";

    public const string OwnerMissing = "owner.missing";

    public static IReadOnlyList<string> FindMissing(BureauTenant tenant, TenantProvisioningJob? job, bool hasOwner) =>
        new (bool IsMet, string Check)[]
        {
            (TenantDetailsRules.FindProblems(tenant.ReadDetails()).Count == 0, DetailsIncomplete),
            (job is null || job.Status == ProvisioningJobStatus.Completed, ProvisioningIncomplete),
            (hasOwner, OwnerMissing),
        }.Where(check => !check.IsMet).Select(check => check.Check).ToList();

    public static void EnsureReady(BureauTenant tenant, TenantProvisioningJob? job, bool hasOwner)
    {
        if (FindMissing(tenant, job, hasOwner) is { Count: > 0 } missing) throw TenantErrors.NotReady(missing);
    }
}
