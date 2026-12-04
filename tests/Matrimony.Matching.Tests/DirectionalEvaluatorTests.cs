using Matrimony.Matching.Domain.Enums;
using Matrimony.Matching.Domain.Evaluation;
using Matrimony.SharedKernel.Matching;
using static Matrimony.Matching.Tests.EvaluationTestData;

namespace Matrimony.Matching.Tests;

public sealed class DirectionalEvaluatorTests
{
    private static MatchProfileSnapshot Candidate => MatchTestData.Groom with { Age = 27, HeightCm = 165, HighestEducation = "Masters", City = "Bengaluru", State = "Karnataka", Diet = "Vegetarian", VersionNumber = 7 };

    [Fact]
    public void ScoresWeightedPreferredCriteriaWithPartialLocation()
    {
        var result = Evaluate(
            Candidate with { Occupation = "Teacher" },
            Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 15),
            Lookup(PreferenceFieldCodes.EducationLevel, MatchCriterionMode.Preferred, ["Masters", "Doctorate"], 25),
            Lookup(PreferenceFieldCodes.PreferredCity, MatchCriterionMode.Preferred, ["Hyderabad"], 20),
            Lookup(PreferenceFieldCodes.PreferredState, MatchCriterionMode.Informational, ["Karnataka"]),
            Range(PreferenceFieldCodes.Height, MatchCriterionMode.Preferred, 155, 170, 15),
            Lookup(PreferenceFieldCodes.Occupation, MatchCriterionMode.Preferred, ["Engineer"], 25));
        Assert.Equal(65m, result.Score);
        Assert.Equal(100m, result.Coverage);
        Assert.Equal(new MatchBreakdown(3, 1, 1, 0), result.Breakdown);
    }

    [Fact]
    public void KeepsEligibilitySeparateFromAHighScore()
    {
        var result = Evaluate(Candidate, Range(PreferenceFieldCodes.Age, MatchCriterionMode.MustHave, 29, 32), Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 10));
        Assert.Equal(100m, result.Score);
        Assert.Equal(MatchEligibility.NotEligible, result.Eligibility);
        Assert.Contains("AGE_OUT_OF_RANGE", result.EligibilityReasons);
    }

    [Fact]
    public void TreatsNearMissOnMustHaveAsMismatchButOnPreferredAsPartial()
    {
        var mustHave = Evaluate(Candidate, Range(PreferenceFieldCodes.Age, MatchCriterionMode.MustHave, 28, 30));
        var preferred = Evaluate(Candidate, Range(PreferenceFieldCodes.Age, MatchCriterionMode.Preferred, 28, 30, 10));
        Assert.Equal(CriterionOutcome.NoMatch, mustHave.Criteria[0].Outcome);
        Assert.Equal(CriterionOutcome.PartialMatch, preferred.Criteria[0].Outcome);
        Assert.Equal(50m, preferred.Score);
    }

    [Fact]
    public void RejectsCandidateWithExcludedValue()
    {
        var result = Evaluate(Candidate with { Smoking = "Regularly" }, Lookup(PreferenceFieldCodes.Smoking, MatchCriterionMode.Excluded, ["Regularly"]));
        Assert.Equal(MatchEligibility.NotEligible, result.Eligibility);
        Assert.Equal("SMOKING_EXCLUDED_VALUE_PRESENT", result.Criteria[0].ReasonCode);
    }

    [Fact]
    public void NeverExcludesOnUnknownDataForAnExclusion()
    {
        var result = Evaluate(Candidate with { Smoking = null }, Lookup(PreferenceFieldCodes.Smoking, MatchCriterionMode.Excluded, ["Regularly"], policy: MatchUnknownPolicy.Exclude));
        Assert.Equal(CriterionOutcome.Unknown, result.Criteria[0].Outcome);
        Assert.Equal(MatchEligibility.Eligible, result.Eligibility);
    }

    [Fact]
    public void AcceptableCriteriaGiveNoScoreBonus()
    {
        var result = Evaluate(Candidate, Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Acceptable, ["Vegetarian"]), Lookup(PreferenceFieldCodes.MaritalStatus, MatchCriterionMode.Preferred, ["Divorced"], 10));
        Assert.Equal(CriterionOutcome.Match, result.Criteria[0].Outcome);
        Assert.Equal(0m, result.Score);
    }

    [Fact]
    public void InformationalAndUnsupportedCriteriaAreNotEvaluated()
    {
        var result = Evaluate(Candidate, Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Informational, ["Vegan"]), Range("ANNUAL_INCOME", MatchCriterionMode.Preferred, 1, 2, 10));
        Assert.All(result.Criteria, criterion => Assert.Equal(CriterionOutcome.NotEvaluated, criterion.Outcome));
        Assert.Equal(DirectionalEvaluationStatus.NotEnoughData, result.Status);
        Assert.Null(result.Score);
    }

    [Fact]
    public void DistinguishesUnknownFromNotDisclosed()
    {
        var result = Evaluate(
            Candidate with { Diet = null, Drinking = "PreferNotToSay" },
            Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 10),
            Lookup(PreferenceFieldCodes.Drinking, MatchCriterionMode.Preferred, ["Never"], 10),
            Lookup(PreferenceFieldCodes.MaritalStatus, MatchCriterionMode.Preferred, ["NeverMarried"], 10));
        Assert.Equal(CriterionOutcome.Unknown, result.Criteria[0].Outcome);
        Assert.Equal(CriterionOutcome.NotDisclosed, result.Criteria[1].Outcome);
        Assert.Equal(100m, result.Score);
        Assert.Equal(33.33m, result.Coverage);
        Assert.Equal(DirectionalEvaluationStatus.Incomplete, result.Status);
    }

    [Fact]
    public void CountsUnknownAsMismatchOnlyWhenThePolicySaysSo()
    {
        var result = Evaluate(Candidate with { Diet = null }, Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 10, MatchUnknownPolicy.AsMismatch), Lookup(PreferenceFieldCodes.MaritalStatus, MatchCriterionMode.Preferred, ["NeverMarried"], 10));
        Assert.Equal(CriterionOutcome.Unknown, result.Criteria[0].Outcome);
        Assert.Equal(50m, result.Score);
    }

    [Theory]
    [InlineData(MatchUnknownPolicy.RequiresReview, MatchEligibility.ReviewRequired)]
    [InlineData(MatchUnknownPolicy.Exclude, MatchEligibility.NotEligible)]
    [InlineData(MatchUnknownPolicy.Neutral, MatchEligibility.Eligible)]
    public void AppliesTheMissingDataPolicyToMustHaves(MatchUnknownPolicy policy, MatchEligibility expected)
    {
        var result = Evaluate(Candidate with { Religion = null }, Lookup(PreferenceFieldCodes.Religion, MatchCriterionMode.MustHave, ["Hindu"], policy: policy));
        Assert.Equal(expected, result.Eligibility);
        Assert.Equal(CriterionOutcome.Unknown, result.Criteria[0].Outcome);
    }

    [Fact]
    public void RanksEducationLevelsInsteadOfComparingText()
    {
        var phd = Evaluate(Candidate with { HighestEducation = "PhD" }, Lookup(PreferenceFieldCodes.EducationLevel, MatchCriterionMode.MustHave, ["Masters"]));
        var bachelors = Evaluate(Candidate with { HighestEducation = "B.Tech" }, Lookup(PreferenceFieldCodes.EducationLevel, MatchCriterionMode.Preferred, ["Masters"], 10));
        Assert.Equal(MatchEligibility.Eligible, phd.Eligibility);
        Assert.Equal(CriterionOutcome.PartialMatch, bachelors.Criteria[0].Outcome);
    }

    [Fact]
    public void RecordsVersionsAndAlgorithm()
    {
        var result = Evaluate(Candidate, Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 10));
        Assert.Equal((3, 7, MatchingAlgorithmCatalogue.InitialVersion), (result.PreferenceVersionNumber!.Value, result.ProfileVersionNumber!.Value, result.AlgorithmVersion));
    }

    [Fact]
    public void IsDeterministicForIdenticalInputs()
    {
        var criteria = new[] { Range(PreferenceFieldCodes.Height, MatchCriterionMode.Preferred, 160, 162, 10), Lookup(PreferenceFieldCodes.Diet, MatchCriterionMode.Preferred, ["Vegetarian"], 10) };
        Assert.Equal(Evaluate(Candidate, criteria).Criteria, Evaluate(Candidate, criteria).Criteria);
    }
}
