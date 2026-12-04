namespace Matrimony.Search.Domain.Rules;

public static class SearchHistoryRules
{
    public const int RetentionDays = 90;

    public const int MaximumListed = 100;

    public static DateTimeOffset RetainSince(DateTimeOffset now) => now.AddDays(-RetentionDays);
}
