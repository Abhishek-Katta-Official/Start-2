using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Search.Tests;

public sealed class PreferenceSearchFilterTests
{
    private static readonly MatchPreferenceSnapshot Preference = MatchPreferenceSnapshot.Open(Guid.NewGuid()) with
    {
        MinAge = 25,
        MaxAge = 30,
        Religions = ["Hindu"],
        Cities = ["Hyderabad"],
        MustHaves = [MustHaveCriteria.Age, MustHaveCriteria.Religion],
        Exclusions = [new MatchPreferenceExclusion("SMOKING", ["Regularly"])],
        VersionNumber = 3,
    };

    [Fact]
    public void LeavesGenderToTheSystemFilter() =>
        Assert.DoesNotContain(PreferenceSearchFilters.Build(Preference), filter => filter.FieldCode == SearchFieldCodes.Gender);

    [Fact]
    public void TurnsMustHavesIntoFiltersAndSkipsTheRest()
    {
        var codes = PreferenceSearchFilters.Build(Preference).Select(filter => filter.FieldCode).ToList();
        Assert.Equal([SearchFieldCodes.Age, SearchFieldCodes.Religion, SearchFieldCodes.Smoking], codes);
    }

    [Fact]
    public void ExcludesValuesButKeepsUnknownCandidates()
    {
        var exclusion = PreferenceSearchFilters.Build(Preference).Single(filter => filter.FieldCode == SearchFieldCodes.Smoking);
        Assert.Equal((SearchOperator.NotIn, true), (exclusion.Operator, exclusion.IncludeUnknown));
    }

    [Fact]
    public void DropsPreferenceValuesSearchDoesNotKnow()
    {
        var (usable, ignored) = SearchPlanRules.KeepUsable([SearchTestData.Among(SearchFieldCodes.MaritalStatus, "AwaitingDivorce")], SearchTestData.PlatformFields);
        Assert.Equal((0, 1), (usable.Count, ignored.Count));
    }
}
