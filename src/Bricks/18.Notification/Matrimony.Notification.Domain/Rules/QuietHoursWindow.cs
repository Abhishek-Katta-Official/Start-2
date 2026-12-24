using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Rules;

public sealed record QuietHoursWindow(bool IsEnabled, TimeOnly Start, TimeOnly End, string TimeZoneId)
{
    public QuietHoursWindow EnsureValid()
    {
        if (Start == End) throw new BusinessRuleException(NotificationErrorCodes.InvalidQuietHours, "Quiet hours must start and end at different times.");
        return this with { TimeZoneId = TimeZoneRules.RequireIanaId(TimeZoneId) };
    }

    public DateTimeOffset NextAllowedOn(DateTimeOffset now)
    {
        var zone = TimeZoneRules.Resolve(TimeZoneId);
        var localTime = TimeZoneInfo.ConvertTime(now, zone).DateTime;
        return IsEnabled && Contains(TimeOnly.FromDateTime(localTime)) ? TimeZoneRules.ToFirstValidInstant(FindEnd(localTime), zone) : now;
    }

    private bool Contains(TimeOnly time) => Start < End ? time >= Start && time < End : time >= Start || time < End;

    private DateTime FindEnd(DateTime localTime) =>
        DateOnly.FromDateTime(localTime).AddDays(TimeOnly.FromDateTime(localTime) < End ? 0 : 1).ToDateTime(End);
}
