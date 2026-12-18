using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationDispatchMapper
{
    public const string SubjectValue = "subject";

    public const string BodyValue = "body";

    public const string NotificationNumberValue = "notificationNumber";

    public static NotificationMessage MapToMessage(this UserNotification notification, NotificationDelivery delivery) =>
        new(
            Enum.Parse<NotificationChannelKind>(delivery.Channel.ToString()),
            notification.RecipientUserId.ToString(),
            notification.TemplateCode,
            new Dictionary<string, string>
            {
                [NotificationNumberValue] = notification.NotificationNumber,
                [SubjectValue] = delivery.RenderedSubject ?? string.Empty,
                [BodyValue] = delivery.RenderedBody ?? string.Empty,
            });

    public static DeliveryAttemptResult MapToAttemptResult(this NotificationReceipt receipt) =>
        receipt.IsAccepted
            ? new(true, receipt.Provider, receipt.ProviderMessageId, DeliveryFailureKind.None, null)
            : new(false, receipt.Provider, null, receipt.FailureKind == NotificationFailureKind.Permanent ? DeliveryFailureKind.Permanent : DeliveryFailureKind.Transient, receipt.FailureCode ?? DeliveryFailureCodes.ProviderUnavailable);
}
