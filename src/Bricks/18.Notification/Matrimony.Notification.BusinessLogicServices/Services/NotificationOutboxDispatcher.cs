using Matrimony.Integrations.Abstractions.Messaging;
using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.SharedKernel.Outbox;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Notification.BusinessLogicServices.Services;

public sealed class NotificationOutboxDispatcher(INotificationOutboxRepository outbox, INotificationUnitOfWork unitOfWork, IEventBus eventBus, NotificationRealtimeRelay relay, TimeProvider timeProvider)
{
    public const string JobName = "notification.outbox-dispatch";

    public const int BatchSize = 200;

    public static Task DispatchPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOutboxDrainer>().DrainAsync(JobName, BatchSize, services.GetRequiredService<NotificationOutboxDispatcher>().DispatchAsync, cancellationToken);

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

    private async Task PublishAsync(NotificationOutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await eventBus.PublishAsync(message.MapToIntegrationEvent(), cancellationToken);
            message.MarkPublished(timeProvider.GetUtcNow());
            await relay.RelayAsync(message, cancellationToken);
        }
        catch (Exception exception)
        {
            message.MarkFailed(exception.GetType().Name);
        }
    }
}
