using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Search.Tests;

public sealed class SearchGenderRuleTests
{
    private static readonly SearchFilter SystemFemale = new(SearchFieldCodes.Gender, SearchOperator.Equals, ["Female"], IsSystem: true);

    public static SearchContext Context(SearchActorKind kind, string? gender) =>
        new(Guid.NewGuid(), kind == SearchActorKind.Staff ? null : Guid.NewGuid(), kind, StaffScope.None, null, null, gender);

    [Theory]
    [InlineData("Male", "Female")]
    [InlineData("Female", "Male")]
    [InlineData("female", "Male")]
    [InlineData("Other", null)]
    [InlineData(null, null)]
    public void FindsTheOppositeGender(string? gender, string? expected) => Assert.Equal(expected, SearchGenderRules.OppositeOf(gender));

    [Theory]
    [InlineData(SearchActorKind.Member)]
    [InlineData(SearchActorKind.Delegate)]
    [InlineData(SearchActorKind.Matchmaker)]
    [InlineData(SearchActorKind.System)]
    public void AddsASystemFilterInEveryMemberContext(SearchActorKind kind)
    {
        var filter = SearchGenderRules.RequireSystemFilter(Context(kind, "Male"))!;
        Assert.Equal((SearchFieldCodes.Gender, "Female", true), (filter.FieldCode, filter.Values.Single(), filter.IsSystem));
    }

    [Fact]
    public void LeavesStaffSearchesWithoutAGenderDefault() => Assert.Null(SearchGenderRules.RequireSystemFilter(Context(SearchActorKind.Staff, null)));

    [Theory]
    [InlineData(null)]
    [InlineData("Other")]
    public void RefusesAMemberWithoutAUsableGender(string? gender)
    {
        var error = Assert.Throws<BusinessRuleException>(() => SearchGenderRules.RequireSystemFilter(Context(SearchActorKind.Member, gender)));
        Assert.Equal(SearchErrors.GenderRequired, error.Code);
    }

    [Fact]
    public void AcceptsAndDropsAManualFilterWithTheSameValue()
    {
        var locked = SearchGenderRules.Lock([new SearchFilter(SearchFieldCodes.Gender, SearchOperator.Equals, ["Female"]), SearchTestData.Among(SearchFieldCodes.City, "Hyderabad")], SystemFemale, false);
        Assert.Equal([SearchFieldCodes.City], locked.Select(filter => filter.FieldCode));
    }

    [Fact]
    public void RefusesAManualFilterWithADifferentValue()
    {
        var error = Assert.Throws<BusinessRuleException>(() => SearchGenderRules.Lock([SearchTestData.Among(SearchFieldCodes.Gender, "Male", "Female")], SystemFemale, false));
        Assert.Equal(SearchErrors.GenderLocked, error.Code);
    }

    [Fact]
    public void DropsAContradictingFilterFromStoredSearches()
    {
        var locked = SearchGenderRules.Lock([SearchTestData.Among(SearchFieldCodes.Gender, "Male")], SystemFemale, SearchGenderRules.DropsContradicting(SearchSource.Alert));
        Assert.Empty(locked);
    }

    [Fact]
    public void LetsStaffFilterGenderFreely()
    {
        var manual = new[] { SearchTestData.Among(SearchFieldCodes.Gender, "Male") };
        Assert.Equal((1, 0), (SearchGenderRules.Lock(manual, null, false).Count, SearchGenderRules.ListIssues(manual, null).Count));
    }

    [Fact]
    public void ReportsALockedIssueWhenValidating()
    {
        var issue = SearchGenderRules.ListIssues([new SearchFilter(SearchFieldCodes.Gender, SearchOperator.NotEquals, ["Female"])], SystemFemale).Single();
        Assert.Equal((SearchFieldCodes.Gender, SearchErrors.GenderLocked), (issue.FieldCode, issue.Code));
    }
}
