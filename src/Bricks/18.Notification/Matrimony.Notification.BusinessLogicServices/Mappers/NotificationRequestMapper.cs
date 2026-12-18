using System.Text.Json;
using Matrimony.Integrations.Abstractions.Messaging;
using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationRequestMapper
{
    public static IntegrationEvent MapToIntegrationEvent(this NotificationRequest request, Guid eventId) =>
        new(
            eventId,
            NotificationIntegrationEventTypes.NotificationRequested,
            NotificationIntegrationEventTypes.SchemaVersion,
            request.SourceModule,
            request.OccurredOn,
            request.TenantId,
            request.SourceEventId.ToString(),
            JsonSerializer.Serialize(request, NotificationJson.Options));

    public static NotificationRequest MapToNotificationRequest(this IntegrationEvent integrationEvent) =>
        JsonSerializer.Deserialize<NotificationRequest>(integrationEvent.PayloadJson, NotificationJson.Options) is { } request
            ? request with { Variables = request.Variables ?? new Dictionary<string, string>() }
            : throw new JsonException("The notification request payload is empty.");

    public static string MapToPayloadJson(this NotificationRequest request) =>
        JsonSerializer.Serialize(request.Variables, NotificationJson.Options);
}
