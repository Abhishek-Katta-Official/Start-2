using Matrimony.Endpoints.Authorization;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.DTOs.Requests;
using Matrimony.Payment.DTOs.Responses;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Payment.Api.Controllers;

[ApiController]
[Route("api/payments/admin/refunds")]
[Tags("Payment administration")]
public sealed class PaymentRefundsController(IPaymentRefundService refunds) : ControllerBase
{
    [HttpGet]
    [RequirePermission(PaymentPermissions.TransactionView)]
    [EndpointSummary("Lists refund requests inside the caller's scope, optionally by status.")]
    public Task<IReadOnlyList<PaymentRefundResponse>> ListAsync([FromQuery] string? status, CancellationToken cancellationToken) =>
        refunds.ListAsync(User.ReadUserId(), status, cancellationToken);

    [HttpPost("{refundId:guid}/approve")]
    [RequirePermission(PaymentPermissions.RefundApprove)]
    [EndpointSummary("Approves a refund requested by someone else and sends it to the gateway.")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<PaymentRefundResponse> ApproveAsync(Guid refundId, PaymentDecisionRequest request, CancellationToken cancellationToken) =>
        refunds.ApproveAsync(User.ReadUserId(), refundId, request, cancellationToken);

    [HttpPost("{refundId:guid}/reject")]
    [RequirePermission(PaymentPermissions.RefundReject)]
    [EndpointSummary("Rejects a refund request and releases the reserved amount.")]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<PaymentRefundResponse> RejectAsync(Guid refundId, PaymentDecisionRequest request, CancellationToken cancellationToken) =>
        refunds.RejectAsync(User.ReadUserId(), refundId, request, cancellationToken);
}
