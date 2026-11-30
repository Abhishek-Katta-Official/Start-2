using System.Security.Claims;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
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

        group.MapPost("/otp/request", async (RequestOtpRequest request, IOtpSignInService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.RequestAsync(request, cancellationToken)));

        group.MapPost("/otp/verify", async (VerifyOtpRequest request, IOtpSignInService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.VerifyAsync(request, cancellationToken)));

        group.MapGet("/me", async (ClaimsPrincipal user, IUserAccountService service, CancellationToken cancellationToken) =>
            await service.FindCurrentAsync(user.ReadUserId(), cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound())
            .RequireAuthorization(AuthorizationPolicies.SignedIn);

        group.MapGet("/", async (IUserAccountService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAsync(cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/{id:guid}", async (Guid id, IUserAccountService service, CancellationToken cancellationToken) =>
            await service.FindAsync(id, cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound())
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/statistics", async (IUserAccountService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken)));

        return endpoints;
    }
}
