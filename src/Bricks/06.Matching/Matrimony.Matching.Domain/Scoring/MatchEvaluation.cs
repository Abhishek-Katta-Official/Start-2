namespace Matrimony.Matching.Domain.Scoring;

public sealed record MatchEvaluation(int Score, int MaxScore, IReadOnlyList<string> MatchedCriteria, IReadOnlyList<string> MissedCriteria)
{
    public static MatchEvaluation From(IReadOnlyList<DimensionResult> results, MatchWeights weights) =>
        new(
            results.Where(result => result.IsMatched).Sum(result => weights.WeightOf(result.Dimension)),
            results.Sum(result => weights.WeightOf(result.Dimension)),
            results.Where(result => result.IsMatched).Select(result => result.Dimension.ToString()).ToList(),
            results.Where(result => !result.IsMatched).Select(result => result.Dimension.ToString()).ToList());
}
