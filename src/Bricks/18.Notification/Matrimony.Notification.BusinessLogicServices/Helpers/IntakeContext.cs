using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed record IntakeContext(NotificationRequest Request, NotificationTypeDefinition Definition, string PayloadJson, QuietHoursWindow QuietHours, IReadOnlyList<DeliveryChannel> Channels, DateTimeOffset Now);
