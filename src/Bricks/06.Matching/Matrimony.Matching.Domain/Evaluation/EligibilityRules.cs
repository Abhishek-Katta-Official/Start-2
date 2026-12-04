using Matrimony.Matching.Domain.Enums;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Evaluation;

public static class EligibilityRules
{
    public static EligibilityDecision Decide(IReadOnlyList<CriterionResult> results) =>
        Decide(ListBlocking(results), ListNeedingReview(results));

    private static EligibilityDecision Decide(IReadOnlyList<string> blocking, IReadOnlyList<string> review) =>
        blocking.Count > 0 ? new(MatchEligibility.NotEligible, blocking)
        : review.Count > 0 ? new(MatchEligibility.ReviewRequired, review)
        : new(MatchEligibility.Eligible, []);

    private static IReadOnlyList<string> ListBlocking(IReadOnlyList<CriterionResult> results) =>
        results.Where(result => result.IsHardCondition && result.Outcome == CriterionOutcome.NoMatch).Select(result => result.ReasonCode)
            .Concat(results.Where(IsUnknownExcluded).Select(result => ReasonCodes.For(result.FieldCode, ReasonCodes.UnknownExcluded)))
            .ToList();

    private static IReadOnlyList<string> ListNeedingReview(IReadOnlyList<CriterionResult> results) =>
        results.Where(result => result.IsMissingData && result.Mode is MatchCriterionMode.MustHave or MatchCriterionMode.Acceptable && result.UnknownPolicy == MatchUnknownPolicy.RequiresReview)
            .Select(result => ReasonCodes.For(result.FieldCode, ReasonCodes.UnknownNeedsReview))
            .ToList();

    private static bool IsUnknownExcluded(CriterionResult result) =>
        result.IsMissingData && result.Mode == MatchCriterionMode.MustHave && result.UnknownPolicy == MatchUnknownPolicy.Exclude;
}
