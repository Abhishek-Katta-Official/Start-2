namespace Matrimony.Tenant.DTOs.Responses;

public sealed record BureauTenantResponse(
    Guid Id,
    string Name,
    string Code,
    string City,
    string TenantType,
    string Status,
    DateTimeOffset CreatedOn);
