using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Entities;

public sealed class NotificationDelivery : AuditableEntity
{
    public const string InAppProvider = "in-app";

    public const int MaximumSubjectLength = 200;

    public const int MaximumBodyLength = 4000;

    private NotificationDelivery()
    {
    }

    public Guid NotificationId { get; private set; }

    public DeliveryChannel Channel { get; private set; }

    public string? Provider { get; private set; }

    public string? ProviderMessageReference { get; private set; }

    public NotificationDeliveryStatus Status { get; private set; }

    public int? TemplateVersion { get; private set; }

    public string? RenderedSubject { get; private set; }

    public string? RenderedBody { get; private set; }

    public int AttemptCount { get; private set; }

    public DateTimeOffset? LastAttemptOn { get; private set; }

    public DateTimeOffset? DeliveredOn { get; private set; }

    public string? FailureCode { get; private set; }

    public static NotificationDelivery Create(Guid notificationId, ComposedDelivery composed, DateTimeOffset now) =>
        composed.Channel == DeliveryChannel.InApp
            ? new() { NotificationId = notificationId, Channel = composed.Channel, Provider = InAppProvider, Status = NotificationDeliveryStatus.Delivered, DeliveredOn = now, TemplateVersion = composed.Content?.TemplateVersion }
            : composed.Content is null
                ? new() { NotificationId = notificationId, Channel = composed.Channel, Status = NotificationDeliveryStatus.Failed, FailureCode = composed.FailureCode }
                : new() { NotificationId = notificationId, Channel = composed.Channel, Status = NotificationDeliveryStatus.Queued, TemplateVersion = composed.Content.TemplateVersion, RenderedSubject = composed.Content.Subject?.LimitTo(MaximumSubjectLength), RenderedBody = composed.Content.Body.LimitTo(MaximumBodyLength) };
}
