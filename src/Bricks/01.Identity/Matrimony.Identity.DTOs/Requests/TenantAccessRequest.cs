namespace Matrimony.Identity.DTOs.Requests;

public sealed record TenantAccessRequest(Guid TenantId, Guid? BranchId, bool IsDefault, DateTimeOffset? ExpiresOn);
