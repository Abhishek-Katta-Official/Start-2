using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeOutboxRepository : INotificationOutboxRepository
{
    public List<NotificationOutboxMessage> Messages { get; } = [];

    public void Add(NotificationOutboxMessage message) => Messages.Add(message);

    public Task<IReadOnlyList<NotificationOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<NotificationOutboxMessage>>(Messages.Where(message => message.PublishedOn is null).Take(take).ToList());
}
