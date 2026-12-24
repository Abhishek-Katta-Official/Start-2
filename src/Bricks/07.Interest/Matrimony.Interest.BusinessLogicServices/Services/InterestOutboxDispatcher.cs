using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Outbox;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestOutboxDispatcher(IInterestOutboxRepository outbox, IInterestUnitOfWork unitOfWork, IEnumerable<IInterestEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "interest.outbox-dispatch";

    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<InterestOutboxDispatcher>().DispatchAsync, cancellationToken);

    public async Task<int> DispatchAsync(CancellationToken cancellationToken)
    {
        var pending = await outbox.ListPendingAsync(BatchSize, cancellationToken);
        foreach (var message in pending)
        {
            await PublishAsync(message, cancellationToken);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return pending.Count;
    }

    private async Task PublishAsync(InterestOutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await subscribers.HandleInTurnAsync(subscriber => subscriber.HandleAsync(InterestEventEnvelopeReader.Read(message), cancellationToken));
            message.MarkPublished(timeProvider.GetUtcNow());
        }
        catch (Exception exception)
        {
            message.MarkFailed(exception.Message);
        }
    }
}
