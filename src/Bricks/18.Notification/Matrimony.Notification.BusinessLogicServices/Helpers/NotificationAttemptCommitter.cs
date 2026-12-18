using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationAttemptCommitter(INotificationUnitOfWork unitOfWork, NotificationWorkScheduler workScheduler)
{
    public async Task<bool> TrySaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await workScheduler.ScheduleAfterCommitAsync(await unitOfWork.SaveChangesAsync(cancellationToken), cancellationToken);
            return true;
        }
        catch (BusinessRuleException exception) when (exception.Code == NotificationOutcomeCodes.ConcurrentChange)
        {
            return false;
        }
    }
}
