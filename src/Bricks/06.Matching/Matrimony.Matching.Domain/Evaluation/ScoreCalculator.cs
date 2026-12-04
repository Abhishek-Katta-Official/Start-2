namespace Matrimony.Matching.Domain.Evaluation;

public static class ScoreCalculator
{
    public static DirectionalScore Calculate(IReadOnlyList<CriterionResult> results) =>
        Calculate(
            results.Where(result => result.IsScored).Sum(result => result.Weight),
            results.Where(result => result.IsCounted).Sum(result => result.Weight),
            results.Where(result => result.IsCounted).Sum(result => result.ScoreContribution ?? 0m));

    public static decimal CombineMutually(decimal first, decimal second) =>
        Math.Round((decimal)Math.Sqrt((double)(first * second)), 2);

    private static DirectionalScore Calculate(decimal totalWeight, decimal applicableWeight, decimal earnedWeight) =>
        new(
            applicableWeight == 0 ? null : Math.Round(earnedWeight / applicableWeight * 100m, 2),
            totalWeight == 0 ? 0m : Math.Round(applicableWeight / totalWeight * 100m, 2));
}
