using Matrimony.SharedKernel;

namespace Matrimony.Tenant.Domain.Entities;

public sealed class TenantOutboxMessage : AuditableEntity
{
    public const int MaximumAttempts = 10;

    private TenantOutboxMessage()
    {
    }

    public string EventType { get; private set; } = string.Empty;

    public Guid TenantId { get; private set; }

    public string Payload { get; private set; } = string.Empty;

    public DateTimeOffset OccurredOn { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public int AttemptCount { get; private set; }

    public string? LastError { get; private set; }

    public static TenantOutboxMessage Create(string eventType, Guid tenantId, string payload, DateTimeOffset occurredOn) => new()
    {
        EventType = eventType,
        TenantId = tenantId,
        Payload = payload,
        OccurredOn = occurredOn
    };

    public void MarkPublished(DateTimeOffset now) => (PublishedOn, AttemptCount, LastError) = (now, AttemptCount + 1, null);

    public void MarkFailed(string error) => (AttemptCount, LastError) = (AttemptCount + 1, error.Length > 500 ? error[..500] : error);
}
