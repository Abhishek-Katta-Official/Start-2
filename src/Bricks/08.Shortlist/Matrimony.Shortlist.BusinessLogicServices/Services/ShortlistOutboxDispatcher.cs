using Matrimony.SharedKernel.Outbox;
using Matrimony.SharedKernel.Shortlists;
using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistOutboxDispatcher(IShortlistOutboxRepository outbox, IShortlistUnitOfWork unitOfWork, IEnumerable<IShortlistEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "shortlist.outbox-dispatch";

    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<ShortlistOutboxDispatcher>().DispatchAsync, cancellationToken);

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

    private async Task PublishAsync(ShortlistOutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await Task.WhenAll(subscribers.Select(subscriber => subscriber.HandleAsync(ShortlistEventEnvelopeReader.Read(message), cancellationToken)));
            message.MarkPublished(timeProvider.GetUtcNow());
        }
        catch (Exception exception)
        {
            message.MarkFailed(exception.Message);
        }
    }
}
