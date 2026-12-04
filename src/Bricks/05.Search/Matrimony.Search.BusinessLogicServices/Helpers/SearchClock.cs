using Matrimony.Search.Domain.Rules;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchClock(TimeProvider timeProvider)
{
    public DateTimeOffset Now => timeProvider.GetUtcNow();

    public DateOnly Today => SearchCalendar.TodayFor(Now);

    public long Timestamp => timeProvider.GetTimestamp();

    public int MillisecondsSince(long startedAt) => (int)timeProvider.GetElapsedTime(startedAt).TotalMilliseconds;
}
