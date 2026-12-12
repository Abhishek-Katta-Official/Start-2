using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Payment.BusinessLogicServices.Helpers;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.BusinessLogicServices.Mappers;
using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.DTOs.Requests;
using Matrimony.Payment.DTOs.Responses;
using PaymentOrder = Matrimony.Payment.Domain.Entities.PaymentOrder;

namespace Matrimony.Payment.BusinessLogicServices.Services;

public sealed class OfflinePaymentService(
    IPaymentOrderRepository orders, IPaymentSettlementRepository settlements, PaymentAccessGuard guard, PaymentOutcomeRecorder recorder, PaymentCommitter committer, TimeProvider timeProvider) : IOfflinePaymentService
{
    public const int ListSize = 200;

    public const string RejectedCode = "offline_payment_rejected";

    public async Task<OfflinePaymentResponse> RecordAsync(Guid staffUserId, Guid orderId, OfflinePaymentRequest request, CancellationToken cancellationToken)
    {
        var order = await guard.RequireWithinScopeAsync(staffUserId, await orders.FindAsync(orderId, cancellationToken), cancellationToken);
        await EnsureNothingWaitingAsync(order, cancellationToken);
        var payment = OfflinePayment.Record(order, request.MapToDetails(), staffUserId, timeProvider.GetUtcNow());
        settlements.AddOfflinePayment(payment);
        await committer.CommitAsync(cancellationToken);
        return payment.MapToResponse();
    }

    public async Task<OfflinePaymentResponse> ConfirmAsync(Guid staffUserId, Guid offlinePaymentId, PaymentDecisionRequest request, CancellationToken cancellationToken)
    {
        var (payment, order) = await RequireAsync(staffUserId, offlinePaymentId, cancellationToken);
        payment.Confirm(staffUserId, request.Note, timeProvider.GetUtcNow());
        recorder.Apply(order, PaymentStatus.Captured, payment.PaymentReference);
        await committer.CommitAsync(cancellationToken);
        return payment.MapToResponse();
    }

    public async Task<OfflinePaymentResponse> RejectAsync(Guid staffUserId, Guid offlinePaymentId, PaymentDecisionRequest request, CancellationToken cancellationToken)
    {
        var (payment, order) = await RequireAsync(staffUserId, offlinePaymentId, cancellationToken);
        payment.Reject(staffUserId, request.Note, timeProvider.GetUtcNow());
        recorder.Decline(order, RejectedCode);
        await committer.CommitAsync(cancellationToken);
        return payment.MapToResponse();
    }

    public async Task<IReadOnlyList<OfflinePaymentResponse>> ListAsync(Guid staffUserId, string? status, CancellationToken cancellationToken) =>
        (await settlements.ListOfflinePaymentsAsync(await guard.ReadScopeAsync(staffUserId, cancellationToken), status.ParseFilter<OfflinePaymentStatus>(), ListSize, cancellationToken)).Select(payment => payment.MapToResponse()).ToList();

    private async Task EnsureNothingWaitingAsync(PaymentOrder order, CancellationToken cancellationToken)
    {
        if (await settlements.HasRecordedOfflinePaymentAsync(order.Id, cancellationToken)) throw PaymentErrors.Conflict("An offline payment for this order is already waiting for confirmation.");
    }

    private async Task<(OfflinePayment Payment, PaymentOrder Order)> RequireAsync(Guid staffUserId, Guid offlinePaymentId, CancellationToken cancellationToken)
    {
        var payment = await guard.RequireWithinScopeAsync(staffUserId, await settlements.FindOfflinePaymentAsync(offlinePaymentId, cancellationToken), cancellationToken);
        return (payment, await orders.FindAsync(payment.PaymentOrderId, cancellationToken) ?? throw PaymentErrors.NotFound());
    }
}
