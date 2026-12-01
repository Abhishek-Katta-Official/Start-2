using System.Security.Claims;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Identity.Api.Endpoints;

public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/identity").WithTags("Identity");
        group.MapSignInEndpoints();
        group.MapAccountEndpoints();
        group.MapUserAdministrationEndpoints();
        return endpoints;
    }

    private static void MapSignInEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/otp/request", (RequestOtpRequest request, IOtpSignInService service, CancellationToken cancellationToken) =>
            service.RequestAsync(request, cancellationToken).ToOkAsync());
        group.MapPost("/otp/verify", (VerifyOtpRequest request, IOtpSignInService service, CancellationToken cancellationToken) =>
            service.VerifyAsync(request, cancellationToken).ToOkAsync());
        group.MapGet("/me", (ClaimsPrincipal user, IUserAccountService service, CancellationToken cancellationToken) =>
            service.FindCurrentAsync(user.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync())
            .RequireAuthorization(AuthorizationPolicies.SignedIn);
    }

    private static void MapAccountEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", (IUserAccountService service, CancellationToken cancellationToken) =>
            service.ListAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/{id:guid}", (Guid id, IUserAccountService service, CancellationToken cancellationToken) =>
            service.FindAsync(id, cancellationToken).ToOkOrNotFoundAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapPost("/users", (RegisterUserRequest request, IUserAccountService service, CancellationToken cancellationToken) =>
            service.RegisterAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/statistics", (IUserAccountService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync());
    }
}
