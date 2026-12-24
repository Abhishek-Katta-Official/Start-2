namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed record NotificationPreferencesChangedPayload(Guid UserId, int Version);
