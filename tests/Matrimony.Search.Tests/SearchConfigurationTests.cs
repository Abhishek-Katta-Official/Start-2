using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Search.Tests;

public sealed class SearchConfigurationTests
{
    private static SearchFieldOverride Setting(string fieldCode, bool? enabled = null, IReadOnlyList<SearchOperator>? operators = null, string? label = null) =>
        new(fieldCode, label, null, null, null, enabled, operators, null, null);

    [Fact]
    public void LetsATenantRenameAndNarrowAField()
    {
        var tenant = Setting(SearchFieldCodes.Religion, operators: [SearchOperator.In], label: "Faith");
        var field = SearchFieldConfigurationRules.Resolve([[], [tenant]]).Single(field => field.Code == SearchFieldCodes.Religion);
        Assert.Equal(("Faith", SearchOperator.In), (field.Label, field.Operators.Single()));
    }

    [Fact]
    public void KeepsAPlatformDisabledFieldOffForTenants()
    {
        var field = SearchFieldConfigurationRules.Resolve([[], [Setting(SearchFieldCodes.Caste, enabled: true)]]).Single(field => field.Code == SearchFieldCodes.Caste);
        Assert.False(field.IsEnabled);
    }

    [Fact]
    public void LetsThePlatformEnableADefaultOffField()
    {
        var field = SearchFieldConfigurationRules.Resolve([[Setting(SearchFieldCodes.Caste, enabled: true)]]).Single(field => field.Code == SearchFieldCodes.Caste);
        Assert.True(field.IsEnabled);
    }

    [Fact]
    public void RejectsATenantTryingToWidenOperators()
    {
        var parent = SearchFieldConfigurationRules.Resolve([[Setting(SearchFieldCodes.City, operators: [SearchOperator.In])]]);
        var exception = Assert.Throws<BusinessRuleException>(() => SearchConfigurationValidator.Ensure([Setting(SearchFieldCodes.City, operators: [SearchOperator.Contains])], parent, false));
        Assert.Equal("search.configuration_rejected", exception.Code);
    }

    [Fact]
    public void RejectsUnknownAndRepeatedFields()
    {
        var exception = Assert.Throws<BusinessRuleException>(() => SearchConfigurationValidator.Ensure([Setting("SHOE_SIZE"), Setting(SearchFieldCodes.City), Setting(SearchFieldCodes.City)], SearchTestData.PlatformFields, true));
        Assert.Equal(2, exception.Details!.Count);
    }
}
