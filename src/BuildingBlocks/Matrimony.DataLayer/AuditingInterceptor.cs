using Matrimony.DataLayer.Auditing;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Matrimony.DataLayer;

public sealed class AuditingInterceptor(IUserContext userContext, ITenantContext tenantContext, TimeProvider timeProvider)
    : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        StampEntries(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        StampEntries(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void StampEntries(DbContext? context)
    {
        var stamp = new AuditStamp(timeProvider.GetUtcNow(), userContext.UserId, tenantContext.TenantId);
        foreach (var entry in context?.ChangeTracker.Entries() ?? [])
        {
            entry.ApplyAuditStamp(stamp);
        }
    }
}
