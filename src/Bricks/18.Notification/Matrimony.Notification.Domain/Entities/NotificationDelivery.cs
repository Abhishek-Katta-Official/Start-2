using Matrimony.Notification.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Entities;

public sealed class NotificationDelivery : AuditableEntity
{
    public const string InAppProvider = "in-app";

    private NotificationDelivery()
    {
    }

    public Guid NotificationId { get; private set; }

    public DeliveryChannel Channel { get; private set; }

    public string? Provider { get; private set; }

    public string? ProviderMessageReference { get; private set; }

    public NotificationDeliveryStatus Status { get; private set; }

    public int AttemptCount { get; private set; }

    public DateTimeOffset? LastAttemptOn { get; private set; }

    public DateTimeOffset? DeliveredOn { get; private set; }

    public string? FailureCode { get; private set; }

    public static NotificationDelivery Create(Guid notificationId, DeliveryChannel channel, DateTimeOffset now) =>
        channel == DeliveryChannel.InApp
            ? new() { NotificationId = notificationId, Channel = channel, Provider = InAppProvider, Status = NotificationDeliveryStatus.Delivered, DeliveredOn = now }
            : new() { NotificationId = notificationId, Channel = channel, Status = NotificationDeliveryStatus.Queued };
}
