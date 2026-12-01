namespace Matrimony.Identity.DTOs.Responses;

public sealed record PermissionOverrideResponse(Guid Id, string PermissionCode, string Effect, string ScopeType, Guid? TenantId, Guid? BranchId, string Reason, DateTimeOffset AssignedOn, DateTimeOffset? ExpiresOn, bool IsActive);
