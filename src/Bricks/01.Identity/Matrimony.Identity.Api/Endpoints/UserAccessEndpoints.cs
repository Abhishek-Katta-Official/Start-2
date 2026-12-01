using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Identity.Api.Endpoints;

public static class UserAccessEndpoints
{
    public static void MapUserAccessEndpoints(this RouteGroupBuilder user)
    {
        user.MapGet("/effective-permissions", (Guid userId, IUserAccessService service, CancellationToken cancellationToken) => service.ReadEffectiveAsync(userId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.PermissionView));
        user.MapPost("/roles", (Guid userId, AssignRoleRequest request, ClaimsPrincipal actor, IUserAccessService service, CancellationToken cancellationToken) => service.AssignRoleAsync(userId, actor.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.RoleAssign));
        user.MapDelete("/roles/{assignmentId:guid}", (Guid userId, Guid assignmentId, ClaimsPrincipal actor, IUserAccessService service, CancellationToken cancellationToken) => service.RevokeRoleAsync(userId, assignmentId, actor.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.RoleAssign));
        user.MapPost("/permissions", (Guid userId, PermissionOverrideRequest request, ClaimsPrincipal actor, IUserAccessService service, CancellationToken cancellationToken) => service.AddOverrideAsync(userId, actor.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.PermissionAssign));
        user.MapDelete("/permissions/{overrideId:guid}", (Guid userId, Guid overrideId, ClaimsPrincipal actor, IUserAccessService service, CancellationToken cancellationToken) => service.RevokeOverrideAsync(userId, overrideId, actor.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.PermissionAssign));
        user.MapTenantAccessEndpoints();
    }

    private static void MapTenantAccessEndpoints(this RouteGroupBuilder user)
    {
        user.MapPost("/tenant-access", (Guid userId, TenantAccessRequest request, ClaimsPrincipal actor, IUserAccessService service, CancellationToken cancellationToken) => service.GrantTenantAccessAsync(userId, actor.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.TenantAccessManage));
        user.MapDelete("/tenant-access/{accessId:guid}", (Guid userId, Guid accessId, ClaimsPrincipal actor, IUserAccessService service, CancellationToken cancellationToken) => service.RevokeTenantAccessAsync(userId, accessId, actor.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.TenantAccessManage));
    }
}
