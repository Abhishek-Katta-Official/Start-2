namespace Matrimony.SharedKernel.Matching;

public sealed record MatchScore(int Percent, IReadOnlyList<string> MatchedCriteria);
