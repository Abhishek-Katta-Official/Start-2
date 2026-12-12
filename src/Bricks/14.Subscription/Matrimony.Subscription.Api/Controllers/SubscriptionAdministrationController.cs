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
public sealed class SubscriptionAdministrationController(IPlanSubscriptionService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(SubscriptionPermissions.AdminView)]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken).ToOkAsync();

    [HttpPost("admin/{subscriptionId:guid}/cancel")]
    [RequirePermission(SubscriptionPermissions.AdminManage)]
    public Task<IResult> CancelAsStaffAsync(Guid subscriptionId, CancelSubscriptionRequest request, CancellationToken cancellationToken) =>
        service.CancelAsStaffAsync(User.ReadUserId(), subscriptionId, request, cancellationToken).ToOkAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken).ToOkAsync();
}
