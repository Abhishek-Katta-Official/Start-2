namespace Matrimony.SharedKernel.Matching;

public sealed record MatchCriterion(
    string FieldCode,
    MatchCriterionMode Mode,
    MatchCriterionOperator Operator,
    IReadOnlyList<string> Values,
    decimal? Minimum,
    decimal? Maximum,
    decimal? Weight,
    MatchUnknownPolicy UnknownPolicy)
{
    public bool IsNegated => Mode == MatchCriterionMode.Excluded || Operator is MatchCriterionOperator.NotIn or MatchCriterionOperator.NotEquals;

    public bool IsHardCondition => Mode is MatchCriterionMode.MustHave or MatchCriterionMode.Excluded;
}
