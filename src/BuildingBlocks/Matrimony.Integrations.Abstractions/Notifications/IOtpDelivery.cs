namespace Matrimony.Integrations.Abstractions.Notifications;

public interface IOtpDelivery
{
    Task SendAsync(string phoneNumber, string code, TimeSpan validity, CancellationToken cancellationToken);
}
