using System.Linq.Expressions;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class CandidatePredicates
{
    public static Expression<Func<CandidateSearchDocument, bool>> Build(SearchFieldDefinition field, SearchFilter filter, DateOnly today, bool isAudienceRestricted = false) =>
        field.Code == SearchFieldCodes.ActivityLastActive
            ? CandidateActivityPredicates.Build(filter, today, isAudienceRestricted)
            : field.Code == SearchFieldCodes.VerifiedDetails ? CandidateVerificationPredicates.Build(field, filter)
            : Expression.Lambda<Func<CandidateSearchDocument, bool>>(BuildBody(field.Selector, filter, today), field.Selector.Parameters);

    private static Expression BuildBody(LambdaExpression selector, SearchFilter filter, DateOnly today) =>
        SearchOperatorSets.IsPresenceCheck(filter.Operator) ? PresenceBody(selector.Body, filter.Operator)
        : selector.ReturnType == typeof(DateOnly?) ? AllowUnknown(selector.Body, CandidateAgePredicates.Build(selector.Body, filter, today), filter)
        : selector.ReturnType == typeof(int?) ? AllowUnknown(selector.Body, CandidateNumberPredicates.Build(selector.Body, filter.Operator, filter.From, filter.To), filter)
        : selector.ReturnType == typeof(bool) || selector.ReturnType == typeof(bool?) ? AllowUnknown(selector.Body, FlagBody(selector.Body, filter), filter)
        : AllowUnknown(selector.Body, CandidateTextPredicates.Build(selector.Body, filter), filter);

    private static Expression PresenceBody(Expression value, SearchOperator op) =>
        IsNullable(value.Type)
            ? op == SearchOperator.Exists ? Expression.NotEqual(value, Null(value.Type)) : Expression.Equal(value, Null(value.Type))
            : Expression.Constant(op == SearchOperator.Exists);

    private static Expression FlagBody(Expression value, SearchFilter filter) =>
        Expression.Equal(value, Expression.Constant(filter.Values.FirstOrDefault() == "true", value.Type == typeof(bool?) ? typeof(bool?) : typeof(bool)));

    private static Expression AllowUnknown(Expression value, Expression condition, SearchFilter filter) =>
        filter.IncludeUnknown && IsNullable(value.Type) ? Expression.OrElse(Expression.Equal(value, Null(value.Type)), condition) : condition;

    public static bool IsNullable(Type type) => !type.IsValueType || Nullable.GetUnderlyingType(type) is not null;

    public static ConstantExpression Null(Type type) => Expression.Constant(null, type);
}
