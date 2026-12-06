using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Payment.Domain.Entities;
using PaymentOrder = Matrimony.Payment.Domain.Entities.PaymentOrder;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Repositories;

namespace Matrimony.Payment.BusinessLogicServices.Helpers;

public sealed class WebhookJudge(IPaymentLedgerRepository ledger)
{
    public async Task<(WebhookProcessingStatus Status, string? FailureCode)> JudgeAsync(PaymentWebhookReceipt receipt, PaymentWebhookResult result, PaymentOrder? order, CancellationToken cancellationToken) =>
        !result.IsSignatureValid ? (WebhookProcessingStatus.Rejected, "invalid_signature")
        : await ledger.HasProcessedReceiptAsync(receipt.DeduplicationKey, cancellationToken) ? (WebhookProcessingStatus.Duplicate, null)
        : order is null ? (WebhookProcessingStatus.Unmatched, "order_not_found")
        : result.AmountInPaise is { } amount && !order.Matches(amount, result.Currency ?? order.Currency) ? (WebhookProcessingStatus.Rejected, "amount_mismatch")
        : (WebhookProcessingStatus.Processed, null);
}
