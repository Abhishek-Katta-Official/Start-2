namespace Matrimony.Integrations.Notifications;

public static class ProviderFailureCodes
{
    public const string Timeout = "timeout";

    public const string RateLimited = "rate_limited";

    public const string ProviderUnavailable = "provider_unavailable";

    public const string ProviderUnreachable = "provider_unreachable";

    public const string ProviderRejected = "provider_rejected";

    public const string InvalidRecipient = "invalid_recipient";

    public const string UnexpectedError = "unexpected_error";
}
