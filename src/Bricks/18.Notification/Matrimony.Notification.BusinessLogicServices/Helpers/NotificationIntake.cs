using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationIntake(INotificationInboxRepository inbox, NotificationRecorder recorder, NotificationCommitter committer, TimeProvider timeProvider)
{
    public async Task<NotificationInboxEntry> ReceiveAsync(Guid eventId, NotificationRequest request, CancellationToken cancellationToken)
    {
        var existing = await inbox.FindAsync(request, cancellationToken);
        if (existing is not null) return await committer.AcknowledgeDuplicateAsync(existing, timeProvider.GetUtcNow(), cancellationToken);
        var entry = await recorder.RecordAsync(eventId, request, cancellationToken);
        return await committer.CommitAsync(entry, cancellationToken);
    }
}
