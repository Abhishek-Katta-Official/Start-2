using Matrimony.Matching.Domain.Enums;
using Matrimony.Matching.Domain.Evaluation;
using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel.Matching;
using static Matrimony.Matching.Tests.EvaluationTestData;

namespace Matrimony.Matching.Tests;

public sealed class MutualCompatibilityTests
{
    private static MatchPairEvaluation EvaluatePair(MatchPreferenceSnapshot bride, MatchPreferenceSnapshot groom) =>
        MatchPairEvaluator.Evaluate(new MatchParty(MatchTestData.Bride, bride), new MatchParty(MatchTestData.Groom, groom), MatchingAlgorithmCatalogue.Initial, CriterionEvaluatorRegistry.Default, Now);

    private static MatchPreferenceSnapshot BrideWants(params MatchCriterion[] criteria) => Preference(MatchTestData.MemberId, criteria);

    private static MatchPreferenceSnapshot GroomWants(params MatchCriterion[] criteria) => Preference(MatchTestData.CandidateId, criteria);

    [Fact]
    public void UsesEachMembersOwnPreferencesAndTheGeometricMean()
    {
        var pair = EvaluatePair(
            BrideWants(Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 90), Lookup(PreferenceFieldCodes.Smoking, MatchCriterionMode.Preferred, ["Occasionally"], 10)),
            GroomWants(Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 60), Lookup(PreferenceFieldCodes.Drinking, MatchCriterionMode.Preferred, ["Regularly"], 40)));
        Assert.Equal(90m, pair.Forward.Score);
        Assert.Equal(60m, pair.Reverse.Score);
        Assert.Equal(73.48m, pair.Mutual.Score);
        Assert.Equal(MutualMatchStatus.Completed, pair.Mutual.Status);
    }

    [Fact]
    public void OneIneligibleDirectionMakesTheMutualResultUnavailable()
    {
        var pair = EvaluatePair(
            BrideWants(Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 10)),
            GroomWants(Range(PreferenceFieldCodes.Age, MatchCriterionMode.MustHave, 20, 25), Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 10)));
        Assert.Equal((MatchEligibility.Eligible, MatchEligibility.NotEligible), (pair.Forward.Eligibility, pair.Reverse.Eligibility));
        Assert.Equal(new MutualMatch(null, MatchEligibility.NotEligible, MutualMatchStatus.NotAvailable), pair.Mutual);
    }

    [Fact]
    public void MissingPreferencesKeepTheDirectionalScoreButNoMutualScore()
    {
        var pair = EvaluatePair(BrideWants(Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 10)), MatchPreferenceSnapshot.Open(MatchTestData.CandidateId));
        Assert.Equal(100m, pair.Forward.Score);
        Assert.Equal(DirectionalEvaluationStatus.NoPreferences, pair.Reverse.Status);
        Assert.Equal(MutualMatchStatus.NotAvailable, pair.Mutual.Status);
    }

    [Fact]
    public void InsufficientDataInOneDirectionMakesMutualIncomplete()
    {
        var pair = EvaluatePair(
            BrideWants(Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 10)),
            GroomWants(Lookup(PreferenceFieldCodes.MaritalStatus, MatchCriterionMode.MustHave, ["NeverMarried"])));
        Assert.Equal(DirectionalEvaluationStatus.NotEnoughData, pair.Reverse.Status);
        Assert.Equal(new MutualMatch(null, MatchEligibility.Eligible, MutualMatchStatus.Incomplete), pair.Mutual);
    }

    [Fact]
    public void UsesOneCanonicalKeyForBothOrders()
    {
        Assert.Equal(MatchPairKey.Of(MatchTestData.MemberId, MatchTestData.CandidateId), MatchPairKey.Of(MatchTestData.CandidateId, MatchTestData.MemberId));
    }

    [Theory]
    [InlineData(95.0, "Very High")]
    [InlineData(74.99, "Moderate")]
    [InlineData(null, "Not available")]
    public void DescribesScoreBands(double? score, string label)
    {
        Assert.Equal(label, ScoreBands.Describe((decimal?)score));
    }
}
