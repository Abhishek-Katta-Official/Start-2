namespace Matrimony.Tenant.DTOs.Responses;

public sealed record BureauTenantStatisticsResponse(int TotalCount, int ActiveCount, int ProvisioningCount, int SuspendedCount, int ClosedCount);
