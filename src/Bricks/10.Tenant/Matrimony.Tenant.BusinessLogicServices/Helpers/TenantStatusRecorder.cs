using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Values;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class TenantStatusRecorder(ITenantRecordRepository records)
{
    public void Record(Guid tenantId, StatusChange change, string? reason, Guid? actorUserId, DateTimeOffset now)
    {
        records.Add(TenantStatusHistory.Record(tenantId, change, reason, actorUserId, now));
        Audit(tenantId, $"tenant.{change.Action.ToLowerInvariant()}", actorUserId, reason, $"{change.From?.ToString() ?? "None"} -> {change.To}", now);
    }

    public void Audit(Guid tenantId, string action, Guid? actorUserId, string? reason, string? changeSummary, DateTimeOffset now) =>
        records.Add(TenantAuditEntry.Record(tenantId, action, actorUserId, reason, changeSummary, now));
}
