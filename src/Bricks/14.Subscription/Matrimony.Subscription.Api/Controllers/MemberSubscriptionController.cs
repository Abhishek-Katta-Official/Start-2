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
[Route("api/subscriptions/me")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Subscription")]
public sealed class MemberSubscriptionController(IPlanSubscriptionService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> FindMineAsync(CancellationToken cancellationToken) =>
        service.FindMineAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost]
    public Task<IResult> SubscribeAsync(SubscribeRequest request, CancellationToken cancellationToken) =>
        service.SubscribeAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpGet("all")]
    public Task<IResult> ListMineAsync(CancellationToken cancellationToken) =>
        service.ListMineAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("entitlements")]
    public Task<IResult> ListMyEntitlementsAsync(CancellationToken cancellationToken) =>
        service.ListMyEntitlementsAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("{subscriptionId:guid}/cancel")]
    public Task<IResult> CancelMineAsync(Guid subscriptionId, CancelSubscriptionRequest request, CancellationToken cancellationToken) =>
        service.CancelMineAsync(User.ReadUserId(), subscriptionId, request, cancellationToken).ToOkAsync();

    [HttpGet("{subscriptionId:guid}/history")]
    public Task<IResult> ListMyHistoryAsync(Guid subscriptionId, CancellationToken cancellationToken) =>
        service.ListMyHistoryAsync(User.ReadUserId(), subscriptionId, cancellationToken).ToOkAsync();
}
