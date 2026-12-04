using Matrimony.Matching.Domain.Enums;

namespace Matrimony.Matching.Domain.Evaluation;

public static class MutualCompatibility
{
    public static MutualMatch Combine(DirectionalMatch forward, DirectionalMatch reverse) =>
        Combine(forward, reverse, CombineEligibility(forward.Eligibility, reverse.Eligibility));

    public static MatchEligibility CombineEligibility(MatchEligibility first, MatchEligibility second) =>
        first == MatchEligibility.NotEligible || second == MatchEligibility.NotEligible ? MatchEligibility.NotEligible
        : first == MatchEligibility.ReviewRequired || second == MatchEligibility.ReviewRequired ? MatchEligibility.ReviewRequired
        : first == MatchEligibility.Unknown || second == MatchEligibility.Unknown ? MatchEligibility.Unknown
        : MatchEligibility.Eligible;

    private static MutualMatch Combine(DirectionalMatch forward, DirectionalMatch reverse, MatchEligibility eligibility) =>
        StatusOf(forward, reverse, eligibility) is var status && status == MutualMatchStatus.Completed
            ? new(ScoreCalculator.CombineMutually(forward.Score!.Value, reverse.Score!.Value), eligibility, status)
            : new(null, eligibility, status);

    private static MutualMatchStatus StatusOf(DirectionalMatch forward, DirectionalMatch reverse, MatchEligibility eligibility) =>
        forward.Status == DirectionalEvaluationStatus.NoPreferences || reverse.Status == DirectionalEvaluationStatus.NoPreferences || eligibility == MatchEligibility.NotEligible
            ? MutualMatchStatus.NotAvailable
            : forward.Status == DirectionalEvaluationStatus.Completed && reverse.Status == DirectionalEvaluationStatus.Completed
                ? MutualMatchStatus.Completed
                : MutualMatchStatus.Incomplete;
}
