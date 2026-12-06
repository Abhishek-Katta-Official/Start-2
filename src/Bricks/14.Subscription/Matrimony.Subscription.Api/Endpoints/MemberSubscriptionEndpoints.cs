using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.Domain.Rules;
using Matrimony.Subscription.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Subscription.Api.Endpoints;

public static class MemberSubscriptionEndpoints
{
    public static RouteGroupBuilder MapMemberSubscriptionEndpoints(this RouteGroupBuilder group)
    {
        var mine = group.MapGroup("/me").RequireAuthorization(AuthorizationPolicies.SignedIn);
        mine.MapGet("/", (ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) => service.FindMineAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        mine.MapPost("/", (SubscribeRequest request, ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) => service.SubscribeAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        mine.MapGet("/all", (ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) => service.ListMineAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        mine.MapGet("/entitlements", (ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) => service.ListMyEntitlementsAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        return group.MapMemberSubscriptionActions(mine);
    }

    private static RouteGroupBuilder MapMemberSubscriptionActions(this RouteGroupBuilder group, RouteGroupBuilder mine)
    {
        mine.MapPost("/{subscriptionId:guid}/cancel", (Guid subscriptionId, CancelSubscriptionRequest request, ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            service.CancelMineAsync(user.ReadUserId(), subscriptionId, request, cancellationToken).ToOkAsync());
        mine.MapGet("/{subscriptionId:guid}/history", (Guid subscriptionId, ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            service.ListMyHistoryAsync(user.ReadUserId(), subscriptionId, cancellationToken).ToOkAsync());
        return group;
    }
}
