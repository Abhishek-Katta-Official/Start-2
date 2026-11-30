using System.Security.Claims;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Subscription.Api.Endpoints;

public static class SubscriptionEndpoints
{
    public static IEndpointRouteBuilder MapSubscriptionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/subscriptions").WithTags("Subscription");

        group.MapGet("/plans", async (IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListPlansAsync(cancellationToken)));

        group.MapGet("/me", async (ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.FindMineAsync(user.ReadUserId(), cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.SignedIn);

        group.MapPost("/me", async (SubscribeRequest request, ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.SubscribeAsync(user.ReadUserId(), request, cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.SignedIn);

        group.MapGet("/", async (IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAsync(cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/statistics", async (IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken)));

        return endpoints;
    }
}
