namespace Matrimony.Search.Domain.Values;

public sealed record SearchPlan(IReadOnlyList<SearchFilter> Filters, int? PreferenceVersionNumber, IReadOnlyList<string> IgnoredCriteria)
{
    public static SearchPlan Empty => new([], null, []);
}
