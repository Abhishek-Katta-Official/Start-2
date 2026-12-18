using Matrimony.Notification.Domain.Entities;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed record ClaimedDeliveries(UserNotification Notification, IReadOnlyList<NotificationDelivery> Deliveries);
