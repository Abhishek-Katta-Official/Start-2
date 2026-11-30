namespace Matrimony.Tenant.DTOs.Responses;

public sealed record BureauTenantResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
