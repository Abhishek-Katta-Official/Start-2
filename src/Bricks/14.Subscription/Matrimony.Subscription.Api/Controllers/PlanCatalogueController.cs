using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.DTOs.Requests;
using Matrimony.Subscription.Domain.Rules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Subscription.Api.Controllers;

[ApiController]
[Route("api/subscriptions")]
[Tags("Subscription")]
public sealed class PlanCatalogueController(IPlanCatalogueService service) : ControllerBase
{
    [HttpGet("plans")]
    [AllowAnonymous]
    public Task<IResult> ListPublishedAsync(CancellationToken cancellationToken) =>
        service.ListPublishedAsync(cancellationToken).ToOkAsync();

    [HttpGet("admin/plans/{code}/versions")]
    [RequirePermission(SubscriptionPermissions.PlanManage)]
    public Task<IResult> ListVersionsAsync(string code, CancellationToken cancellationToken) =>
        service.ListVersionsAsync(code, cancellationToken).ToOkAsync();

    [HttpPost("admin/plans")]
    [RequirePermission(SubscriptionPermissions.PlanManage)]
    public Task<IResult> CreateDraftAsync(PlanDraftRequest request, CancellationToken cancellationToken) =>
        service.CreateDraftAsync(request, cancellationToken).ToOkAsync();

    [HttpPut("admin/plans/{planVersionId:guid}/draft")]
    [RequirePermission(SubscriptionPermissions.PlanManage)]
    public Task<IResult> ReviseDraftAsync(Guid planVersionId, PlanDraftRequest request, CancellationToken cancellationToken) =>
        service.ReviseDraftAsync(planVersionId, request, cancellationToken).ToOkAsync();

    [HttpPost("admin/plans/{planVersionId:guid}/publish")]
    [RequirePermission(SubscriptionPermissions.PlanPublish)]
    public Task<IResult> PublishAsync(Guid planVersionId, CancellationToken cancellationToken) =>
        service.PublishAsync(planVersionId, cancellationToken).ToOkAsync();
}
