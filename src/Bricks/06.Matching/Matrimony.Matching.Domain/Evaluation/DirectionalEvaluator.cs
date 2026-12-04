using Matrimony.Matching.Domain.Enums;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Evaluation;

public static class DirectionalEvaluator
{
    public static DirectionalMatch Evaluate(MatchPreferenceSnapshot preference, MatchProfileSnapshot candidate, MatchingAlgorithmDefinition algorithm, CriterionEvaluatorRegistry registry, DateTimeOffset calculatedAt) =>
        Assemble(
            preference,
            candidate,
            algorithm,
            preference.ListCriteria().Select(criterion => registry.Evaluate(criterion, candidate, preference.ListCriteria(), algorithm)).ToList(),
            calculatedAt);

    private static DirectionalMatch Assemble(MatchPreferenceSnapshot preference, MatchProfileSnapshot candidate, MatchingAlgorithmDefinition algorithm, IReadOnlyList<CriterionResult> results, DateTimeOffset calculatedAt) =>
        Assemble(preference, candidate, algorithm, results, ScoreCalculator.Calculate(results), EligibilityRules.Decide(results), calculatedAt);

    private static DirectionalMatch Assemble(MatchPreferenceSnapshot preference, MatchProfileSnapshot candidate, MatchingAlgorithmDefinition algorithm, IReadOnlyList<CriterionResult> results, DirectionalScore score, EligibilityDecision decision, DateTimeOffset calculatedAt) =>
        new(
            preference.UserId,
            candidate.UserId,
            preference.VersionNumber,
            candidate.VersionNumber,
            score.Score,
            score.Coverage,
            results.Count == 0 ? MatchEligibility.Unknown : decision.Eligibility,
            decision.Reasons,
            StatusOf(results, score, algorithm),
            results,
            algorithm.Version,
            calculatedAt);

    private static DirectionalEvaluationStatus StatusOf(IReadOnlyList<CriterionResult> results, DirectionalScore score, MatchingAlgorithmDefinition algorithm) =>
        results.Count == 0 ? DirectionalEvaluationStatus.NoPreferences
        : score.Score is null ? DirectionalEvaluationStatus.NotEnoughData
        : score.Coverage < algorithm.MinimumCoverage ? DirectionalEvaluationStatus.Incomplete
        : DirectionalEvaluationStatus.Completed;
}
