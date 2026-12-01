using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel;

namespace Matrimony.Matching.Domain.Rules;

public static class MatchScoringRules
{
    public static MatchWeights EnsureValid(MatchWeights weights)
    {
        if (weights.ListAll().Any(weight => weight is < 0 or > 100))
        {
            throw new BusinessRuleException("matching.invalid_weight", "Each weight must be between 0 and 100.");
        }
        return weights.Total > 0
            ? weights
            : throw new BusinessRuleException("matching.no_weights", "At least one weight must be above 0.");
    }

    public static int EnsureValidLimit(int limit) =>
        limit is >= 1 and <= 100
            ? limit
            : throw new BusinessRuleException("matching.invalid_limit", "Daily recommendations must be between 1 and 100.");
}
