namespace Matrimony.Identity.DTOs.Responses;

public sealed record RoleAssignmentResponse(Guid Id, string RoleCode, string RoleName, string ScopeType, Guid? TenantId, Guid? BranchId, DateTimeOffset AssignedOn, DateTimeOffset? ExpiresOn, bool IsActive, bool IsEffective);
