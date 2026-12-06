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

public static class SubscriptionAdministrationEndpoints
{
    public static RouteGroupBuilder MapSubscriptionAdministrationEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", (IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            service.ListAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SubscriptionPermissions.AdminView));
        group.MapPost("/admin/{subscriptionId:guid}/cancel", (Guid subscriptionId, CancelSubscriptionRequest request, ClaimsPrincipal user, IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            service.CancelAsStaffAsync(user.ReadUserId(), subscriptionId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SubscriptionPermissions.AdminManage));
        group.MapGet("/statistics", (IPlanSubscriptionService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        return group;
    }
}
