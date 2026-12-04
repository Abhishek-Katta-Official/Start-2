using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Tests;

public sealed class PreferenceConflictTests
{
    [Fact]
    public void FindsExcludedAgeInsideMustHaveRange()
    {
        var criteria = new[] { PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.MustHave, 25, 30), PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.Excluded, 27, 27) };
        Assert.Contains(PreferenceConflictDetection.List(criteria), issue => issue.Code == "preferences.must_have_excluded");
    }

    [Fact]
    public void FindsCityBothRequiredAndExcluded()
    {
        var criteria = new[] { PreferenceTestData.List(PreferenceFieldCodes.PreferredCity, PreferenceMatchMode.MustHave, "Hyderabad"), PreferenceTestData.List(PreferenceFieldCodes.PreferredCity, PreferenceMatchMode.Excluded, "Hyderabad") };
        Assert.NotEmpty(PreferenceConflictDetection.List(criteria));
    }

    [Fact]
    public void RequiresReligionBeforeCommunity()
    {
        var criteria = new[] { PreferenceTestData.List("COMMUNITY", PreferenceMatchMode.Preferred, "Reddy") };
        Assert.Contains(PreferenceConflictDetection.List(criteria), issue => issue.Code == "preferences.parent_missing");
    }

    [Fact]
    public void AllowsSeparateRequiredAndExcludedValues()
    {
        var criteria = new[] { PreferenceTestData.List(PreferenceFieldCodes.PreferredCity, PreferenceMatchMode.MustHave, "Hyderabad"), PreferenceTestData.List(PreferenceFieldCodes.PreferredCity, PreferenceMatchMode.Excluded, "Chennai") };
        Assert.Empty(PreferenceConflictDetection.List(criteria));
    }

    [Fact]
    public void BlocksActivationWhenConflicting()
    {
        var preference = PreferenceTestData.Draft([.. PreferenceTestData.Basics(), PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.Excluded, 27, 27)]);
        Assert.Throws<SharedKernel.BusinessRuleException>(() => PreferenceActivationRules.Prepare(preference, PreferenceTestData.Fields, false));
    }
}
