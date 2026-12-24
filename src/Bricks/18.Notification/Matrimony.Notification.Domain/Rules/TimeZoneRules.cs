using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Rules;

public static class TimeZoneRules
{
    public static string RequireIanaId(string? timeZoneId) =>
        TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId ?? string.Empty, out var zone) && zone.HasIanaId
            ? zone.Id
            : throw new BusinessRuleException(NotificationErrorCodes.InvalidTimeZone, "Choose a time zone from the list.");

    public static TimeZoneInfo Resolve(string timeZoneId) =>
        TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var zone) ? zone : TimeZoneInfo.Utc;

    public static DateTimeOffset ToFirstValidInstant(DateTime localTime, TimeZoneInfo zone)
    {
        var valid = localTime;
        while (zone.IsInvalidTime(valid)) valid = valid.AddMinutes(1);
        return new DateTimeOffset(valid, zone.GetUtcOffset(valid)).ToUniversalTime();
    }
}
