using Matrimony.Notification.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Entities;

public sealed class NotificationMessage : Entity
{
    private NotificationMessage()
    {
    }

    public NotificationMessageStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static NotificationMessage Create() => new()
    {
        Status = NotificationMessageStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = NotificationMessageStatus.Active;

    public void Archive() => Status = NotificationMessageStatus.Archived;
}
