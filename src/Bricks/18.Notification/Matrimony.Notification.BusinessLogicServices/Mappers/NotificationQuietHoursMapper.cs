using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationQuietHoursMapper
{
    public static QuietHoursWindow MapToDefaultQuietHours(this NotificationOptions options) =>
        new(options.QuietHours.IsEnabledByDefault, options.QuietHours.DefaultStart, options.QuietHours.DefaultEnd, options.DefaultTimeZone);
}
