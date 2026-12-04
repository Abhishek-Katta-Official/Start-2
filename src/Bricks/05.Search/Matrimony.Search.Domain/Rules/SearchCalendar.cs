namespace Matrimony.Search.Domain.Rules;

public static class SearchCalendar
{
    public static readonly TimeSpan BusinessOffset = TimeSpan.FromMinutes(330);

    public static DateOnly TodayFor(DateTimeOffset now) => DateOnly.FromDateTime(now.ToOffset(BusinessOffset).DateTime);

    public static DateOnly LatestBirthDateFor(int minimumAge, DateOnly today) => today.AddYears(-minimumAge);

    public static DateOnly EarliestBirthDateFor(int maximumAge, DateOnly today) => today.AddYears(-(maximumAge + 1)).AddDays(1);
}
