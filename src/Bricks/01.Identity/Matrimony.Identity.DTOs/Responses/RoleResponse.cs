namespace Matrimony.Identity.DTOs.Responses;

public sealed record RoleResponse(Guid Id, string Code, string Name, string? Description, string ScopeType, bool IsSystemRole, bool IsActive, IReadOnlyList<string> PermissionCodes);
