using System.Linq.Expressions;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class CandidateVerificationPredicates
{
    public static Expression<Func<CandidateSearchDocument, bool>> Build(SearchFieldDefinition field, SearchFilter filter) =>
        Expression.Lambda<Func<CandidateSearchDocument, bool>>(
            CandidateTextPredicates.Build(field.Selector.Body, filter with { Operator = Enums.SearchOperator.Contains, Values = filter.Values.Select(VerifiedTypeList.Mark).ToList() }),
            field.Selector.Parameters);
}
