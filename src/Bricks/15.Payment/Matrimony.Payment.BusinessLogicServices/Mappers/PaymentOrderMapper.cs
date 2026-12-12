using Matrimony.Payment.BusinessLogicServices.Values;
using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Values;
using Matrimony.Payment.DTOs.Responses;
using Matrimony.Payment.Models.ValueObjects;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Payments;

namespace Matrimony.Payment.BusinessLogicServices.Mappers;

public static class PaymentOrderMapper
{
    public static PaymentOrderResponse MapToResponse(this PaymentOrder order) =>
        new(order.Id, order.OrderNumber, order.Purpose, order.BusinessReferenceId, order.AmountMinorUnits, order.Currency, order.Status.ToString(), order.Gateway, order.CreatedOn, order.ExpiresOn, order.CapturedOn, order.FailureCode,
            order.PayerUserId, order.RefundedMinorUnits, order.RefundableMinorUnits, order.TenantId, order.BranchId);

    public static PaymentTransactionResponse MapToResponse(this PaymentTransaction transaction) =>
        new(transaction.Id, transaction.TransactionType.ToString(), transaction.Status.ToString(), transaction.GatewayReference, transaction.AmountMinorUnits, transaction.Currency, transaction.FailureCode, transaction.OccurredOn);

    public static PaymentWebhookReceiptResponse MapToResponse(this PaymentWebhookReceipt receipt) =>
        new(receipt.Id, receipt.Gateway, receipt.DeduplicationKey, receipt.IsSignatureValid, receipt.ProcessingStatus.ToString(), receipt.FailureCode, receipt.PaymentOrderId, receipt.ReceivedOn);

    public static PaymentOrderReviewResponse MapToReview(this PaymentOrderLedger ledger) =>
        new(
            ledger.Order.MapToResponse(), ledger.Transactions.Select(transaction => transaction.MapToResponse()).ToList(), ledger.Receipts.Select(receipt => receipt.MapToResponse()).ToList(),
            ledger.Refunds.Select(refund => refund.MapToResponse()).ToList(), ledger.OfflinePayments.Select(payment => payment.MapToResponse()).ToList());

    public static PaymentGatewayResponse MapToGatewayResponse(this string gatewayName, string webhookPath) =>
        new(gatewayName, string.Equals(gatewayName, "Simulated", StringComparison.OrdinalIgnoreCase), webhookPath);

    public static PaymentCheckout MapToCheckout(this PaymentOrder order, Uri? checkoutUrl) =>
        new(order.Id, order.OrderNumber, order.Status.ToString(), order.Gateway ?? string.Empty, checkoutUrl);

    public static PaymentOrderOpening MapToOpening(this PaymentOrderCommand command, string orderNumber, MemberPlacement placement) =>
        new(orderNumber, command.Purpose, command.BusinessReferenceId, command.PayerUserId, command.AmountMinorUnits, command.Currency, command.IdempotencyKey, placement.TenantId, placement.BranchId);

    public static PaymentStatistics MapToStatistics(this IReadOnlyList<PaymentOrder> orders) =>
        new(
            orders.Count,
            orders.Count(order => order.Status == PaymentOrderStatus.Captured),
            orders.Count(order => order.Status is PaymentOrderStatus.Created or PaymentOrderStatus.Pending),
            orders.Count(order => order.Status is PaymentOrderStatus.Failed or PaymentOrderStatus.Expired or PaymentOrderStatus.Cancelled),
            orders.Where(order => order.Status == PaymentOrderStatus.Captured).Sum(order => order.AmountMinorUnits));

    public static PaymentStatisticsResponse MapToResponse(this PaymentStatistics statistics) =>
        new(statistics.TotalCount, statistics.CapturedCount, statistics.OpenCount, statistics.FailedCount, statistics.CapturedMinorUnits);
}
