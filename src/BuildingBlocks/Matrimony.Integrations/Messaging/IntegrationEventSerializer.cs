using System.Text;
using System.Text.Json;
using Matrimony.Integrations.Abstractions.Messaging;

namespace Matrimony.Integrations.Messaging;

public static class IntegrationEventSerializer
{
    public const int MaximumPayloadBytes = 64 * 1024;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static IntegrationEvent Create<TPayload>(IntegrationEventHeader header, TPayload payload) =>
        EnsureWithinLimit(new IntegrationEvent(
            header.EventId ?? Guid.CreateVersion7(),
            header.EventType,
            header.SchemaVersion,
            header.SourceModule,
            header.OccurredOn,
            header.TenantId,
            header.CorrelationId,
            JsonSerializer.Serialize(payload, JsonOptions)));

    public static TPayload ReadPayload<TPayload>(IntegrationEvent integrationEvent) =>
        JsonSerializer.Deserialize<TPayload>(integrationEvent.PayloadJson, JsonOptions)
            ?? throw new InvalidOperationException($"Integration event {integrationEvent.EventType} {integrationEvent.EventId} has an empty payload.");

    public static IntegrationEvent EnsureWithinLimit(IntegrationEvent integrationEvent) =>
        Encoding.UTF8.GetByteCount(integrationEvent.PayloadJson) <= MaximumPayloadBytes
            ? integrationEvent
            : throw new ArgumentException($"Integration event {integrationEvent.EventType} has a payload over {MaximumPayloadBytes} bytes; send ids and codes only.", nameof(integrationEvent));
}
