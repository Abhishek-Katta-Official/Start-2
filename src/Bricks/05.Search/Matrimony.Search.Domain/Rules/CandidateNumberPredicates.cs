using System.Linq.Expressions;
using Matrimony.Search.Domain.Enums;

namespace Matrimony.Search.Domain.Rules;

public static class CandidateNumberPredicates
{
    public static Expression Build(Expression value, SearchOperator op, decimal? from, decimal? to) => op switch
    {
        SearchOperator.GreaterThan => Expression.GreaterThan(value, Number(from, value.Type)),
        SearchOperator.LessThan => Expression.LessThan(value, Number(to, value.Type)),
        SearchOperator.Equals => Expression.Equal(value, Number(from, value.Type)),
        _ => Expression.AndAlso(Expression.GreaterThanOrEqual(value, Number(from, value.Type)), Expression.LessThanOrEqual(value, Number(to, value.Type))),
    };

    private static ConstantExpression Number(decimal? number, Type type) => Expression.Constant((int?)(int)(number ?? 0), type);
}
