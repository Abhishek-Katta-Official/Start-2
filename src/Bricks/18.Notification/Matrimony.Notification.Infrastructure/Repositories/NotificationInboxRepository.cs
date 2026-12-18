using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Matrimony.SharedKernel.Notifications;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class NotificationInboxRepository(NotificationDbContext context) : INotificationInboxRepository
{
    public void Add(NotificationInboxEntry entry) => context.NotificationInboxEntries.Add(entry);

    public Task<NotificationInboxEntry?> FindAsync(NotificationRequest request, CancellationToken cancellationToken) =>
        context.NotificationInboxEntries.FirstOrDefaultAsync(
            entry => entry.SourceModule == request.SourceModule
                && entry.SourceEventId == request.SourceEventId
                && entry.RecipientUserId == request.RecipientUserId
                && entry.TypeCode == request.TypeCode,
            cancellationToken);
}
