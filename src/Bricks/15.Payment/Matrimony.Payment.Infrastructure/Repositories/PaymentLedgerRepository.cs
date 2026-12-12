using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Payment.Infrastructure.Repositories;

public sealed class PaymentLedgerRepository(PaymentDbContext context) : IPaymentLedgerRepository
{
    public void AddTransaction(PaymentTransaction transaction) => context.PaymentTransactions.Add(transaction);

    public void AddReceipt(PaymentWebhookReceipt receipt) => context.PaymentWebhookReceipts.Add(receipt);

    public void AddOutbox(PaymentOutboxMessage message) => context.PaymentOutboxMessages.Add(message);

    public async Task<IReadOnlyList<PaymentTransaction>> ListTransactionsAsync(Guid orderId, CancellationToken cancellationToken) =>
        await context.PaymentTransactions.AsNoTracking().Where(transaction => transaction.PaymentOrderId == orderId).OrderBy(transaction => transaction.OccurredOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PaymentWebhookReceipt>> ListReceiptsAsync(int take, CancellationToken cancellationToken) =>
        await context.PaymentWebhookReceipts.AsNoTracking().OrderByDescending(receipt => receipt.ReceivedOn).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PaymentWebhookReceipt>> ListReceiptsForOrderAsync(Guid orderId, CancellationToken cancellationToken) =>
        await context.PaymentWebhookReceipts.AsNoTracking().Where(receipt => receipt.PaymentOrderId == orderId).OrderBy(receipt => receipt.ReceivedOn).ToListAsync(cancellationToken);

    public Task<bool> HasProcessedReceiptAsync(string deduplicationKey, CancellationToken cancellationToken) =>
        context.PaymentWebhookReceipts.AnyAsync(receipt => receipt.DeduplicationKey == deduplicationKey && receipt.ProcessingStatus == WebhookProcessingStatus.Processed, cancellationToken);

    public async Task<IReadOnlyList<PaymentOutboxMessage>> ListPendingOutboxAsync(int take, CancellationToken cancellationToken) =>
        await context.PaymentOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < PaymentOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
