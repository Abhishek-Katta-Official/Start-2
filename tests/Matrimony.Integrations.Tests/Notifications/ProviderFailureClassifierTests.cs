using System.Net;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Integrations.Notifications;

namespace Matrimony.Integrations.Tests.Notifications;

public sealed class ProviderFailureClassifierTests
{
    public static TheoryData<Exception, NotificationFailureKind, string> Exceptions => new()
    {
        { new TimeoutException(), NotificationFailureKind.Transient, ProviderFailureCodes.Timeout },
        { new TaskCanceledException(), NotificationFailureKind.Transient, ProviderFailureCodes.Timeout },
        { new HttpRequestException("down", null, HttpStatusCode.ServiceUnavailable), NotificationFailureKind.Transient, ProviderFailureCodes.ProviderUnavailable },
        { new HttpRequestException("slow down", null, HttpStatusCode.TooManyRequests), NotificationFailureKind.Transient, ProviderFailureCodes.RateLimited },
        { new HttpRequestException("bad", null, HttpStatusCode.BadRequest), NotificationFailureKind.Permanent, ProviderFailureCodes.ProviderRejected },
        { new HttpRequestException("no route"), NotificationFailureKind.Transient, ProviderFailureCodes.ProviderUnreachable },
        { new InvalidRecipientException("bad number"), NotificationFailureKind.Permanent, ProviderFailureCodes.InvalidRecipient },
        { new InvalidOperationException(), NotificationFailureKind.Transient, ProviderFailureCodes.UnexpectedError },
    };

    [Theory]
    [MemberData(nameof(Exceptions))]
    public void Classifies_exceptions(Exception exception, NotificationFailureKind kind, string code) =>
        Assert.Equal(new ProviderFailure(kind, code), ProviderFailureClassifier.Classify(exception));

    [Theory]
    [InlineData(HttpStatusCode.GatewayTimeout, NotificationFailureKind.Transient)]
    [InlineData(HttpStatusCode.InternalServerError, NotificationFailureKind.Transient)]
    [InlineData(HttpStatusCode.Unauthorized, NotificationFailureKind.Permanent)]
    [InlineData(HttpStatusCode.UnprocessableEntity, NotificationFailureKind.Permanent)]
    public void Classifies_status_codes(HttpStatusCode statusCode, NotificationFailureKind kind) =>
        Assert.Equal(kind, ProviderFailureClassifier.Classify(statusCode).Kind);

    [Fact]
    public void Builds_a_rejected_receipt()
    {
        var receipt = ProviderFailureClassifier.InvalidRecipient.ToReceipt("Log");

        Assert.Equal(new NotificationReceipt("Log", string.Empty, false, NotificationFailureKind.Permanent, ProviderFailureCodes.InvalidRecipient), receipt);
    }
}
