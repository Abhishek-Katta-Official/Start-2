namespace Matrimony.Identity.DTOs.Requests;

public sealed record AssignRoleRequest(string RoleCode, Guid? TenantId, Guid? BranchId, DateTimeOffset? ExpiresOn);
