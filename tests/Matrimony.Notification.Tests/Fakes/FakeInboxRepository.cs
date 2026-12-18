using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeInboxRepository : INotificationInboxRepository
{
    public List<NotificationInboxEntry> Entries { get; } = [];

    public void Add(NotificationInboxEntry entry) => Entries.Add(entry);

    public Task<NotificationInboxEntry?> FindAsync(NotificationRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(Entries.FirstOrDefault(entry => entry.SourceModule == request.SourceModule && entry.SourceEventId == request.SourceEventId
            && entry.RecipientUserId == request.RecipientUserId && entry.TypeCode == request.TypeCode));
}
