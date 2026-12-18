using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public static class SaveFailureTranslator
{
    public static void ThrowWhenDuplicateKey(Exception exception)
    {
        if (exception is DbUpdateException { InnerException: { } inner } && inner.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase))
            throw new BusinessRuleException(NotificationOutcomeCodes.Duplicate, "The notification request was already received.");
    }
}
