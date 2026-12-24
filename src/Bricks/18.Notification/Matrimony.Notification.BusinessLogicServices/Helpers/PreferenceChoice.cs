using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed record PreferenceChoice(NotificationCategory Category, DeliveryChannel Channel, bool IsEnabled);
