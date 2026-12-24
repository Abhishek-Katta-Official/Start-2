namespace Matrimony.Notification.Domain.Rules;

public static class DeliveryFailureCodes
{
    public const string ProviderUnavailable = "provider_unavailable";

    public const string RateLimited = "rate_limited";

    public const string InvalidRecipient = "invalid_recipient";

    public const string Rejected = "rejected";

    public const string MaxAttempts = "max_attempts";

    public const string ConsentMissing = "consent_missing";

    public const string PreferenceOff = "preference_off";

    public const string RateCapped = "rate_capped";
}
