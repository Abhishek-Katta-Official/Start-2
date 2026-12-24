namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed record NotificationCreatedPayload(Guid NotificationId, Guid RecipientUserId, string TypeCode, string Category, int GroupCount, bool IsInApp);
