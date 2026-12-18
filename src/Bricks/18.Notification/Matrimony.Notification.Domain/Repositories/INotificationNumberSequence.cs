namespace Matrimony.Notification.Domain.Repositories;

public interface INotificationNumberSequence
{
    Task<string> NextAsync(CancellationToken cancellationToken);
}
