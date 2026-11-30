using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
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
        if (context is null)
        {
            return;
        }

        var now = timeProvider.GetUtcNow();
        var userId = userContext.UserId;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            AssignTenant(entry);
            StampAudit(entry, now, userId);
            ConvertDeleteToSoftDelete(entry, now, userId);
        }
    }

    private void AssignTenant(EntityEntry entry)
    {
        if (entry.State == EntityState.Added && entry.Entity is ITenantScoped { TenantId: var tenantId } && tenantId == Guid.Empty && tenantContext.TenantId is { } currentTenantId)
        {
            entry.Property(nameof(ITenantScoped.TenantId)).CurrentValue = currentTenantId;
        }
    }

    private static void StampAudit(EntityEntry entry, DateTimeOffset now, string userId)
    {
        if (entry.Entity is not IAuditable)
        {
            return;
        }

        if (entry.State == EntityState.Added)
        {
            entry.Property(nameof(IAuditable.CreatedOn)).CurrentValue = now;
            entry.Property(nameof(IAuditable.CreatedBy)).CurrentValue = userId;
        }

        if (entry.State is EntityState.Added or EntityState.Modified)
        {
            entry.Property(nameof(IAuditable.UpdatedOn)).CurrentValue = now;
            entry.Property(nameof(IAuditable.UpdatedBy)).CurrentValue = userId;
        }
    }

    private static void ConvertDeleteToSoftDelete(EntityEntry entry, DateTimeOffset now, string userId)
    {
        if (entry.State != EntityState.Deleted || entry.Entity is not ISoftDeletable)
        {
            return;
        }

        entry.State = EntityState.Modified;
        entry.Property(nameof(ISoftDeletable.IsDeleted)).CurrentValue = true;
        entry.Property(nameof(ISoftDeletable.DeletedOn)).CurrentValue = now;
        entry.Property(nameof(ISoftDeletable.DeletedBy)).CurrentValue = userId;
    }
}
