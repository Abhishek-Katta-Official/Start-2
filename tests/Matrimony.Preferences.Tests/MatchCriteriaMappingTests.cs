using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Tests;

public sealed class MatchCriteriaMappingTests
{
    [Fact]
    public void PublishesModesOperatorsAndUnknownPolicies()
    {
        var criteria = PreferenceMatchRules.ListMatchCriteria([
            PreferenceTestData.List(PreferenceFieldCodes.Religion, PreferenceMatchMode.MustHave, "Hindu"),
            PreferenceTestData.List(PreferenceFieldCodes.Diet, PreferenceMatchMode.Preferred, "Vegetarian"),
            PreferenceTestData.NoPreference(PreferenceFieldCodes.Smoking),
        ]);
        Assert.Equal(2, criteria.Count);
        Assert.Equal((MatchCriterionMode.MustHave, MatchUnknownPolicy.Exclude), (criteria[0].Mode, criteria[0].UnknownPolicy));
        Assert.Equal((MatchCriterionMode.Preferred, MatchUnknownPolicy.Neutral), (criteria[1].Mode, criteria[1].UnknownPolicy));
    }
}
