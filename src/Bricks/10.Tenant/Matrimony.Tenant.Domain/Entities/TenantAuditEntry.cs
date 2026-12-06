using Matrimony.SharedKernel;

namespace Matrimony.Tenant.Domain.Entities;

public sealed class TenantAuditEntry : AuditableEntity, ITenantScoped
{
    private TenantAuditEntry()
    {
    }

    public Guid TenantId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public Guid? ActorUserId { get; private set; }

    public string? Reason { get; private set; }

    public string? ChangeSummary { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public static TenantAuditEntry Record(Guid tenantId, string action, Guid? actorUserId, string? reason, string? changeSummary, DateTimeOffset now) => new()
    {
        TenantId = tenantId,
        Action = action,
        ActorUserId = actorUserId,
        Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim(),
        ChangeSummary = changeSummary,
        OccurredOn = now
    };
}
