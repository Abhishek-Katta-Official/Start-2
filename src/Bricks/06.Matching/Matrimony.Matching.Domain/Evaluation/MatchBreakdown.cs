using Matrimony.Matching.Domain.Enums;

namespace Matrimony.Matching.Domain.Evaluation;

public sealed record MatchBreakdown(int Matched, int PartiallyMatched, int NotMatched, int Unknown)
{
    public static MatchBreakdown From(IReadOnlyList<CriterionResult> results) =>
        new(
            results.Count(result => result.Outcome == CriterionOutcome.Match),
            results.Count(result => result.Outcome == CriterionOutcome.PartialMatch),
            results.Count(result => result.Outcome == CriterionOutcome.NoMatch),
            results.Count(result => result.IsMissingData));
}
