using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class PreferenceCommitter(INotificationUnitOfWork unitOfWork, NotificationWorkScheduler workScheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        try
        {
            await workScheduler.ScheduleAfterCommitAsync(await unitOfWork.SaveChangesAsync(cancellationToken), cancellationToken);
        }
        catch (BusinessRuleException exception) when (exception.Code == NotificationOutcomeCodes.Duplicate)
        {
            throw new BusinessRuleException(NotificationOutcomeCodes.ConcurrentChange, "These settings changed in another window. Reload to see them.");
        }
    }
}
