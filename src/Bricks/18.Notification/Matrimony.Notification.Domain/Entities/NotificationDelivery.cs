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

    private NotificationDelivery(UserNotification notification, DeliveryChannel channel, NotificationDeliveryStatus status) =>
        (NotificationId, Channel, Status, Occurrence) = (notification.Id, channel, status, notification.GroupCount);

    public Guid NotificationId { get; private set; }

    public DeliveryChannel Channel { get; private set; }

    public int Occurrence { get; private set; } = 1;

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

    public DeliveryFailureKind FailureKind { get; private set; }

    public DateTimeOffset? NextAttemptOn { get; private set; }

    public DateTimeOffset? LeaseExpiresOn { get; private set; }

    public static NotificationDelivery Create(UserNotification notification, ComposedDelivery composed, DeliveryPlan plan) =>
        composed.Channel == DeliveryChannel.InApp ? CreateShown(notification, composed, plan.Now)
        : composed.Content is null ? CreateFailed(notification, composed)
        : plan.IsCapped ? CreateCapped(notification, composed)
        : CreateQueued(notification, composed.Channel, composed.Content, QuietHoursRules.FindSendTime(plan.QuietHours, notification.Category, notification.Priority, composed.Channel, plan.Now));

    public bool TryRefresh(ComposedContent content, DateTimeOffset now)
    {
        if (AttemptCount > 0 || Status != NotificationDeliveryStatus.Queued || LeaseExpiresOn > now) return false;
        ApplyContent(content);
        return true;
    }

    public bool TryLease(DateTimeOffset now, TimeSpan leaseDuration)
    {
        if (!DeliveryAttemptRules.IsLeasable(Status, NextAttemptOn, LeaseExpiresOn, now)) return false;
        LeaseExpiresOn = now + leaseDuration;
        return true;
    }

    public bool HoldsLease(DateTimeOffset? leaseExpiresOn) => Status == NotificationDeliveryStatus.Queued && LeaseExpiresOn == leaseExpiresOn;

    public void Suppress(string reasonCode) =>
        (Status, FailureCode, NextAttemptOn, LeaseExpiresOn) = (NotificationDeliveryStatus.Suppressed, reasonCode, null, null);

    public void Defer(DateTimeOffset nextAttemptOn) => (NextAttemptOn, LeaseExpiresOn) = (nextAttemptOn, null);

    public void RecordAttempt(DeliveryAttemptResult result, DateTimeOffset now, TimeSpan? retryDelay)
    {
        var decision = DeliveryAttemptRules.Decide(result, retryDelay);
        (AttemptCount, LastAttemptOn, LeaseExpiresOn, Provider, ProviderMessageReference) = (AttemptCount + 1, now, null, result.Provider ?? Provider, result.ProviderMessageReference);
        (Status, FailureKind, FailureCode, NextAttemptOn) = (decision.Status, result.IsAccepted ? DeliveryFailureKind.None : result.FailureKind, decision.FailureCode, decision.Status == NotificationDeliveryStatus.Queued ? now + retryDelay : null);
    }

    private static NotificationDelivery CreateShown(UserNotification notification, ComposedDelivery composed, DateTimeOffset now) =>
        new(notification, composed.Channel, NotificationDeliveryStatus.Delivered) { Provider = InAppProvider, DeliveredOn = now, TemplateVersion = composed.Content?.TemplateVersion };

    private static NotificationDelivery CreateFailed(UserNotification notification, ComposedDelivery composed) =>
        new(notification, composed.Channel, NotificationDeliveryStatus.Failed) { FailureCode = composed.FailureCode };

    private static NotificationDelivery CreateCapped(UserNotification notification, ComposedDelivery composed) =>
        new(notification, composed.Channel, NotificationDeliveryStatus.Suppressed) { FailureCode = DeliveryFailureCodes.RateCapped, TemplateVersion = composed.Content?.TemplateVersion };

    private static NotificationDelivery CreateQueued(UserNotification notification, DeliveryChannel channel, ComposedContent content, DateTimeOffset sendOn)
    {
        var delivery = new NotificationDelivery(notification, channel, NotificationDeliveryStatus.Queued) { NextAttemptOn = sendOn };
        delivery.ApplyContent(content);
        return delivery;
    }

    private void ApplyContent(ComposedContent content) =>
        (TemplateVersion, RenderedSubject, RenderedBody) = (content.TemplateVersion, content.Subject?.LimitTo(MaximumSubjectLength), content.Body.LimitTo(MaximumBodyLength));
}
