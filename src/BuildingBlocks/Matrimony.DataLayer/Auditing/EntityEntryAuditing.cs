using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Matrimony.DataLayer.Auditing;

public static class EntityEntryAuditing
{
    public static void ApplyAuditStamp(this EntityEntry entry, AuditStamp stamp)
    {
        entry.AssignTenant(stamp);
        entry.ConvertDeleteToSoftDelete(stamp);
        entry.StampCreation(stamp);
        entry.StampModification(stamp);
    }

    private static void AssignTenant(this EntityEntry entry, AuditStamp stamp)
    {
        if (entry.State == EntityState.Added && entry.Entity is ITenantScoped { TenantId: var tenantId } && tenantId == Guid.Empty && stamp.TenantId is { } currentTenantId)
        {
            entry.Property(nameof(ITenantScoped.TenantId)).CurrentValue = currentTenantId;
        }
    }

    private static void StampCreation(this EntityEntry entry, AuditStamp stamp)
    {
        if (entry.State == EntityState.Added && entry.Entity is IAuditable)
        {
            entry.Property(nameof(IAuditable.CreatedOn)).CurrentValue = stamp.Now;
            entry.Property(nameof(IAuditable.CreatedBy)).CurrentValue = stamp.UserId;
        }
    }

    private static void StampModification(this EntityEntry entry, AuditStamp stamp)
    {
        if (entry.State is EntityState.Added or EntityState.Modified && entry.Entity is IAuditable)
        {
            entry.Property(nameof(IAuditable.UpdatedOn)).CurrentValue = stamp.Now;
            entry.Property(nameof(IAuditable.UpdatedBy)).CurrentValue = stamp.UserId;
        }
    }

    private static void ConvertDeleteToSoftDelete(this EntityEntry entry, AuditStamp stamp)
    {
        if (entry.State == EntityState.Deleted && entry.Entity is ISoftDeletable)
        {
            entry.State = EntityState.Modified;
            entry.Property(nameof(ISoftDeletable.IsDeleted)).CurrentValue = true;
            entry.Property(nameof(ISoftDeletable.DeletedOn)).CurrentValue = stamp.Now;
            entry.Property(nameof(ISoftDeletable.DeletedBy)).CurrentValue = stamp.UserId;
        }
    }
}
