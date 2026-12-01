using Matrimony.Matching.Domain.Rules;
using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel;

namespace Matrimony.Matching.Tests;

public sealed class MatchScoringRulesTests
{
    [Fact]
    public void DefaultWeightsAddUpToOneHundred() => Assert.Equal(100, MatchWeights.Default.Total);

    [Fact]
    public void RejectsWeightAboveOneHundred() =>
        Assert.Throws<BusinessRuleException>(() => MatchScoringRules.EnsureValid(MatchWeights.Default with { Age = 120 }));

    [Fact]
    public void RejectsAllZeroWeights() =>
        Assert.Throws<BusinessRuleException>(() => MatchScoringRules.EnsureValid(new MatchWeights(0, 0, 0, 0, 0, 0, 0, 0, 0)));
}
