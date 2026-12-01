namespace Matrimony.Identity.DTOs.Requests;

public sealed record PermissionOverrideRequest(string PermissionCode, string Effect, string ScopeType, Guid? TenantId, Guid? BranchId, string? Reason, DateTimeOffset? ExpiresOn);
