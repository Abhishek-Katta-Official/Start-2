namespace Matrimony.Notification.DTOs.Responses;

public sealed record NotificationMessageResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
