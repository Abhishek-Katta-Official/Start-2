namespace Matrimony.Identity.Models.ValueObjects;

public sealed record EffectiveGrant(string PermissionCode, string Source, string ScopeType, Guid? TenantId, Guid? BranchId);
