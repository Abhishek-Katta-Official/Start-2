using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.SharedKernel.Outbox;
using Matrimony.SharedKernel.Payments;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Payment.BusinessLogicServices.Services;

public sealed class PaymentOutboxDispatcher(IPaymentLedgerRepository ledger, IPaymentUnitOfWork unitOfWork, IEnumerable<IPaymentEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "payment.outbox-dispatch";

    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<PaymentOutboxDispatcher>().DispatchAsync, cancellationToken);

    public async Task<int> DispatchAsync(CancellationToken cancellationToken)
    {
        var pending = await ledger.ListPendingOutboxAsync(BatchSize, cancellationToken);
        foreach (var message in pending)
        {
            await PublishAsync(message, cancellationToken);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return pending.Count;
    }

    private async Task PublishAsync(PaymentOutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await subscribers.HandleInTurnAsync(subscriber => subscriber.HandleAsync(ToEnvelope(message), cancellationToken));
            message.MarkPublished(timeProvider.GetUtcNow());
        }
        catch (Exception exception)
        {
            message.MarkFailed(exception.Message);
        }
    }

    private static PaymentEventEnvelope ToEnvelope(PaymentOutboxMessage message) =>
        new(message.Id, message.EventType, message.PaymentOrderId, message.Purpose, message.BusinessReferenceId, message.PayerUserId, message.AmountMinorUnits, message.Currency, message.OccurredOn);
}
