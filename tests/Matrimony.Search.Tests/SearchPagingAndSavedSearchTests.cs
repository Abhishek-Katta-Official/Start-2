using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Search.Tests;

public sealed class SearchPagingAndSavedSearchTests
{
    private static SavedSearchDefinition Definition(string name = "Hyderabad doctors", AlertFrequency frequency = AlertFrequency.Daily) =>
        new(name, null, SearchMode.Advanced, [SearchTestData.Among(SearchFieldCodes.City, "Hyderabad")], SearchSort.RecentlyJoined, frequency);

    [Fact]
    public void UsesDefaultAndMaximumPageSizes()
    {
        Assert.Equal((20, 50), (SearchPagingRules.Normalize(null, null).PageSize, SearchPagingRules.Normalize(2, 500).PageSize));
    }

    [Fact]
    public void StopsPagingPastTheResultWindow()
    {
        Assert.Throws<BusinessRuleException>(() => SearchPagingRules.Normalize(51, 20));
    }

    [Fact]
    public void RequiresANameForSavedSearches()
    {
        var exception = Assert.Throws<BusinessRuleException>(() => SavedSearch.Create(Guid.NewGuid(), Guid.NewGuid(), Definition(" ")));
        Assert.Equal("search.invalid_saved_search", exception.Code);
    }

    [Fact]
    public void CannotPauseAnArchivedSearch()
    {
        var savedSearch = SavedSearch.Create(Guid.NewGuid(), Guid.NewGuid(), Definition());
        savedSearch.Archive();
        Assert.Throws<BusinessRuleException>(savedSearch.Pause);
    }

    [Fact]
    public void SendsDailyAlertsOncePerDay()
    {
        var now = SearchTestData.Now;
        Assert.Equal((true, false, true), (SavedSearchRules.IsDueForAlert(AlertFrequency.Daily, null, now), SavedSearchRules.IsDueForAlert(AlertFrequency.Daily, now.AddHours(-3), now), SavedSearchRules.IsDueForAlert(AlertFrequency.Daily, now.AddDays(-1), now)));
    }

    [Fact]
    public void NeverAlertsWhenAlertsAreOff()
    {
        Assert.False(SavedSearchRules.IsDueForAlert(AlertFrequency.None, null, SearchTestData.Now));
    }
}
