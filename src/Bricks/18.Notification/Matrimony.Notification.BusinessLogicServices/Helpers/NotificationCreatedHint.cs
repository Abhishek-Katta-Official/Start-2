namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed record NotificationCreatedHint(Guid NotificationId, string TypeCode, string Category, int UnreadCount);
