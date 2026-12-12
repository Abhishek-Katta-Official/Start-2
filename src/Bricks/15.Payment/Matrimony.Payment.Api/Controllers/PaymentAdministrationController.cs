using Matrimony.Endpoints.Authorization;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.DTOs.Responses;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Payment.Api.Controllers;

[ApiController]
[Route("api/payments/admin")]
[Tags("Payment administration")]
[RequirePermission(PaymentPermissions.TransactionView)]
public sealed class PaymentAdministrationController(IPaymentQueryService payments) : ControllerBase
{
    [HttpGet("orders")]
    [EndpointSummary("Lists payment orders inside the caller's tenant and branch scope, optionally by status.")]
    public Task<IReadOnlyList<PaymentOrderResponse>> ListOrdersAsync([FromQuery] string? status, CancellationToken cancellationToken) =>
        payments.ListInScopeAsync(User.ReadUserId(), status, cancellationToken);

    [HttpGet("orders/{orderId:guid}")]
    [EndpointSummary("Shows one order with its transactions, webhooks, refunds and offline payments.")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<PaymentOrderReviewResponse> ReviewOrderAsync(Guid orderId, CancellationToken cancellationToken) =>
        payments.ReviewInScopeAsync(User.ReadUserId(), orderId, cancellationToken);

    [HttpGet("webhooks")]
    [EndpointSummary("Lists the most recent gateway webhooks with their signature check and result.")]
    public Task<IReadOnlyList<PaymentWebhookReceiptResponse>> ListWebhookReceiptsAsync(CancellationToken cancellationToken) =>
        payments.ListWebhookReceiptsAsync(cancellationToken);

    [HttpGet("gateway")]
    [EndpointSummary("Names the payment gateway in use and its webhook path.")]
    public PaymentGatewayResponse DescribeGateway() => payments.DescribeGateway();
}
