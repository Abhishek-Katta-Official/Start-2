namespace Matrimony.Identity.DTOs.Requests;

public sealed record SaveRoleRequest(string Code, string Name, string? Description, string ScopeType, bool IsActive);
