using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Search.Tests;

public sealed class SearchValidationTests
{
    [Fact]
    public void AcceptsAValidBasicSearch()
    {
        IReadOnlyList<SearchFilter> filters = [SearchTestData.Range(SearchFieldCodes.Age, 25, 30), SearchTestData.Among(SearchFieldCodes.Religion, "Hindu", "Jain")];
        Assert.Empty(SearchFilterValidation.ListIssues(filters, SearchTestData.PlatformFields));
    }

    [Theory]
    [InlineData("SHOE_SIZE", SearchErrors.InvalidFilter)]
    [InlineData(SearchFieldCodes.Caste, SearchErrors.FieldDisabled)]
    public void RejectsUnknownAndDisabledFields(string fieldCode, string expectedCode)
    {
        var issues = SearchFilterValidation.ListIssues([SearchTestData.Among(fieldCode, "Anything")], SearchTestData.PlatformFields);
        Assert.Equal(expectedCode, issues.Single().Code);
    }

    [Fact]
    public void RejectsAnOperatorTheFieldDoesNotAllow()
    {
        var issues = SearchFilterValidation.ListIssues([new SearchFilter(SearchFieldCodes.Gender, SearchOperator.Between, [], 1, 2)], SearchTestData.PlatformFields);
        Assert.Equal(SearchErrors.InvalidOperator, issues.Single().Code);
    }

    [Fact]
    public void RejectsARangeThatStartsAfterItEnds()
    {
        var issues = SearchFilterValidation.ListIssues([SearchTestData.Range(SearchFieldCodes.Age, 40, 30)], SearchTestData.PlatformFields);
        Assert.Contains(issues, issue => issue.Code == SearchErrors.InvalidRange);
    }

    [Fact]
    public void RejectsValuesOutsideTheFixedOptions()
    {
        var issues = SearchFilterValidation.ListIssues([SearchTestData.Among(SearchFieldCodes.MaritalStatus, "AwaitingDivorce")], SearchTestData.PlatformFields);
        Assert.Equal(SearchErrors.InvalidValue, issues.Single().Code);
    }

    [Fact]
    public void ThrowsWithEveryIssueAsDetails()
    {
        var exception = Assert.Throws<BusinessRuleException>(() => SearchFilterValidation.EnsureValid([SearchTestData.Among("SHOE_SIZE", "9")], SearchTestData.PlatformFields));
        Assert.Equal(SearchErrors.InvalidFilter, exception.Code);
    }

    [Fact]
    public void HidesStaffOnlyFieldsFromMembers()
    {
        var memberFields = SearchFieldConfigurationRules.ForMembers(SearchTestData.PlatformFields);
        Assert.DoesNotContain(memberFields, field => field.Code == SearchFieldCodes.ProfileStatus);
    }
}
