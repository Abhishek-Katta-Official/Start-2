using Matrimony.Integrations.Abstractions.Notifications;

namespace Matrimony.Integrations.Notifications;

public sealed class SmsOtpDelivery(INotificationDispatcher dispatcher) : IOtpDelivery
{
    public Task SendAsync(string phoneNumber, string code, TimeSpan validity, CancellationToken cancellationToken) =>
        dispatcher.DispatchAsync(
            new NotificationMessage(
                NotificationChannelKind.Sms,
                phoneNumber,
                NotificationTemplateCodes.SignInOtp,
                new Dictionary<string, string> { ["code"] = code, ["minutes"] = validity.TotalMinutes.ToString("0") }),
            cancellationToken);
}
