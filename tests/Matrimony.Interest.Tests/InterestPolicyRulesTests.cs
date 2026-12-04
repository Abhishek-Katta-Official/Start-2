using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Tests;

public sealed class InterestPolicyRulesTests
{
    private static readonly InterestPolicySettings Platform = InterestPolicySettings.Default;

    [Fact]
    public void ALowerLevelCannotLoosenSafetyRules()
    {
        var narrowed = InterestPolicyRules.Narrow(Platform, Platform with { AllowReinterestAfterDecline = true, ReinterestCooldownDays = 1, PaidDailyRequests = 50 });
        Assert.Equal((false, 7, 10), (narrowed.AllowReinterestAfterDecline, narrowed.ReinterestCooldownDays, narrowed.PaidDailyRequests));
    }

    [Fact]
    public void ALowerLevelCanTighten()
    {
        var narrowed = InterestPolicyRules.Narrow(Platform, Platform with { PaidDailyRequests = 3, ReinterestCooldownDays = 30, AllowInformationRequest = false });
        Assert.Equal((3, 30, false), (narrowed.PaidDailyRequests, narrowed.ReinterestCooldownDays, narrowed.AllowInformationRequest));
    }

    [Fact]
    public void PublishingALooserTenantPolicyIsRefused()
    {
        Assert.Equal("interest.policy_weakens_parent", Assert.Throws<BusinessRuleException>(() => InterestPolicyRules.EnsureOnlyTightens(Platform, Platform with { MaximumPendingOutgoing = 100 })).Code);
    }

    [Fact]
    public void TheEffectivePolicyCombinesThePublishedLayers()
    {
        var tenant = InterestPolicy.CreateDraft(InterestPolicyScope.Tenant, Guid.NewGuid(), 2, Platform with { ExpirationDays = 10 }, null);
        var effective = InterestPolicyRules.Resolve(new InterestPolicyLayers(null, tenant, null));
        Assert.Equal((10, "P0.T2.B0"), (effective.Settings.ExpirationDays, effective.Version));
    }

    [Fact]
    public void OutOfRangeValuesAreReported()
    {
        var error = Assert.Throws<BusinessRuleException>(() => InterestPolicyRules.EnsureValid(Platform with { ExpirationDays = 1, ReminderDaysBeforeExpiry = 5 }));
        Assert.Equal(("interest.invalid_policy", 2), (error.Code, error.Details.Count));
    }

    [Fact]
    public void APublishedPolicyCannotBeChanged()
    {
        var policy = InterestPolicy.CreateDraft(InterestPolicyScope.Platform, null, 1, Platform, null);
        policy.Publish(Guid.NewGuid(), DateTimeOffset.UtcNow);
        Assert.Equal("interest.policy_not_draft", Assert.Throws<BusinessRuleException>(() => policy.Update(Platform, null)).Code);
    }
}
