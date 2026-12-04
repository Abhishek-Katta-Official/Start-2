using System.Linq.Expressions;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class CandidateAgePredicates
{
    public static Expression Build(Expression birthDate, SearchFilter filter, DateOnly today) => filter.Operator switch
    {
        SearchOperator.GreaterThan => BornOnOrBefore(birthDate, SearchCalendar.LatestBirthDateFor(Age(filter.From) + 1, today)),
        SearchOperator.LessThan => BornOnOrAfter(birthDate, SearchCalendar.EarliestBirthDateFor(Age(filter.To) - 1, today)),
        SearchOperator.Equals => Between(birthDate, Age(filter.From), Age(filter.From), today),
        _ => Between(birthDate, Age(filter.From), Age(filter.To), today),
    };

    private static Expression Between(Expression birthDate, int minimumAge, int maximumAge, DateOnly today) =>
        Expression.AndAlso(
            BornOnOrAfter(birthDate, SearchCalendar.EarliestBirthDateFor(maximumAge, today)),
            BornOnOrBefore(birthDate, SearchCalendar.LatestBirthDateFor(minimumAge, today)));

    private static Expression BornOnOrAfter(Expression birthDate, DateOnly date) => Expression.GreaterThanOrEqual(birthDate, Expression.Constant((DateOnly?)date, typeof(DateOnly?)));

    private static Expression BornOnOrBefore(Expression birthDate, DateOnly date) => Expression.LessThanOrEqual(birthDate, Expression.Constant((DateOnly?)date, typeof(DateOnly?)));

    private static int Age(decimal? value) => (int)(value ?? 0);
}
