using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Values;

namespace Matrimony.Tenant.Tests;

public static class TenantLifecycleTestsHelper
{
    public static StatusChange ApplyToActive(TenantLifecycleAction action, string? reason) =>
        TenantTestData.ActiveTenant().Apply(action, reason, TenantTestData.Now);
}
