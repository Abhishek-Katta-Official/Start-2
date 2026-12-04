using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Tests;

public sealed class SearchContradictionTests
{
    [Fact]
    public void FlagsRangesThatDoNotOverlap()
    {
        var issues = SearchContradictionRules.ListIssues([SearchTestData.Range(SearchFieldCodes.Age, 30, 40), SearchTestData.Range(SearchFieldCodes.Age, 20, 25)]);
        Assert.Equal(SearchErrors.ContradictoryFilters, issues.Single().Code);
    }

    [Fact]
    public void FlagsIncludingAndExcludingTheSameValue()
    {
        var issues = SearchContradictionRules.ListIssues([SearchTestData.Among(SearchFieldCodes.Religion, "Hindu"), new SearchFilter(SearchFieldCodes.Religion, SearchOperator.NotIn, ["Hindu"])]);
        Assert.Single(issues);
    }

    [Fact]
    public void FlagsExistsWithNotExists()
    {
        IReadOnlyList<SearchFilter> filters = [new(SearchFieldCodes.City, SearchOperator.Exists, []), new(SearchFieldCodes.City, SearchOperator.NotExists, [])];
        Assert.True(SearchContradictionRules.IsContradictory(filters));
    }

    [Fact]
    public void AllowsOverlappingFiltersOnTheSameField()
    {
        var issues = SearchContradictionRules.ListIssues([SearchTestData.Among(SearchFieldCodes.Religion, "Hindu", "Jain"), new SearchFilter(SearchFieldCodes.Religion, SearchOperator.NotIn, ["Hindu"])]);
        Assert.Empty(issues);
    }
}
