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

public static class RoleEndpoints
{
    public static void MapRoleEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/roles", (IRoleService service, CancellationToken cancellationToken) => service.ListAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.RoleView));
        group.MapGet("/permissions", (IRoleService service, CancellationToken cancellationToken) => service.ListPermissionsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.PermissionView));
        group.MapPost("/roles", (SaveRoleRequest request, IRoleService service, CancellationToken cancellationToken) => service.CreateAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.RoleCreate));
        group.MapPut("/roles/{roleId:guid}", (Guid roleId, SaveRoleRequest request, IRoleService service, CancellationToken cancellationToken) => service.UpdateAsync(roleId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.RoleUpdate));
        group.MapPut("/roles/{roleId:guid}/permissions", (Guid roleId, SetRolePermissionsRequest request, ClaimsPrincipal actor, IRoleService service, CancellationToken cancellationToken) => service.SetPermissionsAsync(roleId, actor.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.RoleUpdate));
    }
}
