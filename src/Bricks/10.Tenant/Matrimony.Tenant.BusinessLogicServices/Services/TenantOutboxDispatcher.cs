using Matrimony.SharedKernel.Outbox;
using Matrimony.SharedKernel.Tenancy;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class TenantOutboxDispatcher(ITenantOutboxRepository outbox, ITenantUnitOfWork unitOfWork, IEnumerable<ITenantEventSubscriber> subscribers, TimeProvider timeProvider)
{
    public const string JobName = "tenant.outbox-dispatch";

    public const int BatchSize = 100;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<TenantOutboxDispatcher>().DispatchAsync, cancellationToken);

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

    private async Task PublishAsync(TenantOutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await Task.WhenAll(subscribers.Select(subscriber => subscriber.HandleAsync(ToEnvelope(message), cancellationToken)));
            message.MarkPublished(timeProvider.GetUtcNow());
        }
        catch (Exception exception)
        {
            message.MarkFailed(exception.Message);
        }
    }

    private static TenantEventEnvelope ToEnvelope(TenantOutboxMessage message) =>
        new(message.Id, message.EventType, message.TenantId, message.Payload, message.OccurredOn);
}
