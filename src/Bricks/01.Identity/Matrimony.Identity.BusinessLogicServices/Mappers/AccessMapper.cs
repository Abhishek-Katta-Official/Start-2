using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.Identity.Models.ValueObjects;

namespace Matrimony.Identity.BusinessLogicServices.Mappers;

public static class AccessMapper
{
    public static RoleResponse MapToResponse(this AccessRole role, IEnumerable<string> permissionCodes) =>
        new(role.Id, role.Code, role.Name, role.Description, role.ScopeType.ToString(), role.IsSystemRole, role.IsActive, permissionCodes.Order().ToList());

    public static PermissionResponse MapToResponse(this AccessPermission permission) =>
        new(permission.Id, permission.Code, permission.Name, permission.ModuleCode, permission.Resource, permission.Action, permission.Description, permission.IsHighPrivilege, permission.IsActive);

    public static RoleAssignmentResponse MapToResponse(this UserRoleAssignment assignment, AccessRole? role, DateTimeOffset now) =>
        new(assignment.Id, role?.Code ?? "?", role?.Name ?? "Unknown role", assignment.ScopeType.ToString(), assignment.TenantId, assignment.BranchId, assignment.AssignedOn, assignment.ExpiresOn, assignment.IsActive, assignment.IsEffective(now));

    public static PermissionOverrideResponse MapToResponse(this UserPermissionOverride item, string permissionCode) =>
        new(item.Id, permissionCode, item.Effect.ToString(), item.ScopeType.ToString(), item.TenantId, item.BranchId, item.Reason, item.AssignedOn, item.ExpiresOn, item.IsActive);

    public static TenantAccessResponse MapToResponse(this UserTenantAccess access) =>
        new(access.Id, access.TenantId, access.BranchId, access.AccessType.ToString(), access.Status.ToString(), access.IsDefault, access.GrantedOn, access.ExpiresOn);

    public static LoginAttemptResponse MapToResponse(this LoginAttempt attempt) =>
        new(attempt.AttemptedOn, attempt.Method, attempt.IsSuccessful, attempt.FailureReason, attempt.IpAddress);

    public static EffectivePermissionsResponse MapToResponse(this EffectiveAccess access) =>
        new(access.PermissionCodes.Order().ToList(), access.Grants.Select(grant => new EffectiveGrantResponse(grant.PermissionCode, grant.Source, grant.ScopeType, grant.TenantId, grant.BranchId)).ToList(), access.DeniedCodes.Order().ToList());
}
