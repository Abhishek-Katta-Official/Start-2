using Matrimony.Endpoints.Authorization;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.DTOs.Requests;
using Matrimony.Payment.DTOs.Responses;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Payment.Api.Controllers;

[ApiController]
[Route("api/payments/orders")]
[Tags("Payment")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
public sealed class PaymentOrdersController(IPaymentQueryService payments, IPaymentRefundService refunds) : ControllerBase
{
    [HttpGet("mine")]
    [EndpointSummary("Lists the signed-in member's payment orders, newest first.")]
    public Task<IReadOnlyList<PaymentOrderResponse>> ListMineAsync(CancellationToken cancellationToken) =>
        payments.ListMineAsync(User.ReadUserId(), cancellationToken);

    [HttpGet("{orderId:guid}")]
    [EndpointSummary("Shows one of the signed-in member's payment orders with its transactions.")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<PaymentOrderDetailResponse> FindMineAsync(Guid orderId, CancellationToken cancellationToken) =>
        payments.FindMineAsync(User.ReadUserId(), orderId, cancellationToken);

    [HttpPost("{orderId:guid}/refunds")]
    [RequirePermission(PaymentPermissions.RefundRequest)]
    [EndpointSummary("Asks for a refund of a captured payment. A second person approves it before money moves.")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<PaymentRefundResponse> RequestRefundAsync(Guid orderId, RefundRequest request, CancellationToken cancellationToken) =>
        refunds.RequestAsync(User.ReadUserId(), User.IsStaff(), orderId, request, cancellationToken);
}
