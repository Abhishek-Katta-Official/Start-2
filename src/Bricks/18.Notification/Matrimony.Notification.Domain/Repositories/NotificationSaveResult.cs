namespace Matrimony.Notification.Domain.Repositories;

public sealed record NotificationSaveResult(bool HasOutboxMessages, bool HasQueuedDeliveries);
