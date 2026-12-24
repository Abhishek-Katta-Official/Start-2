namespace Matrimony.SharedKernel.Notifications;

public interface INotificationReadMarker
{
    Task MarkGroupReadAsync(Guid recipientUserId, string typeCode, string groupKey, CancellationToken cancellationToken);
}
