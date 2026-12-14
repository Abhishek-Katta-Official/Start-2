using System.Net;
using Matrimony.Integrations.Abstractions.Notifications;

namespace Matrimony.Integrations.Notifications;

public static class ProviderFailureClassifier
{
    public static ProviderFailure InvalidRecipient { get; } = Permanent(ProviderFailureCodes.InvalidRecipient);

    public static ProviderFailure Classify(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.RequestTimeout or HttpStatusCode.GatewayTimeout => Transient(ProviderFailureCodes.Timeout),
        HttpStatusCode.TooManyRequests => Transient(ProviderFailureCodes.RateLimited),
        >= HttpStatusCode.InternalServerError => Transient(ProviderFailureCodes.ProviderUnavailable),
        _ => Permanent(ProviderFailureCodes.ProviderRejected),
    };

    public static ProviderFailure Classify(Exception exception) => exception switch
    {
        TimeoutException or TaskCanceledException => Transient(ProviderFailureCodes.Timeout),
        HttpRequestException { StatusCode: { } statusCode } => Classify(statusCode),
        HttpRequestException => Transient(ProviderFailureCodes.ProviderUnreachable),
        InvalidRecipientException => InvalidRecipient,
        _ => Transient(ProviderFailureCodes.UnexpectedError),
    };

    private static ProviderFailure Transient(string code) => new(NotificationFailureKind.Transient, code);

    private static ProviderFailure Permanent(string code) => new(NotificationFailureKind.Permanent, code);
}
