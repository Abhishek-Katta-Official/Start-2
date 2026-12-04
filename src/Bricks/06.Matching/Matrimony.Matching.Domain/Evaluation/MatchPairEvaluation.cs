namespace Matrimony.Matching.Domain.Evaluation;

public sealed record MatchPairEvaluation(MatchPairKey Pair, DirectionalMatch Forward, DirectionalMatch Reverse, MutualMatch Mutual, string AlgorithmVersion, DateTimeOffset CalculatedAt);
