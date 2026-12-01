using Matrimony.Matching.Domain.Rules;
using Matrimony.Matching.Domain.Scoring;

namespace Matrimony.Matching.Tests;

public sealed class CompatibilityScorerTests
{
    [Fact]
    public void ScoreEqualsSumOfAgeLocationAndCareerWeightsWhenOnlyThoseMatch()
    {
        var member = MatchTestData.Party(MatchTestData.Bride, MatchTestData.BridePreference);
        var candidate = MatchTestData.Party(MatchTestData.GroomMatchingOnlyAgeLocationAndCareer);
        var evaluation = CompatibilityScorer.Evaluate(member, candidate, MatchWeights.Default, true);
        Assert.Equal(45, evaluation.Score);
        Assert.Equal(["Age", "Location", "Career"], evaluation.MatchedCriteria);
        Assert.Equal(95, evaluation.MaxScore);
    }

    [Fact]
    public void ChangedLocationWeightChangesTheScore()
    {
        var member = MatchTestData.Party(MatchTestData.Bride, MatchTestData.BridePreference);
        var candidate = MatchTestData.Party(MatchTestData.GroomMatchingOnlyAgeLocationAndCareer);
        var evaluation = CompatibilityScorer.Evaluate(member, candidate, MatchWeights.Default with { Location = 40 }, true);
        Assert.Equal(70, evaluation.Score);
    }

    [Fact]
    public void IncludesHoroscopeWhenBothOptedInAndEnabled()
    {
        var member = MatchTestData.Party(MatchTestData.Bride with { HasHoroscopeOptIn = true, BirthStar = "Ashwini" });
        var candidate = MatchTestData.Party(MatchTestData.Groom with { HasHoroscopeOptIn = true, BirthStar = "Bharani" });
        var evaluation = CompatibilityScorer.Evaluate(member, candidate, MatchWeights.Default, true);
        Assert.Contains("Horoscope", evaluation.MatchedCriteria);
        Assert.Equal(100, evaluation.MaxScore);
    }

    [Fact]
    public void LeavesHoroscopeOutWhenOnlyOneMemberOptedIn()
    {
        var member = MatchTestData.Party(MatchTestData.Bride with { HasHoroscopeOptIn = true, BirthStar = "Ashwini" });
        var candidate = MatchTestData.Party(MatchTestData.Groom with { BirthStar = "Bharani" });
        var evaluation = CompatibilityScorer.Evaluate(member, candidate, MatchWeights.Default, true);
        Assert.DoesNotContain("Horoscope", evaluation.MatchedCriteria.Concat(evaluation.MissedCriteria));
    }

    [Fact]
    public void LeavesHoroscopeOutWhenTheTenantDisabledIt()
    {
        var member = MatchTestData.Party(MatchTestData.Bride with { HasHoroscopeOptIn = true, BirthStar = "Ashwini" });
        var candidate = MatchTestData.Party(MatchTestData.Groom with { HasHoroscopeOptIn = true, BirthStar = "Bharani" });
        var evaluation = CompatibilityScorer.Evaluate(member, candidate, MatchWeights.Default, false);
        Assert.Equal(95, evaluation.MaxScore);
    }

    [Fact]
    public void ScoresAreDeterministic()
    {
        var member = MatchTestData.Party(MatchTestData.Bride, MatchTestData.BridePreference);
        var candidate = MatchTestData.Party(MatchTestData.Groom);
        var first = CompatibilityScorer.Evaluate(member, candidate, MatchWeights.Default, true);
        var second = CompatibilityScorer.Evaluate(member, candidate, MatchWeights.Default, true);
        Assert.Equal(first.Score, second.Score);
        Assert.Equal(first.MatchedCriteria, second.MatchedCriteria);
    }
}
