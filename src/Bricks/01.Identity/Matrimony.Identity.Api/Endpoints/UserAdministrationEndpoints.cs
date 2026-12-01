using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Identity.Api.Endpoints;

public static class UserAdministrationEndpoints
{
    public static void MapUserAdministrationEndpoints(this RouteGroupBuilder group)
    {
        var user = group.MapGroup("/users/{userId:guid}").RequireAuthorization(AuthorizationPolicies.PlatformAdmin);
        user.MapPut("/role", (Guid userId, ChangeUserRoleRequest request, ClaimsPrincipal principal, IUserAdministrationService service, CancellationToken cancellationToken) =>
            service.ChangeRoleAsync(userId, principal.ReadUserId(), request, cancellationToken).ToOkAsync());
        user.MapPut("/status", (Guid userId, ChangeUserStatusRequest request, ClaimsPrincipal principal, IUserAdministrationService service, CancellationToken cancellationToken) =>
            service.ChangeStatusAsync(userId, principal.ReadUserId(), request, cancellationToken).ToOkAsync());
    }
}
