using System.Globalization;
using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.Notification.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationQuietHoursMapper
{
    private const string TimeFormat = "HH:mm";

    public static QuietHoursWindow MapToDefaultQuietHours(this NotificationOptions options) =>
        new(options.QuietHours.IsEnabledByDefault, options.QuietHours.DefaultStart, options.QuietHours.DefaultEnd, options.DefaultTimeZone);

    public static QuietHoursWindow MapToQuietHours(this QuietHoursRequest request) =>
        new(request.IsEnabled, ParseTime(request.Start), ParseTime(request.End), request.TimeZoneId ?? string.Empty);

    public static QuietHoursResponse MapToResponse(this QuietHoursWindow quietHours) =>
        new(quietHours.IsEnabled, FormatTime(quietHours.Start), FormatTime(quietHours.End), quietHours.TimeZoneId);

    private static TimeOnly ParseTime(string? value) =>
        TimeOnly.TryParseExact(value, TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time)
            ? time
            : throw new BusinessRuleException(NotificationErrorCodes.InvalidQuietHours, "Quiet hours must use times like 22:00.");

    private static string FormatTime(TimeOnly time) => time.ToString(TimeFormat, CultureInfo.InvariantCulture);
}
