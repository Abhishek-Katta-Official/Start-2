using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Rules;

public static class ConsentRules
{
    public const int MaximumWordingLength = 8000;

    public static void EnsureCanCapture(ConsentPurpose purpose, bool isGranted, ConsentCaptureChannel channel, DateTimeOffset now)
    {
        if (!purpose.IsEffectiveOn(now)) throw PrivacySafetyErrors.Invalid("purpose_inactive", "This consent purpose is not in effect.");
        if (!purpose.ListAllowedChannels().Contains(channel)) throw PrivacySafetyErrors.Invalid("channel_not_allowed", $"Consent for {purpose.Name} can't be captured through {channel}.");
        if (purpose.IsRequired && !isGranted) throw PrivacySafetyErrors.Invalid("consent_required", $"{purpose.Name} is required to use the service; close your account instead of refusing it.");
    }

    public static void EnsureCanWithdraw(ConsentPurpose purpose, ConsentRecord record, DateTimeOffset now)
    {
        if (purpose.IsRequired) throw PrivacySafetyErrors.Invalid("consent_required", $"{purpose.Name} can't be withdrawn while the account is open.");
        if (!record.IsActiveOn(now)) throw PrivacySafetyErrors.InvalidTransition(record.ReadStatusOn(now).ToString(), nameof(ConsentStatus.Withdrawn));
    }

    public static void EnsureWording(string? wording)
    {
        if (string.IsNullOrWhiteSpace(wording) || wording.Length > MaximumWordingLength) throw PrivacySafetyErrors.Invalid("invalid_wording", $"Consent wording must have 1 to {MaximumWordingLength} characters.");
    }
}
