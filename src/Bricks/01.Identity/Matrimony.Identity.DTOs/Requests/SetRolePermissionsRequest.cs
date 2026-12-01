namespace Matrimony.Identity.DTOs.Requests;

public sealed record SetRolePermissionsRequest(IReadOnlyList<string> PermissionCodes);
