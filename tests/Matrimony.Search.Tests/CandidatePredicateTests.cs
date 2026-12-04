using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Tests;

public sealed class CandidatePredicateTests
{
    [Fact]
    public void MatchesAnyOfTheValuesWithinAField()
    {
        var filter = SearchTestData.Among(SearchFieldCodes.City, "Bengaluru", "Hyderabad");
        Assert.True(SearchTestData.Matches(filter, SearchTestData.Document(SearchTestData.Facts(city: "Hyderabad"))));
    }

    [Fact]
    public void LeavesOutUnknownValuesUnlessAsked()
    {
        var unknown = SearchTestData.Document(SearchTestData.Facts(religion: null));
        var filter = SearchTestData.Among(SearchFieldCodes.Religion, "Hindu");
        Assert.Equal((false, true), (SearchTestData.Matches(filter, unknown), SearchTestData.Matches(filter with { IncludeUnknown = true }, unknown)));
    }

    [Fact]
    public void ExcludesListedValues()
    {
        var filter = new SearchFilter(SearchFieldCodes.Religion, SearchOperator.NotIn, ["Hindu"]);
        Assert.Equal((false, true), (SearchTestData.Matches(filter, SearchTestData.Document(SearchTestData.Facts())), SearchTestData.Matches(filter, SearchTestData.Document(SearchTestData.Facts(religion: "Jain")))));
    }

    [Theory]
    [InlineData(1998, 12, 5, true)]
    [InlineData(1998, 12, 6, false)]
    [InlineData(1991, 12, 6, true)]
    [InlineData(1991, 12, 5, false)]
    public void TreatsAgeBoundsAsInclusive(int year, int month, int day, bool expected)
    {
        var document = SearchTestData.Document(SearchTestData.Facts(dateOfBirth: new DateOnly(year, month, day)));
        Assert.Equal(expected, SearchTestData.Matches(SearchTestData.Range(SearchFieldCodes.Age, 28, 34), document));
    }

    [Fact]
    public void FiltersHeightWithinARange()
    {
        var filter = SearchTestData.Range(SearchFieldCodes.Height, 160, 170);
        Assert.Equal((true, false), (SearchTestData.Matches(filter, SearchTestData.Document(SearchTestData.Facts(heightCm: 170))), SearchTestData.Matches(filter, SearchTestData.Document(SearchTestData.Facts(heightCm: 171)))));
    }

    [Fact]
    public void KeepsUnknownHeightWhenAsked()
    {
        var filter = SearchTestData.Range(SearchFieldCodes.Height, 160, 170, includeUnknown: true);
        Assert.True(SearchTestData.Matches(filter, SearchTestData.Document(SearchTestData.Facts(heightCm: null))));
    }

    [Fact]
    public void HidesSuspendedMembersAndUnpublishedProfiles()
    {
        var suspended = SearchTestData.Document(SearchTestData.Facts(), memberStatus: "Suspended");
        var draft = SearchTestData.Document(SearchTestData.Facts(), profileStatus: "Draft");
        Assert.Equal((false, false, true), (suspended.IsDiscoverable, draft.IsDiscoverable, SearchTestData.Document(SearchTestData.Facts()).IsDiscoverable));
    }
}
