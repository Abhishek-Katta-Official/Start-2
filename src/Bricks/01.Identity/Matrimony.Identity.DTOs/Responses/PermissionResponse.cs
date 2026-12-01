namespace Matrimony.Identity.DTOs.Responses;

public sealed record PermissionResponse(Guid Id, string Code, string Name, string ModuleCode, string Resource, string Action, string? Description, bool IsHighPrivilege, bool IsActive);
