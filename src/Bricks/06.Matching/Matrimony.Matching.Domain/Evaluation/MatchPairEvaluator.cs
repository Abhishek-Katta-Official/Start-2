using Matrimony.Matching.Domain.Scoring;

namespace Matrimony.Matching.Domain.Evaluation;

public static class MatchPairEvaluator
{
    public static MatchPairEvaluation Evaluate(MatchParty member, MatchParty candidate, MatchingAlgorithmDefinition algorithm, CriterionEvaluatorRegistry registry, DateTimeOffset calculatedAt) =>
        Assemble(
            member,
            candidate,
            DirectionalEvaluator.Evaluate(member.Preference, candidate.Profile, algorithm, registry, calculatedAt),
            DirectionalEvaluator.Evaluate(candidate.Preference, member.Profile, algorithm, registry, calculatedAt),
            algorithm,
            calculatedAt);

    private static MatchPairEvaluation Assemble(MatchParty member, MatchParty candidate, DirectionalMatch forward, DirectionalMatch reverse, MatchingAlgorithmDefinition algorithm, DateTimeOffset calculatedAt) =>
        new(MatchPairKey.Of(member.UserId, candidate.UserId), forward, reverse, MutualCompatibility.Combine(forward, reverse), algorithm.Version, calculatedAt);
}
