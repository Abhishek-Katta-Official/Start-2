using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Identity.Api.Endpoints;

public static class UserAdministrationEndpoints
{
    public static void MapUserAdministrationEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", (IUserAccountService service, CancellationToken cancellationToken) => service.ListAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/statistics", (IUserAccountService service, CancellationToken cancellationToken) => service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/users", ([AsParameters] UserSearchRequest request, IUserAdministrationService service, CancellationToken cancellationToken) => service.SearchAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.UserView));
        group.MapPost("/users", (RegisterUserRequest request, IUserAccountService service, CancellationToken cancellationToken) => service.RegisterAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.RECORD.REGISTER"));
        group.MapGet("/users/{userId:guid}", (Guid userId, IUserAdministrationService service, CancellationToken cancellationToken) => service.FindAsync(userId, cancellationToken).ToOkOrNotFoundAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.UserView));
        group.MapUserActionEndpoints();
    }

    private static void MapUserActionEndpoints(this RouteGroupBuilder group)
    {
        var user = group.MapGroup("/users/{userId:guid}");
        user.MapPost("/suspend", (Guid userId, AccountActionRequest request, ClaimsPrincipal actor, IUserAdministrationService service, CancellationToken cancellationToken) => service.ApplyAsync(userId, actor.ReadUserId(), AccountAction.Suspend, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.UserSuspend));
        user.MapPost("/reactivate", (Guid userId, AccountActionRequest request, ClaimsPrincipal actor, IUserAdministrationService service, CancellationToken cancellationToken) => service.ApplyAsync(userId, actor.ReadUserId(), AccountAction.Reactivate, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.UserReactivate));
        user.MapPost("/unlock", (Guid userId, AccountActionRequest request, ClaimsPrincipal actor, IUserAdministrationService service, CancellationToken cancellationToken) => service.ApplyAsync(userId, actor.ReadUserId(), AccountAction.Unlock, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.UserUnlock));
        user.MapPost("/deactivate", (Guid userId, AccountActionRequest request, ClaimsPrincipal actor, IUserAdministrationService service, CancellationToken cancellationToken) => service.ApplyAsync(userId, actor.ReadUserId(), AccountAction.Deactivate, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.UserDeactivate));
        user.MapUserSessionEndpoints();
    }

    private static void MapUserSessionEndpoints(this RouteGroupBuilder user)
    {
        user.MapDelete("/sessions/{sessionId:guid}", (Guid userId, Guid sessionId, IUserAdministrationService service, CancellationToken cancellationToken) => service.RevokeSessionAsync(userId, sessionId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.SessionRevokeAny));
        user.MapDelete("/sessions", (Guid userId, IUserAdministrationService service, CancellationToken cancellationToken) => service.RevokeAllSessionsAsync(userId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PermissionCodes.SessionRevokeAny));
        user.MapUserAccessEndpoints();
    }
}
