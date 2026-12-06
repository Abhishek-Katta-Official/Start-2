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

public static class PlanCatalogueEndpoints
{
    public static RouteGroupBuilder MapPlanCatalogueEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/plans", (IPlanCatalogueService service, CancellationToken cancellationToken) => service.ListPublishedAsync(cancellationToken).ToOkAsync()).AllowAnonymous();
        group.MapGet("/admin/plans/{code}/versions", (string code, IPlanCatalogueService service, CancellationToken cancellationToken) =>
            service.ListVersionsAsync(code, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SubscriptionPermissions.PlanManage));
        group.MapPost("/admin/plans", (PlanDraftRequest request, IPlanCatalogueService service, CancellationToken cancellationToken) =>
            service.CreateDraftAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SubscriptionPermissions.PlanManage));
        group.MapPut("/admin/plans/{planVersionId:guid}/draft", (Guid planVersionId, PlanDraftRequest request, IPlanCatalogueService service, CancellationToken cancellationToken) =>
            service.ReviseDraftAsync(planVersionId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SubscriptionPermissions.PlanManage));
        group.MapPost("/admin/plans/{planVersionId:guid}/publish", (Guid planVersionId, IPlanCatalogueService service, CancellationToken cancellationToken) =>
            service.PublishAsync(planVersionId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SubscriptionPermissions.PlanPublish));
        return group;
    }
}
