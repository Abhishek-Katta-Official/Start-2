using Matrimony.Matching.Domain.Enums;

namespace Matrimony.Matching.Domain.Evaluation;

public sealed record MutualMatch(decimal? Score, MatchEligibility Eligibility, MutualMatchStatus Status);
