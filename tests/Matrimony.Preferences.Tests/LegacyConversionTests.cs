using Matrimony.Preferences.Domain.Criteria;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Tests;

public sealed class LegacyConversionTests
{
    private static readonly PartnerCriteria Flat = new(25, 30, 150, null, ["Hindu"], [], ["Hyderabad"], ["B.Tech"], ["NeverMarried"], [MustHaveCriteria.Age, MustHaveCriteria.City]);

    [Fact]
    public void RoundTripsFlatPreferences()
    {
        var flat = LegacyCriteriaConversion.ToFlat(LegacyCriteriaConversion.Merge([], Flat));
        Assert.Equal((25, 30, 150, "Hyderabad", 2), (flat.MinAge!.Value, flat.MaxAge!.Value, flat.MinHeightCm!.Value, flat.Cities.Single(), flat.ListMustHaves().Count));
    }

    [Fact]
    public void KeepsCriteriaTheFlatFormDoesNotKnow()
    {
        var diet = PreferenceTestData.List(PreferenceFieldCodes.Diet, PreferenceMatchMode.Preferred, "Vegetarian");
        Assert.Contains(LegacyCriteriaConversion.Merge([diet], Flat), criterion => criterion.Id == diet.Id);
    }

    [Fact]
    public void PublishesExclusionsToMatching()
    {
        var exclusion = PreferenceTestData.List(PreferenceFieldCodes.Smoking, PreferenceMatchMode.Excluded, "Regularly");
        Assert.Equal(PreferenceFieldCodes.Smoking, PreferenceMatchRules.ListExclusions([exclusion]).Single().FieldCode);
    }

    [Fact]
    public void TemplateNeverOverwritesExistingField()
    {
        var mine = PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.MustHave, 25, 30);
        var merged = PreferenceMatchRules.MergeTemplate([mine], [PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.Preferred, 20, 40), PreferenceTestData.List(PreferenceFieldCodes.Diet, PreferenceMatchMode.Preferred, "Vegan")]);
        Assert.Equal((2, 30m), (merged.Count, merged.Single(criterion => criterion.FieldCode == PreferenceFieldCodes.Age).Maximum!.Value));
    }
}
