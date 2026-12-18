using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationRetryMapper
{
    public static RetryPolicy MapToPolicy(this NotificationRetryOptions options) =>
        new(TimeSpan.FromSeconds(options.BaseDelaySeconds), TimeSpan.FromSeconds(options.MaxDelaySeconds), options.MaxAttempts);
}
