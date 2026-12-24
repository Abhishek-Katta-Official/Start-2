using Matrimony.Branch.Domain.Values;

namespace Matrimony.Branch.Domain.Rules;

public static class OpeningClock
{
    public const int DaysAhead = 21;

    public static OpeningState Read(OpeningCalendar calendar, string timeZoneId, DateTimeOffset now)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        var local = TimeZoneInfo.ConvertTime(now, zone).DateTime;
        var spans = ListSpans(calendar, DateOnly.FromDateTime(local));
        var isOpen = spans.Any(span => span.Contains(local));
        var changesOn = isOpen ? FindEnd(spans, local) : spans.Where(span => span.Start > local).Select(span => (DateTime?)span.Start).FirstOrDefault();
        return new OpeningState(isOpen, changesOn is { } moment ? ToMoment(moment, zone) : null);
    }

    private static List<OpeningSpan> ListSpans(OpeningCalendar calendar, DateOnly today) =>
        Enumerable.Range(-1, DaysAhead + 1)
            .Select(today.AddDays)
            .Where(date => calendar.ClosedDates.All(closed => closed.Date != date))
            .SelectMany(date => calendar.Periods.Where(period => period.Day == date.DayOfWeek).Select(period => period.On(date)))
            .OrderBy(span => span.Start)
            .ToList();

    private static DateTime? FindEnd(List<OpeningSpan> spans, DateTime local)
    {
        var end = spans.First(span => span.Contains(local)).End;
        while (spans.FirstOrDefault(span => span.Contains(end)) is { } next) end = next.End;
        return end < local.Date.AddDays(DaysAhead) ? end : null;
    }

    private static DateTimeOffset ToMoment(DateTime local, TimeZoneInfo zone) =>
        new(local, zone.GetUtcOffset(local));
}
