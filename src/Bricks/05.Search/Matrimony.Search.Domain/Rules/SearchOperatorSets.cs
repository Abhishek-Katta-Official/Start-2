using Matrimony.Search.Domain.Enums;
using static Matrimony.Search.Domain.Enums.SearchOperator;

namespace Matrimony.Search.Domain.Rules;

public static class SearchOperatorSets
{
    public static readonly IReadOnlyList<SearchOperator> Lookup = [In, NotIn, SearchOperator.Equals, NotEquals, Contains, Exists, NotExists];

    public static readonly IReadOnlyList<SearchOperator> Choice = [In, NotIn, SearchOperator.Equals, NotEquals, Exists, NotExists];

    public static readonly IReadOnlyList<SearchOperator> Number = [Between, GreaterThan, LessThan, SearchOperator.Equals, Exists, NotExists];

    public static readonly IReadOnlyList<SearchOperator> Boolean = [SearchOperator.Equals];

    public static readonly IReadOnlyList<SearchOperator> AnyOf = [In, SearchOperator.Equals];

    public static readonly IReadOnlyList<SearchOperator> Exact = [SearchOperator.Equals];

    public static IReadOnlyList<SearchOperator> AllowedFor(SearchDataType dataType) => dataType switch
    {
        SearchDataType.Number => Number,
        SearchDataType.Boolean => Boolean,
        _ => Lookup,
    };

    public static bool TakesValues(SearchOperator op) => op is In or NotIn or SearchOperator.Equals or NotEquals or Contains;

    public static bool TakesRange(SearchOperator op) => op is Between or GreaterThan or LessThan;

    public static bool IsPresenceCheck(SearchOperator op) => op is Exists or NotExists;
}
