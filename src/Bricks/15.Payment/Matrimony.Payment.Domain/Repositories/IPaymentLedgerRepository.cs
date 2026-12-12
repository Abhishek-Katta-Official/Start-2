using Matrimony.Payment.Domain.Entities;

namespace Matrimony.Payment.Domain.Repositories;

public interface IPaymentLedgerRepository
{
    void AddTransaction(PaymentTransaction transaction);

    void AddReceipt(PaymentWebhookReceipt receipt);

    void AddOutbox(PaymentOutboxMessage message);

    Task<IReadOnlyList<PaymentTransaction>> ListTransactionsAsync(Guid orderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentWebhookReceipt>> ListReceiptsAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentWebhookReceipt>> ListReceiptsForOrderAsync(Guid orderId, CancellationToken cancellationToken);

    Task<bool> HasProcessedReceiptAsync(string deduplicationKey, CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentOutboxMessage>> ListPendingOutboxAsync(int take, CancellationToken cancellationToken);
}
