using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel;
using static Matrimony.Member.Tests.MemberTestData;

namespace Matrimony.Member.Tests;

public sealed class MemberNumberAndConfigurationTests
{
    [Theory]
    [InlineData("MBR", 1, 6, SequenceResetPeriod.Never, "MBR-000001")]
    [InlineData("HYD-MBR", 42, 6, SequenceResetPeriod.Never, "HYD-MBR-000042")]
    [InlineData("KRM-MBR", 7, 4, SequenceResetPeriod.Yearly, "KRM-MBR-2026-0007")]
    public void MemberNumbersFollowTheSequenceFormat(string prefix, long value, int length, SequenceResetPeriod reset, string expected) =>
        Assert.Equal(expected, MemberNumberFormatter.Format(prefix, value, length, reset, Now));

    [Fact]
    public void SequencesRejectAnInvalidLength() =>
        Assert.Equal("member.sequence_invalid", Assert.Throws<BusinessRuleException>(() => MemberNumberSequence.Create(null, null, "MBR", 0, SequenceResetPeriod.Never)).Code);

    [Fact]
    public void TenantLabelsOverridePlatformDefaultsAndBranchLabelsOverrideTenants()
    {
        var tenant = Setting(ConfigurationScope.Tenant, "registrationChannel", "How they joined");
        var branch = Setting(ConfigurationScope.Branch, "registrationChannel", "Walk-in desk");
        var fields = FieldConfigurationRules.Resolve([[], [tenant], [branch]]);
        Assert.Equal("Walk-in desk", fields.Single(field => field.PropertyName == "registrationChannel").Label);
    }

    [Fact]
    public void LowerLevelsCannotMakeALockedFieldEditableOrOptional()
    {
        var platform = Setting(ConfigurationScope.Platform, "externalMemberReference", null, editable: false, required: true);
        var tenant = Setting(ConfigurationScope.Tenant, "externalMemberReference", null, editable: true, required: false);
        var field = FieldConfigurationRules.Resolve([[platform], [tenant], []]).Single(item => item.PropertyName == "externalMemberReference");
        Assert.Equal((false, true), (field.Editable, field.Required));
    }

    [Fact]
    public void MemberNumberCannotBeMadeEditable() =>
        Assert.Equal("member.field_protected", Assert.Throws<BusinessRuleException>(() => FieldConfigurationRules.EnsureAllowed(MemberFieldCatalogue.Require("memberNumber"), null, true)).Code);

    [Fact]
    public void UnknownFieldsAreRejected() =>
        Assert.Equal("member.field_unknown", Assert.Throws<BusinessRuleException>(() => MemberFieldCatalogue.Require("dateOfBirth")).Code);

    [Fact]
    public void BureauRegistrationsDoNotRequireOnlineConsentButOthersStartActive() =>
        Assert.Equal((MemberAccountStatus.Active, MemberAccountStatus.Pending, MemberType.BureauCreated), (RegistrationPolicy.InitialStatus(RegistrationChannel.Web), RegistrationPolicy.InitialStatus(RegistrationChannel.Import), RegistrationPolicy.MemberTypeFor(RegistrationKind.BureauAssisted)));

    private static MemberFieldSetting Setting(ConfigurationScope scope, string property, string? label, bool? editable = null, bool? required = null)
    {
        var setting = MemberFieldSetting.Create(scope, scope == ConfigurationScope.Platform ? null : Guid.NewGuid(), property);
        setting.Change(label, null, null, null, null, editable, required);
        return setting;
    }
}
