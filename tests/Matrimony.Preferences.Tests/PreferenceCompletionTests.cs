using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Tests;

public sealed class PreferenceCompletionTests
{
    [Fact]
    public void StartsAtZero() => Assert.Equal(0, PreferenceCompletion.Calculate([], PreferenceTestData.Fields));

    [Fact]
    public void CountsBasicSectionOnly() => Assert.Equal(31, PreferenceCompletion.Calculate(PreferenceTestData.Basics(), PreferenceTestData.Fields));

    [Fact]
    public void CountsNoPreferenceAsAnswered()
    {
        var criteria = PreferenceTestData.Basics().Append(PreferenceTestData.NoPreference(PreferenceFieldCodes.Religion)).ToList();
        Assert.True(PreferenceCompletion.Calculate(criteria, PreferenceTestData.Fields) > PreferenceCompletion.Calculate(PreferenceTestData.Basics(), PreferenceTestData.Fields));
    }

    [Fact]
    public void OptionalSectionNeverLowersCompletion()
    {
        var criteria = PreferenceTestData.Basics().Append(PreferenceTestData.List(PreferenceFieldCodes.Diet, PreferenceMatchMode.Preferred, "Vegetarian")).ToList();
        Assert.True(PreferenceCompletion.Calculate(criteria, PreferenceTestData.Fields) >= PreferenceCompletion.Calculate(PreferenceTestData.Basics(), PreferenceTestData.Fields));
    }

    [Fact]
    public void ListsMissingRequiredFields() =>
        Assert.Equal(2, PreferenceCompletion.ListMissingRequired([], PreferenceTestData.Fields).Count);
}
