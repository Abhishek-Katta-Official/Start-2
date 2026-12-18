using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationCommitter(INotificationInboxRepository inbox, INotificationUnitOfWork unitOfWork, NotificationWorkScheduler workScheduler)
{
    public async Task<NotificationInboxEntry> AcknowledgeDuplicateAsync(NotificationInboxEntry entry, DateTimeOffset now, CancellationToken cancellationToken)
    {
        entry.RecordDuplicate(now);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entry;
    }

    public async Task<NotificationInboxEntry> CommitAsync(NotificationInboxEntry entry, CancellationToken cancellationToken)
    {
        inbox.Add(entry);
        try
        {
            await workScheduler.ScheduleAfterCommitAsync(await unitOfWork.SaveChangesAsync(cancellationToken), cancellationToken);
        }
        catch (BusinessRuleException exception) when (exception.Code == NotificationOutcomeCodes.Duplicate)
        {
            entry.RecordDuplicate(entry.ReceivedOn);
        }
        return entry;
    }
}
