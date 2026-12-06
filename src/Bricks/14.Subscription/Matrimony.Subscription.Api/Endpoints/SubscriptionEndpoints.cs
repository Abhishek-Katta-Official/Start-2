using System.Security.Claims;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.DTOs.Requests;
using Matrimony.Endpoints;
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
        group.MapMemberEndpoints();
        group.MapCatalogueEndpoints();
        return endpoints;
    }

    private static void MapMemberEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/me", (ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            service.FindMineAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/me", (SubscribeRequest request, ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            service.SubscribeAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
    }

    private static void MapCatalogueEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/plans", (IPlanSubscriptionService service, CancellationToken cancellationToken) => service.ListPlansAsync(cancellationToken).ToOkAsync()).AllowAnonymous();
        group.MapGet("/", (IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            service.ListAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/statistics", (IPlanSubscriptionService service, CancellationToken cancellationToken) => service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
    }
}
