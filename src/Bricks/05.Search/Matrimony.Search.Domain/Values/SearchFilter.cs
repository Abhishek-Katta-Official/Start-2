using Matrimony.Search.Domain.Enums;

namespace Matrimony.Search.Domain.Values;

public sealed record SearchFilter(string FieldCode, SearchOperator Operator, IReadOnlyList<string> Values, decimal? From = null, decimal? To = null, bool IncludeUnknown = false, bool IsSystem = false)
{
    public bool IsPositive => Operator is SearchOperator.Equals or SearchOperator.In;

    public bool IsNegative => Operator is SearchOperator.NotEquals or SearchOperator.NotIn;
}
