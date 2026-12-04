using System.Linq.Expressions;
using System.Reflection;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class CandidateTextPredicates
{
    private static readonly MethodInfo ListContains = typeof(Enumerable).GetMethods()
        .First(method => method.Name == nameof(Enumerable.Contains) && method.GetParameters().Length == 2)
        .MakeGenericMethod(typeof(string));

    private static readonly MethodInfo TextContains = typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

    public static Expression Build(Expression value, SearchFilter filter) => filter.Operator switch
    {
        SearchOperator.NotIn or SearchOperator.NotEquals => Expression.AndAlso(HasValue(value), Expression.Not(IsAmong(value, filter.Values))),
        SearchOperator.Contains => Expression.AndAlso(HasValue(value), filter.Values.Select(part => (Expression)Expression.Call(value, TextContains, Expression.Constant(part))).Aggregate(Expression.OrElse)),
        _ => Expression.AndAlso(HasValue(value), IsAmong(value, filter.Values)),
    };

    private static Expression IsAmong(Expression value, IReadOnlyList<string> values) =>
        Expression.Call(ListContains, Expression.Constant(values.ToList()), value);

    private static Expression HasValue(Expression value) => Expression.NotEqual(value, CandidatePredicates.Null(typeof(string)));
}
