namespace Matrimony.SharedKernel.Tenancy;

public sealed record TenantEventEnvelope(
    Guid EventId,
    string EventType,
    Guid TenantId,
    string Payload,
    DateTimeOffset OccurredOn);
