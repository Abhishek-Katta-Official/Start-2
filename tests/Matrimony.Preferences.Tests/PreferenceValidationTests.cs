using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Tests;

public sealed class PreferenceValidationTests
{
    [Fact]
    public void AcceptsValidAgeRange()
    {
        var criterion = PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.MustHave, 25, 30);
        Assert.Empty(PreferenceCriterionValidation.ListIssues(criterion, PreferenceTestData.Field(PreferenceTestData.Fields, PreferenceFieldCodes.Age)));
    }

    [Fact]
    public void RejectsMinimumAgeAboveMaximum()
    {
        var criterion = PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.MustHave, 30, 24);
        Assert.Contains(PreferenceCriterionValidation.ListIssues(criterion, PreferenceTestData.Field(PreferenceTestData.Fields, PreferenceFieldCodes.Age)), issue => issue.Message.Contains("minimum greater"));
    }

    [Fact]
    public void RejectsAgeOutsidePlatformLimits()
    {
        var criterion = PreferenceTestData.Range(PreferenceFieldCodes.Age, PreferenceMatchMode.Preferred, 16, 30);
        Assert.NotEmpty(PreferenceCriterionValidation.ListIssues(criterion, PreferenceTestData.Field(PreferenceTestData.Fields, PreferenceFieldCodes.Age)));
    }

    [Fact]
    public void RejectsUnknownLookupOption()
    {
        var criterion = PreferenceTestData.List(PreferenceFieldCodes.MaritalStatus, PreferenceMatchMode.MustHave, "Engaged");
        Assert.Contains(PreferenceCriterionValidation.ListIssues(criterion, PreferenceTestData.Field(PreferenceTestData.Fields, PreferenceFieldCodes.MaritalStatus)), issue => issue.Message.Contains("not allowed"));
    }

    [Fact]
    public void RejectsUnsupportedOperator()
    {
        var criterion = PreferenceTestData.List(PreferenceFieldCodes.Age, PreferenceMatchMode.Preferred, "25");
        Assert.NotEmpty(PreferenceCriterionValidation.ListIssues(criterion, PreferenceTestData.Field(PreferenceTestData.Fields, PreferenceFieldCodes.Age)));
    }

    [Fact]
    public void RejectsHoroscopeCriteriaWhileTurnedOff()
    {
        var criterion = PreferenceTestData.List("RASHI", PreferenceMatchMode.Preferred, "Mesha");
        Assert.Contains(PreferenceCriterionValidation.ListIssues(criterion, PreferenceTestData.Field(PreferenceTestData.Fields, "RASHI")), issue => issue.Code == "preferences.field_disabled");
    }

    [Fact]
    public void AcceptsExplicitNoPreference()
    {
        var criterion = PreferenceTestData.NoPreference(PreferenceFieldCodes.Religion);
        Assert.Empty(PreferenceCriterionValidation.ListIssues(criterion, PreferenceTestData.Field(PreferenceTestData.Fields, PreferenceFieldCodes.Religion)));
    }

    [Fact]
    public void RequiresCurrencyForIncome()
    {
        var criterion = PreferenceTestData.Range("ANNUAL_INCOME", PreferenceMatchMode.Preferred, 800000, 1500000);
        Assert.Contains(PreferenceCriterionValidation.ListIssues(criterion, PreferenceTestData.Field(PreferenceTestData.Fields, "ANNUAL_INCOME")), issue => issue.Message.Contains("currency"));
    }
}
