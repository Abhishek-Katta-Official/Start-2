using Matrimony.Matching.Domain.Enums;

namespace Matrimony.Matching.Domain.Evaluation;

public sealed record DirectionalMatch(
    Guid SourceUserId,
    Guid CandidateUserId,
    int? PreferenceVersionNumber,
    int? ProfileVersionNumber,
    decimal? Score,
    decimal Coverage,
    MatchEligibility Eligibility,
    IReadOnlyList<string> EligibilityReasons,
    DirectionalEvaluationStatus Status,
    IReadOnlyList<CriterionResult> Criteria,
    string AlgorithmVersion,
    DateTimeOffset CalculatedAt)
{
    public MatchBreakdown Breakdown => MatchBreakdown.From(Criteria);
}
