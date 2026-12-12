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
[Route("api/payments/admin/offline")]
[Tags("Payment administration")]
public sealed class OfflinePaymentsController(IOfflinePaymentService offlinePayments) : ControllerBase
{
    [HttpGet]
    [RequirePermission(PaymentPermissions.TransactionView)]
    [EndpointSummary("Lists offline payments (cash, UPI, cheque, bank transfer) inside the caller's scope.")]
    public Task<IReadOnlyList<OfflinePaymentResponse>> ListAsync([FromQuery] string? status, CancellationToken cancellationToken) =>
        offlinePayments.ListAsync(User.ReadUserId(), status, cancellationToken);

    [HttpPost("orders/{orderId:guid}")]
    [RequirePermission(PaymentPermissions.OfflineRecord)]
    [EndpointSummary("Records money received at the branch for an open order. Another person confirms it.")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<OfflinePaymentResponse> RecordAsync(Guid orderId, OfflinePaymentRequest request, CancellationToken cancellationToken) =>
        offlinePayments.RecordAsync(User.ReadUserId(), orderId, request, cancellationToken);

    [HttpPost("{offlinePaymentId:guid}/confirm")]
    [RequirePermission(PaymentPermissions.OfflineConfirm)]
    [EndpointSummary("Confirms an offline payment recorded by someone else and captures the order.")]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<OfflinePaymentResponse> ConfirmAsync(Guid offlinePaymentId, PaymentDecisionRequest request, CancellationToken cancellationToken) =>
        offlinePayments.ConfirmAsync(User.ReadUserId(), offlinePaymentId, request, cancellationToken);

    [HttpPost("{offlinePaymentId:guid}/reject")]
    [RequirePermission(PaymentPermissions.OfflineConfirm)]
    [EndpointSummary("Rejects an offline payment that was not received; the order fails.")]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<OfflinePaymentResponse> RejectAsync(Guid offlinePaymentId, PaymentDecisionRequest request, CancellationToken cancellationToken) =>
        offlinePayments.RejectAsync(User.ReadUserId(), offlinePaymentId, request, cancellationToken);
}
