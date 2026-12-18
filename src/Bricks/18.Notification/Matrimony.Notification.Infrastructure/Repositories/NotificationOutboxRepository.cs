using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class NotificationOutboxRepository(NotificationDbContext context) : INotificationOutboxRepository
{
    public void Add(NotificationOutboxMessage message) => context.NotificationOutboxMessages.Add(message);

    public async Task<IReadOnlyList<NotificationOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        await context.NotificationOutboxMessages
            .Where(message => message.PublishedOn == null && message.AttemptCount < NotificationOutboxMessage.MaximumAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);
}
