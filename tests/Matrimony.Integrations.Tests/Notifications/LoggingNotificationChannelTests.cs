using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Integrations.Notifications;
using Matrimony.Integrations.Tests.Support;

namespace Matrimony.Integrations.Tests.Notifications;

public sealed class LoggingNotificationChannelTests
{
    private const string SecretCode = "482913";

    [Fact]
    public async Task Never_writes_a_value_to_the_log()
    {
        var entry = await SendAndCaptureAsync("9876543210");

        Assert.DoesNotContain(SecretCode, entry.Message);
        Assert.Contains(NotificationTemplateCodes.SignInOtp, entry.Message);
    }

    [Fact]
    public async Task Writes_only_the_masked_recipient()
    {
        var entry = await SendAndCaptureAsync("9876543210");

        Assert.DoesNotContain("9876543210", entry.Message);
        Assert.Contains("******3210", entry.Message);
    }

    [Fact]
    public async Task Refuses_an_undeliverable_recipient_as_a_permanent_failure()
    {
        var logger = new CapturingLogger<LoggingNotificationChannel>();

        var receipt = await new LoggingNotificationChannel(NotificationChannelKind.Email, logger).SendAsync(OtpMessage("no-at-sign"), CancellationToken.None);

        Assert.False(receipt.IsAccepted);
        Assert.Equal(NotificationFailureKind.Permanent, receipt.FailureKind);
        Assert.Equal(ProviderFailureCodes.InvalidRecipient, receipt.FailureCode);
        Assert.DoesNotContain(logger.Entries, entry => entry.Message.Contains(SecretCode));
    }

    private static async Task<CapturedLogEntry> SendAndCaptureAsync(string recipient)
    {
        var logger = new CapturingLogger<LoggingNotificationChannel>();
        var receipt = await new LoggingNotificationChannel(NotificationChannelKind.Sms, logger).SendAsync(OtpMessage(recipient), CancellationToken.None);
        Assert.True(receipt.IsAccepted);
        return Assert.Single(logger.Entries);
    }

    private static NotificationMessage OtpMessage(string recipient) =>
        new(NotificationChannelKind.Sms, recipient, NotificationTemplateCodes.SignInOtp, new Dictionary<string, string> { ["code"] = SecretCode, ["minutes"] = "5" });
}
