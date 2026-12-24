using System.Text.Json;
using Matrimony.Integrations.Abstractions.Messaging;
using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationOutboxMapper
{
    public static string MapToCreatedPayload(this UserNotification notification) =>
        JsonSerializer.Serialize(
            new NotificationCreatedPayload(notification.Id, notification.RecipientUserId, notification.TypeCode, notification.Category.ToString(), notification.GroupCount, notification.IsInApp),
            NotificationJson.Options);

    public static string MapToDeliveryFailedPayload(this UserNotification notification, NotificationDelivery delivery) =>
        JsonSerializer.Serialize(
            new NotificationDeliveryFailedPayload(notification.Id, notification.RecipientUserId, delivery.Channel.ToString(), delivery.FailureCode),
            NotificationJson.Options);

    public static string MapToPreferencesChangedPayload(this NotificationRecipientSetting setting) =>
        JsonSerializer.Serialize(new NotificationPreferencesChangedPayload(setting.UserId, setting.Version), NotificationJson.Options);

    public static string MapToReadPayload(Guid userId, int count) =>
        JsonSerializer.Serialize(new NotificationsReadPayload(userId, count), NotificationJson.Options);

    public static IntegrationEvent MapToIntegrationEvent(this NotificationOutboxMessage message) =>
        new(
            message.Id,
            NotificationEventTypeMapper.MapToIntegrationEventType(message.EventType),
            NotificationIntegrationEventTypes.SchemaVersion,
            NotificationIntegrationEventTypes.SourceModule,
            message.OccurredOn,
            null,
            message.NotificationId?.ToString(),
            message.PayloadJson);
}
