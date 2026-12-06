using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Identity.Api.Http;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Identity.Api.Endpoints;

public static class RecoveryEndpoints
{
    public static void MapRecoveryEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/password/forgot", (ForgotPasswordRequest request, IPasswordAuthenticationService service, CancellationToken cancellationToken) =>
            service.ForgotAsync(request, cancellationToken).ToOkAsync()).AllowAnonymous();
        group.MapPost("/password/reset", (ResetPasswordRequest request, IPasswordAuthenticationService service, CancellationToken cancellationToken) =>
            service.ResetAsync(request, cancellationToken).ToOkAsync()).AllowAnonymous();
        group.MapPost("/password/change", (ChangePasswordRequest request, ClaimsPrincipal user, IPasswordAuthenticationService service, CancellationToken cancellationToken) =>
            service.ChangeAsync(user.ReadUserId(), user.ReadSessionId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/logout", (ClaimsPrincipal user, HttpContext http, ISessionService service, CancellationToken cancellationToken) =>
            service.SignOutAsync(user.ReadUserId(), user.ReadSessionId(), cancellationToken).ToSignedOutResultAsync(http)).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/logout-all", (ClaimsPrincipal user, HttpContext http, ISessionService service, CancellationToken cancellationToken) =>
            service.SignOutEverywhereAsync(user.ReadUserId(), cancellationToken).ToSignedOutResultAsync(http)).RequireAuthorization(AuthorizationPolicies.SignedIn);
    }
}
