using Matrimony.SharedKernel;

namespace Matrimony.Tenant.Domain.Events;

public sealed record TenantDomainEvent(
    string EventType,
    Guid TenantId,
    IReadOnlyDictionary<string, string?> Data,
    DateTimeOffset OccurredOn) : IDomainEvent;
