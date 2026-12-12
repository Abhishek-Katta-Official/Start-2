using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.DTOs.Responses;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Payment.Api.Controllers;

[ApiController]
[Route("api/payments/statistics")]
[Tags("Payment")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
public sealed class PaymentStatisticsController(IPaymentQueryService payments) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Counts orders by outcome and totals captured money inside the caller's scope.")]
    public Task<PaymentStatisticsResponse> CalculateAsync(CancellationToken cancellationToken) =>
        payments.CalculateStatisticsInScopeAsync(User.ReadUserId(), cancellationToken);
}
