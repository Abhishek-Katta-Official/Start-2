using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Tests;

public sealed class PreferenceConfigurationTests
{
    [Fact]
    public void TenantLabelIsApplied()
    {
        var fields = PreferenceFieldConfigurationRules.Resolve([[], [PreferenceTestData.Override(PreferenceFieldCodes.Height) with { Label = "Height range" }]]);
        Assert.Equal("Height range", PreferenceTestData.Field(fields, PreferenceFieldCodes.Height).Label);
    }

    [Fact]
    public void BranchCannotTurnOnWhatTenantTurnedOff()
    {
        var tenant = PreferenceFieldConfigurationRules.Resolve([[PreferenceTestData.Override(PreferenceFieldCodes.Diet) with { Enabled = false }]]);
        Assert.NotEmpty(PreferenceConfigurationValidator.ListViolations([PreferenceTestData.Override(PreferenceFieldCodes.Diet) with { Enabled = true }], tenant));
    }

    [Fact]
    public void PlatformFieldCannotBeTurnedOff() =>
        Assert.NotEmpty(PreferenceConfigurationValidator.ListViolations([PreferenceTestData.Override(PreferenceFieldCodes.Age) with { Enabled = false }], PreferenceTestData.Fields));

    [Fact]
    public void ModesCanOnlyNarrow()
    {
        var narrowed = PreferenceFieldConfigurationRules.Resolve([[PreferenceTestData.Override(PreferenceFieldCodes.Height) with { Modes = [PreferenceMatchMode.Preferred] }]]);
        Assert.NotEmpty(PreferenceConfigurationValidator.ListViolations([PreferenceTestData.Override(PreferenceFieldCodes.Height) with { Modes = [PreferenceMatchMode.MustHave] }], narrowed));
    }

    [Fact]
    public void RangeMustStayWithinPlatformBounds() =>
        Assert.NotEmpty(PreferenceConfigurationValidator.ListViolations([PreferenceTestData.Override(PreferenceFieldCodes.Age) with { MinValue = 10 }], PreferenceTestData.Fields));

    [Fact]
    public void HoroscopeCanBeSwitchedOnByPlatform()
    {
        var fields = PreferenceFieldConfigurationRules.Resolve([[PreferenceTestData.Override("RASHI") with { Enabled = true, Visible = true }]]);
        Assert.True(PreferenceTestData.Field(fields, "RASHI").IsAvailable);
    }
}
