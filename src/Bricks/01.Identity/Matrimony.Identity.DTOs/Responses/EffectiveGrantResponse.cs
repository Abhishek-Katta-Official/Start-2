namespace Matrimony.Identity.DTOs.Responses;

public sealed record EffectiveGrantResponse(string PermissionCode, string Source, string ScopeType, Guid? TenantId, Guid? BranchId);
