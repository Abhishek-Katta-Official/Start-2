using Matrimony.Payment.BusinessLogicServices.Helpers;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.BusinessLogicServices.Mappers;
using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.DTOs.Requests;
using Matrimony.Payment.DTOs.Responses;

namespace Matrimony.Payment.BusinessLogicServices.Services;

public sealed class PaymentRefundService(
    IPaymentOrderRepository orders, IPaymentSettlementRepository settlements, PaymentAccessGuard guard, RefundExecutor executor, PaymentCommitter committer, TimeProvider timeProvider) : IPaymentRefundService
{
    public const int ListSize = 200;

    public async Task<PaymentRefundResponse> RequestAsync(Guid actorUserId, bool isStaff, Guid orderId, RefundRequest request, CancellationToken cancellationToken)
    {
        var order = await guard.RequireRefundableByAsync(actorUserId, isStaff, await orders.FindAsync(orderId, cancellationToken), cancellationToken);
        var refund = PaymentRefund.Request(order, request.MapToOpening(order, await settlements.CountRefundsAsync(order.Id, cancellationToken), actorUserId), timeProvider.GetUtcNow());
        settlements.AddRefund(refund);
        await committer.CommitAsync(cancellationToken);
        return refund.MapToResponse();
    }

    public async Task<PaymentRefundResponse> ApproveAsync(Guid staffUserId, Guid refundId, PaymentDecisionRequest request, CancellationToken cancellationToken)
    {
        var refund = await RequireAsync(staffUserId, refundId, cancellationToken);
        var order = await orders.FindAsync(refund.PaymentOrderId, cancellationToken) ?? throw PaymentErrors.NotFound();
        refund.Approve(staffUserId, request.Note, timeProvider.GetUtcNow());
        await executor.ExecuteAsync(order, refund, cancellationToken);
        return refund.MapToResponse();
    }

    public async Task<PaymentRefundResponse> RejectAsync(Guid staffUserId, Guid refundId, PaymentDecisionRequest request, CancellationToken cancellationToken)
    {
        var refund = await RequireAsync(staffUserId, refundId, cancellationToken);
        var order = await orders.FindAsync(refund.PaymentOrderId, cancellationToken) ?? throw PaymentErrors.NotFound();
        refund.Cancel(order, staffUserId, request.Note, timeProvider.GetUtcNow());
        await committer.CommitAsync(cancellationToken);
        return refund.MapToResponse();
    }

    public async Task<IReadOnlyList<PaymentRefundResponse>> ListAsync(Guid staffUserId, string? status, CancellationToken cancellationToken) =>
        (await settlements.ListRefundsAsync(await guard.ReadScopeAsync(staffUserId, cancellationToken), status.ParseFilter<PaymentRefundStatus>(), ListSize, cancellationToken)).Select(refund => refund.MapToResponse()).ToList();

    private async Task<PaymentRefund> RequireAsync(Guid staffUserId, Guid refundId, CancellationToken cancellationToken) =>
        await guard.RequireWithinScopeAsync(staffUserId, await settlements.FindRefundAsync(refundId, cancellationToken), cancellationToken);
}
