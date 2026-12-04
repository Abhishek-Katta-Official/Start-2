using Matrimony.Matching.Domain.Enums;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Evaluation;

public sealed record CriterionResult(
    string FieldCode,
    MatchCategory Category,
    MatchCriterionMode Mode,
    MatchCriterionOperator Operator,
    CriterionOutcome Outcome,
    decimal Weight,
    decimal? NormalizedScore,
    decimal? ScoreContribution,
    string ReasonCode,
    string EvaluatorVersion,
    bool IsSensitive,
    MatchUnknownPolicy UnknownPolicy)
{
    public bool IsScored => Mode == MatchCriterionMode.Preferred && Weight > 0;

    public bool IsCounted => IsScored && NormalizedScore is not null;

    public bool IsHardCondition => Mode is MatchCriterionMode.MustHave or MatchCriterionMode.Excluded;

    public bool IsMissingData => Outcome is CriterionOutcome.Unknown or CriterionOutcome.NotDisclosed;
}
