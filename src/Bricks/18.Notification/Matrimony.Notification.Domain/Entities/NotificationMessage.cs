using Matrimony.Notification.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Entities;

public sealed class NotificationMessage : AuditableEntity
{
    private NotificationMessage()
    {
    }

    public NotificationMessageStatus Status { get; private set; }

    public static NotificationMessage Create() => new()
    {
        Status = NotificationMessageStatus.Pending
    };

    public void Activate() => Status = NotificationMessageStatus.Active;

    public void Archive() => Status = NotificationMessageStatus.Archived;
}
