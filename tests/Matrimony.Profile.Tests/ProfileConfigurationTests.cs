using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class ProfileConfigurationTests
{
    private static Domain.Values.EffectiveProfileField Field(IReadOnlyList<Domain.Values.EffectiveProfileField> fields, string code) => fields.Single(field => field.Code == code);

    [Fact]
    public void TenantLabelReplacesThePlatformLabel()
    {
        var fields = ProfileFieldConfigurationRules.Resolve([[], [Override("personal.heightCm") with { Label = "Height in cm", DisplayOrder = 3 }]]);
        Assert.Equal(("Height in cm", 3), (Field(fields, "personal.heightCm").Label, Field(fields, "personal.heightCm").DisplayOrder));
    }

    [Fact]
    public void BranchCannotMakeAFieldEditableThatTheTenantLocked()
    {
        var tenantLevel = ProfileFieldConfigurationRules.Resolve([[Override("family.familyType") with { Editable = false }]]);
        var error = Assert.Throws<BusinessRuleException>(() => ProfileConfigurationValidator.EnsureAllowed(tenantLevel, [Override("family.familyType") with { Editable = true }]));
        Assert.Equal("profile.configuration_rejected", error.Code);
    }

    [Fact]
    public void PrivateFieldsCannotBeShownToOtherMembers() =>
        Assert.Throws<BusinessRuleException>(() => ProfileConfigurationValidator.EnsureAllowed(DefaultFields, [Override("basic.dateOfBirth") with { PubliclyVisible = true }]));

    [Fact]
    public void ProtectedFieldsCannotBeHidden() =>
        Assert.Throws<BusinessRuleException>(() => ProfileConfigurationValidator.EnsureAllowed(DefaultFields, [Override("basic.gender") with { Visible = false }]));

    [Fact]
    public void RangesMustStayInsidePlatformLimits() =>
        Assert.Throws<BusinessRuleException>(() => ProfileConfigurationValidator.EnsureAllowed(DefaultFields, [Override("personal.heightCm") with { MinValue = 90 }]));

    [Fact]
    public void UnsafePatternsAreRejected() =>
        Assert.Throws<BusinessRuleException>(() => ProfileConfigurationValidator.EnsureAllowed(DefaultFields, [Override("basic.firstName") with { Pattern = "([a-z" }]));

    [Fact]
    public void LockedFieldsCannotBeChangedByTheMember()
    {
        var fields = ProfileFieldConfigurationRules.Resolve([[Override("personal.city") with { Editable = false }]]).Where(field => field.Section == Domain.Enums.ProfileSection.Personal).ToList();
        var errors = ProfileFieldValidation.ListErrors(fields, new Dictionary<string, object?> { ["personal.city"] = "Hyderabad" }, new Dictionary<string, object?> { ["personal.city"] = "Pune" }, canEditLockedFields: false);
        Assert.Contains(errors, error => error.StartsWith("personal.city"));
    }

    [Fact]
    public void StaffCanCorrectLockedFieldsWithinLimits()
    {
        var fields = ProfileFieldConfigurationRules.Resolve([[Override("personal.heightCm") with { Editable = false, MaxValue = 200 }]]);
        var errors = ProfileFieldValidation.ListErrors(fields, new Dictionary<string, object?> { ["personal.heightCm"] = 170 }, new Dictionary<string, object?> { ["personal.heightCm"] = 210 }, canEditLockedFields: true);
        Assert.Equal(["personal.heightCm: Height (cm) must be between 120 and 200."], errors);
    }

    [Fact]
    public void HidingAFieldKeepsItsStoredValueAndLeavesCompletionAlone()
    {
        var profile = CompleteProfile();
        var fields = ProfileFieldConfigurationRules.Resolve([[Override("personal.physicalStatus") with { Visible = false }]]);
        Assert.Empty(ProfileFieldValidation.ListErrors(fields, ProfileFieldValidation.ReadValues(profile, fields), ProfileFieldValidation.ReadValues(profile, fields), false));
    }
}
