using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel;
using static Matrimony.PrivacySafety.Tests.PrivacySafetyTestData;

namespace Matrimony.PrivacySafety.Tests;

public sealed class ConsentTests
{
    [Fact]
    public void A_purpose_code_is_normalized_and_starts_at_text_version_one()
    {
        var purpose = Purpose();

        Assert.Equal(("MARKETING_EMAIL", 1), (purpose.Code, purpose.CurrentTextVersion));
        Assert.Equal([ConsentCaptureChannel.Web, ConsentCaptureChannel.Mobile], purpose.ListAllowedChannels());
    }

    [Fact]
    public void Capturing_through_a_channel_the_purpose_does_not_allow_is_rejected()
    {
        var error = Assert.Throws<BusinessRuleException>(() => ConsentRules.EnsureCanCapture(Purpose(), true, ConsentCaptureChannel.Branch, Now));

        Assert.Equal("privacy_safety.channel_not_allowed", error.Code);
    }

    [Fact]
    public void A_required_purpose_cannot_be_refused_or_withdrawn()
    {
        var purpose = Purpose(isRequired: true);

        Assert.Equal("privacy_safety.consent_required", Assert.Throws<BusinessRuleException>(() => ConsentRules.EnsureCanCapture(purpose, false, ConsentCaptureChannel.Web, Now)).Code);
        Assert.Equal("privacy_safety.consent_required", Assert.Throws<BusinessRuleException>(() => ConsentRules.EnsureCanWithdraw(purpose, GrantedRecord(), Now)).Code);
    }

    [Fact]
    public void A_granted_consent_with_validity_expires_and_reads_as_expired()
    {
        var record = GrantedRecord(validityDays: 30);

        Assert.True(record.IsActiveOn(Now.AddDays(29)));
        Assert.False(record.IsActiveOn(Now.AddDays(30)));
        Assert.Equal(ConsentStatus.Expired, record.ReadStatusOn(Now.AddDays(31)));
    }

    [Fact]
    public void Withdrawing_keeps_the_original_evidence_and_stops_the_consent()
    {
        var record = GrantedRecord();

        ConsentRules.EnsureCanWithdraw(Purpose(), record, Now);
        record.Withdraw(Now.AddDays(1));
        Assert.Equal((ConsentStatus.Withdrawn, Now, 1), (record.Status, record.CapturedOn, record.TextVersion));
        Assert.False(record.IsActiveOn(Now.AddDays(2)));
    }
}
