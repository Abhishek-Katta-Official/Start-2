using Matrimony.Matching.Domain.Evaluation;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Tests;

public static class EvaluationTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 5, 0, 0, 0, TimeSpan.Zero);

    public static MatchCriterion Range(string fieldCode, MatchCriterionMode mode, decimal minimum, decimal maximum, decimal? weight = null, MatchUnknownPolicy policy = MatchUnknownPolicy.Neutral) =>
        new(fieldCode, mode, MatchCriterionOperator.Between, [], minimum, maximum, weight, policy);

    public static MatchCriterion Lookup(string fieldCode, MatchCriterionMode mode, IReadOnlyList<string> values, decimal? weight = null, MatchUnknownPolicy policy = MatchUnknownPolicy.Neutral) =>
        new(fieldCode, mode, MatchCriterionOperator.In, values, null, null, weight, policy);

    public static MatchPreferenceSnapshot Preference(Guid userId, params MatchCriterion[] criteria) =>
        MatchPreferenceSnapshot.Open(userId) with { Criteria = criteria, VersionNumber = 3 };

    public static DirectionalMatch Evaluate(MatchProfileSnapshot candidate, params MatchCriterion[] criteria) =>
        DirectionalEvaluator.Evaluate(Preference(MatchTestData.MemberId, criteria), candidate, MatchingAlgorithmCatalogue.Initial, CriterionEvaluatorRegistry.Default, Now);
}
