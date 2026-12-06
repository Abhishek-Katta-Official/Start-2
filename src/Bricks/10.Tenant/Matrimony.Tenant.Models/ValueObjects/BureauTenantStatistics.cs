namespace Matrimony.Tenant.Models.ValueObjects;

public sealed record BureauTenantStatistics(int TotalCount, int ActiveCount, int ProvisioningCount, int SuspendedCount, int ClosedCount);
