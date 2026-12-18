namespace Matrimony.Integrations.Messaging;

public sealed record IntegrationEventHeader(
    string EventType,
    int SchemaVersion,
    string SourceModule,
    DateTimeOffset OccurredOn,
    Guid? TenantId = null,
    string? CorrelationId = null,
    Guid? EventId = null);
