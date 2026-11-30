namespace Matrimony.Profile.Models.ValueObjects;

public sealed record MatchEvaluation(int? Score, IReadOnlyList<string> MatchedCriteria);
