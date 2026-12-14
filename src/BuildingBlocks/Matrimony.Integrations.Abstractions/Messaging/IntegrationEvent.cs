namespace Matrimony.Integrations.Abstractions.Messaging;

public sealed record IntegrationEvent(Guid EventId, string EventType, int SchemaVersion, string SourceModule, DateTimeOffset OccurredOn, Guid? TenantId, string? CorrelationId, string PayloadJson);
