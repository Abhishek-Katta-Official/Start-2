using System.Linq.Expressions;
using Matrimony.Notification.Domain.Entities;

namespace Matrimony.Notification.Domain.Rules;

public static class NotificationRetentionRules
{
    public static Expression<Func<UserNotification, bool>> HasLastOccurredBefore(DateTimeOffset cutoff) =>
        notification => notification.LastOccurredOn < cutoff;
}
