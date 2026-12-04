using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Tests;

public sealed class PreferenceChangeTests
{
    [Fact]
    public void NewMustHaveAfterPublishingNeedsConfirmation()
    {
        var preference = PreferenceTestData.Active(PreferenceTestData.Basics());
        preference.ReplaceCriteria([.. PreferenceTestData.Basics(), PreferenceTestData.List(PreferenceFieldCodes.Religion, PreferenceMatchMode.MustHave, "Hindu")], 0);
        Assert.Throws<BusinessRuleException>(() => PreferenceActivationRules.Prepare(preference, PreferenceTestData.Fields, false));
    }

    [Fact]
    public void WideningMustHaveRangeNeedsNoConfirmation()
    {
        var published = PreferenceTestData.Basics();
        var widened = published.Select(criterion => criterion.FieldCode == PreferenceFieldCodes.Age ? criterion with { Minimum = 23, Maximum = 32 } : criterion).ToList();
        Assert.Empty(PreferenceExclusionGrowth.ListIncreased(published, widened));
    }

    [Fact]
    public void StaffCannotChangeNonNegotiableCriterion()
    {
        var age = PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.MustHave, 25, 30) with { IsNegotiable = false };
        var changes = PreferenceCriteriaDiff.List([age], [age with { Maximum = 35 }]);
        Assert.Throws<BusinessRuleException>(() => PreferenceChangeRules.EnsureAllowed(changes, [age], PreferenceTestData.Fields, new PreferenceActor(Guid.CreateVersion7(), PreferenceChangeSource.Staff)));
    }

    [Fact]
    public void MemberCanChangeNonNegotiableCriterion()
    {
        var age = PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.MustHave, 25, 30) with { IsNegotiable = false };
        var changes = PreferenceCriteriaDiff.List([age], [age with { Maximum = 35 }]);
        PreferenceChangeRules.EnsureAllowed(changes, [age], PreferenceTestData.Fields, new PreferenceActor(Guid.CreateVersion7(), PreferenceChangeSource.Member));
    }

    [Fact]
    public void DiffListsAddedChangedAndRemoved()
    {
        var age = PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.MustHave, 25, 30);
        var height = PreferenceTestData.Range(PreferenceFieldCodes.Height, PreferenceMatchMode.Preferred, 150, 170);
        Assert.Equal(2, PreferenceCriteriaDiff.List([age, height], [age with { Maximum = 31 }]).Count);
    }
}
