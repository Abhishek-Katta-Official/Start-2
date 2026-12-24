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

    public DeliveryFailureKind FailureKind { get; private set; }

    public DateTimeOffset? NextAttemptOn { get; private set; }

    public DateTimeOffset? LeaseExpiresOn { get; private set; }

    public static NotificationDelivery Create(Guid notificationId, ComposedDelivery composed, DateTimeOffset now, DateTimeOffset? sendOn = null) =>
        composed.Channel == DeliveryChannel.InApp
            ? new() { NotificationId = notificationId, Channel = composed.Channel, Provider = InAppProvider, Status = NotificationDeliveryStatus.Delivered, DeliveredOn = now, TemplateVersion = composed.Content?.TemplateVersion }
            : composed.Content is null
                ? new() { NotificationId = notificationId, Channel = composed.Channel, Status = NotificationDeliveryStatus.Failed, FailureCode = composed.FailureCode }
                : new() { NotificationId = notificationId, Channel = composed.Channel, Status = NotificationDeliveryStatus.Queued, NextAttemptOn = sendOn ?? now, TemplateVersion = composed.Content.TemplateVersion, RenderedSubject = composed.Content.Subject?.LimitTo(MaximumSubjectLength), RenderedBody = composed.Content.Body.LimitTo(MaximumBodyLength) };

    public bool TryLease(DateTimeOffset now, TimeSpan leaseDuration)
    {
        if (!DeliveryAttemptRules.IsLeasable(Status, NextAttemptOn, LeaseExpiresOn, now)) return false;
        LeaseExpiresOn = now + leaseDuration;
        return true;
    }

    public void Suppress(string reasonCode) =>
        (Status, FailureCode, NextAttemptOn, LeaseExpiresOn) = (NotificationDeliveryStatus.Suppressed, reasonCode, null, null);

    public void Defer(DateTimeOffset nextAttemptOn) => (NextAttemptOn, LeaseExpiresOn) = (nextAttemptOn, null);

    public void RecordAttempt(DeliveryAttemptResult result, DateTimeOffset now, TimeSpan? retryDelay)
    {
        var decision = DeliveryAttemptRules.Decide(result, retryDelay);
        (AttemptCount, LastAttemptOn, LeaseExpiresOn, Provider, ProviderMessageReference) = (AttemptCount + 1, now, null, result.Provider ?? Provider, result.ProviderMessageReference);
        (Status, FailureKind, FailureCode, NextAttemptOn) = (decision.Status, result.IsAccepted ? DeliveryFailureKind.None : result.FailureKind, decision.FailureCode, decision.Status == NotificationDeliveryStatus.Queued ? now + retryDelay : null);
    }
}
