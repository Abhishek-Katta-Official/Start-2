using Matrimony.Branch.Domain.Values;

namespace Matrimony.Branch.Domain.Rules;

public static class OpeningCalendarRules
{
    public const int MaximumPeriodsPerDay = 3;
    public const int MaximumClosedDates = 60;

    private static readonly DateOnly AnySunday = new(2026, 1, 4);

    public static OpeningCalendar Require(OpeningCalendar calendar)
    {
        if (calendar.Periods.GroupBy(period => period.Day).Any(day => day.Count() > MaximumPeriodsPerDay)) throw BranchErrors.Invalid("hours_too_many", $"Use at most {MaximumPeriodsPerDay} opening periods a day.");
        if (HasOverlap(calendar.Periods)) throw BranchErrors.Invalid("hours_overlap", "Two opening periods overlap. Check the times, also around midnight.");
        return RequireClosedDates(calendar);
    }

    private static OpeningCalendar RequireClosedDates(OpeningCalendar calendar)
    {
        if (calendar.ClosedDates.Count > MaximumClosedDates || calendar.ClosedDates.DistinctBy(date => date.Date).Count() != calendar.ClosedDates.Count) throw BranchErrors.Invalid("closed_dates_invalid", $"List each closed date once, up to {MaximumClosedDates}.");
        return calendar;
    }

    private static bool HasOverlap(IReadOnlyList<OpeningPeriod> periods)
    {
        var week = periods.Select(period => period.On(AnySunday.AddDays((int)period.Day))).OrderBy(span => span.Start).ToList();
        var nextWeek = week.Take(1).Select(span => new OpeningSpan(span.Start.AddDays(7), span.End.AddDays(7)));
        var ordered = week.Concat(nextWeek).ToList();
        return ordered.Zip(ordered.Skip(1)).Any(pair => pair.First.End > pair.Second.Start);
    }
}
