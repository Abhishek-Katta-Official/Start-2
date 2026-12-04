using Matrimony.Matching.Domain.Enums;

namespace Matrimony.Matching.Domain.Evaluation;

public sealed record CriterionVerdict(CriterionOutcome Outcome, decimal? NormalizedScore, string ReasonCode)
{
    public const decimal HalfCredit = 0.5m;

    public static CriterionVerdict Matched(string reasonCode) => new(CriterionOutcome.Match, 1m, reasonCode);

    public static CriterionVerdict Partial(string reasonCode) => new(CriterionOutcome.PartialMatch, HalfCredit, reasonCode);

    public static CriterionVerdict Missed(string reasonCode) => new(CriterionOutcome.NoMatch, 0m, reasonCode);

    public static CriterionVerdict Without(CriterionOutcome outcome, string reasonCode) => new(outcome, null, reasonCode);

    public CriterionVerdict HardenedFor(bool isHardCondition) =>
        isHardCondition && Outcome == CriterionOutcome.PartialMatch ? Missed(ReasonCode) : this;
}
