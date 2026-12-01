namespace Matrimony.Identity.DTOs.Responses;

public sealed record TenantAccessResponse(Guid Id, Guid TenantId, Guid? BranchId, string AccessType, string Status, bool IsDefault, DateTimeOffset GrantedOn, DateTimeOffset? ExpiresOn);
