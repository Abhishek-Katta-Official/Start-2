using Matrimony.Matching.Domain.Enums;

namespace Matrimony.Matching.Domain.Evaluation;

public sealed record EligibilityDecision(MatchEligibility Eligibility, IReadOnlyList<string> Reasons);
