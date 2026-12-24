using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.Infrastructure.Persistence.Configurations;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public static class SaveFailureTranslator
{
    public static void ThrowWhenKnown(Exception exception)
    {
        if (exception is DbUpdateConcurrencyException)
            throw new BusinessRuleException(NotificationOutcomeCodes.ConcurrentChange, "The notification was changed by another worker.");

        if (exception is DbUpdateException { InnerException: { } conflict } && conflict.Message.Contains(UserNotificationConfiguration.OpenGroupIndex, StringComparison.OrdinalIgnoreCase))
            throw new BusinessRuleException(NotificationOutcomeCodes.ConcurrentChange, "Another request opened this notification group first.");
        if (exception is DbUpdateException { InnerException: { } inner } && inner.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase))
            throw new BusinessRuleException(NotificationOutcomeCodes.Duplicate, "The notification request was already received.");
    }
}
