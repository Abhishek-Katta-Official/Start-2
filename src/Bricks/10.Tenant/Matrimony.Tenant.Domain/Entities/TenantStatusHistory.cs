using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Values;

namespace Matrimony.Tenant.Domain.Entities;

public sealed class TenantStatusHistory : AuditableEntity, ITenantScoped
{
    private TenantStatusHistory()
    {
    }

    public Guid TenantId { get; private set; }

    public BureauTenantStatus? FromStatus { get; private set; }

    public BureauTenantStatus ToStatus { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public string? Reason { get; private set; }

    public Guid? ActorUserId { get; private set; }

    public DateTimeOffset ChangedOn { get; private set; }

    public static TenantStatusHistory Record(Guid tenantId, StatusChange change, string? reason, Guid? actorUserId, DateTimeOffset now) => new()
    {
        TenantId = tenantId,
        FromStatus = change.From,
        ToStatus = change.To,
        Action = change.Action,
        Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim(),
        ActorUserId = actorUserId,
        ChangedOn = now
    };
}
