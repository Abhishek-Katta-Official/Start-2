using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.Domain.Entities;

public sealed class UserNotification : AuditableEntity
{
    public const int MaximumPayloadLength = 4000;

    public const int MaximumTitleLength = 120;

    public const int MaximumBodyLength = 1000;

    public const int MaximumGroupKeyLength = 120;

    private readonly List<NotificationDelivery> _deliveries = [];

    private UserNotification()
    {
    }

    public string NotificationNumber { get; private set; } = string.Empty;

    public Guid RecipientUserId { get; private set; }

    public Guid? TenantId { get; private set; }

    public string TypeCode { get; private set; } = string.Empty;

    public NotificationCategory Category { get; private set; }

    public NotificationPriority Priority { get; private set; }

    public string SourceModule { get; private set; } = string.Empty;

    public Guid SourceEventId { get; private set; }

    public Guid? ActorUserId { get; private set; }

    public string TemplateCode { get; private set; } = string.Empty;

    public int? TemplateVersion { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Body { get; private set; } = string.Empty;

    public string PayloadJson { get; private set; } = string.Empty;

    public string? DeepLink { get; private set; }

    public bool IsInApp { get; private set; }

    public string? GroupKey { get; private set; }

    public int GroupCount { get; private set; } = 1;

    public DateTimeOffset LastOccurredOn { get; private set; }

    public UserNotificationStatus Status { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset ScheduledOn { get; private set; }

    public DateTimeOffset? CompletedOn { get; private set; }

    public DateTimeOffset? ReadOn { get; private set; }

    public DateTimeOffset? DismissedOn { get; private set; }

    public IReadOnlyCollection<NotificationDelivery> Deliveries => _deliveries.AsReadOnly();

    public static UserNotification Create(string notificationNumber, NotificationRequest request, NotificationTypeDefinition definition, string payloadJson, ComposedContent inApp, DateTimeOffset now) =>
        new()
        {
            NotificationNumber = notificationNumber,
            RecipientUserId = request.RecipientUserId,
            TenantId = request.TenantId,
            TypeCode = definition.Code,
            Category = definition.Category,
            Priority = definition.Priority,
            SourceModule = request.SourceModule,
            SourceEventId = request.SourceEventId,
            ActorUserId = request.ActorUserId,
            TemplateCode = inApp.TemplateCode,
            TemplateVersion = inApp.TemplateVersion,
            Title = (inApp.Subject ?? string.Empty).LimitTo(MaximumTitleLength),
            Body = inApp.Body.LimitTo(MaximumBodyLength),
            PayloadJson = payloadJson,
            DeepLink = request.DeepLink,
            GroupKey = GroupPolicy.FindGroupKey(definition, request.GroupKey),
            LastOccurredOn = now,
            Status = UserNotificationStatus.Pending,
            OccurredOn = request.OccurredOn,
            ScheduledOn = now,
        };

    public void AddDeliveries(IEnumerable<ComposedDelivery> deliveries, DeliveryPlan plan)
    {
        _deliveries.AddRange(deliveries.Select(delivery => NotificationDelivery.Create(this, delivery, plan)));
        IsInApp = _deliveries.Any(delivery => delivery.Channel == DeliveryChannel.InApp);
        RefreshStatus(plan.Now);
    }

    public void MergeOccurrence(ComposedNotification composed, string? deepLink, DeliveryPlan plan)
    {
        (GroupCount, LastOccurredOn, DeepLink) = (GroupCount + 1, plan.Now, deepLink ?? DeepLink);
        (TemplateCode, TemplateVersion) = (composed.InApp.TemplateCode, composed.InApp.TemplateVersion);
        (Title, Body) = ((composed.InApp.Subject ?? string.Empty).LimitTo(MaximumTitleLength), composed.InApp.Body.LimitTo(MaximumBodyLength));
        foreach (var delivery in composed.Deliveries.Where(delivery => DeliveryChannelRules.IsExternal(delivery.Channel))) MergeDelivery(delivery, plan);
        RefreshStatus(plan.Now);
    }

    public bool MarkRead(DateTimeOffset now)
    {
        if (ReadOn is not null) return false;
        ReadOn = now;
        return true;
    }

    public bool Dismiss(DateTimeOffset now)
    {
        if (DismissedOn is not null) return false;
        (DismissedOn, ReadOn) = (now, ReadOn ?? now);
        return true;
    }

    public IReadOnlyList<NotificationDelivery> LeaseDueDeliveries(DateTimeOffset now, TimeSpan leaseDuration)
    {
        var leased = _deliveries.Where(delivery => delivery.TryLease(now, leaseDuration)).ToList();
        Status = leased.Count > 0 && Status == UserNotificationStatus.Pending ? UserNotificationStatus.Processing : Status;
        return leased;
    }

    public void RefreshStatus(DateTimeOffset now)
    {
        Status = NotificationLifecycle.Aggregate(Status, _deliveries.Select(delivery => delivery.Status).ToList());
        CompletedOn = NotificationLifecycle.IsFinal(Status) ? CompletedOn ?? now : null;
    }

    private void MergeDelivery(ComposedDelivery composed, DeliveryPlan plan)
    {
        var isRefreshed = composed.Content is { } content && _deliveries.Any(delivery => delivery.Channel == composed.Channel && delivery.TryRefresh(content, plan.Now));
        if (!isRefreshed) _deliveries.Add(NotificationDelivery.Create(this, composed, plan));
    }
}
