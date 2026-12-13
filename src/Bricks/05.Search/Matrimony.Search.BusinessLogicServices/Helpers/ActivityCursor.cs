namespace Matrimony.Search.BusinessLogicServices.Helpers;

public static class ActivityCursor
{
    public static DateTimeOffset? Advance(DateTimeOffset since, IEnumerable<DateTimeOffset> pageLastActive) =>
        pageLastActive.DefaultIfEmpty(DateTimeOffset.MinValue).Max() is var newest && newest >= since ? newest.AddTicks(1) : null;
}
