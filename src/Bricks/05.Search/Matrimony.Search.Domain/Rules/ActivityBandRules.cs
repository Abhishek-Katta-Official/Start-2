using System.Globalization;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Search.Domain.Rules;

public static class ActivityBandRules
{
    public const int WeekDays = 7;

    public const int MonthDays = 30;

    public static DateTimeOffset Since(int days, DateOnly today) => new(today.AddDays(-days).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);

    public static int DaysOf(SearchFilter filter) =>
        int.TryParse(filter.Values.FirstOrDefault(), NumberStyles.None, CultureInfo.InvariantCulture, out var days) ? days : 0;

    public static ActivityBand? Band(DateTimeOffset? lastActiveOn, DateOnly today) =>
        lastActiveOn is not { } last ? null
        : (today.DayNumber - DateOnly.FromDateTime(last.UtcDateTime).DayNumber) switch
        {
            <= WeekDays => ActivityBand.ActiveThisWeek,
            <= MonthDays => ActivityBand.ActiveThisMonth,
            _ => null,
        };

    public static bool IsKnownToMembers(ActivityAudience? audience) => audience is ActivityAudience.Everyone or ActivityAudience.Members;

    public static ActivityBandVisibility Visibility(bool isMemberContext, ActivityAudience? audience) =>
        !isMemberContext || IsKnownToMembers(audience) ? ActivityBandVisibility.Shown
        : audience == ActivityAudience.Connections ? ActivityBandVisibility.NeedsConnection
        : ActivityBandVisibility.Hidden;

    public static bool IsShown(bool isMemberContext, ActivityAudience? audience, bool isConnected) =>
        Visibility(isMemberContext, audience) switch
        {
            ActivityBandVisibility.Shown => true,
            ActivityBandVisibility.NeedsConnection => isConnected,
            _ => false,
        };
}
