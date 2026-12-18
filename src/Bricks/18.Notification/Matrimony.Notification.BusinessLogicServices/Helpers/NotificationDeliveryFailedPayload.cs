namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed record NotificationDeliveryFailedPayload(Guid NotificationId, Guid RecipientUserId, string Channel, string? FailureCode);
