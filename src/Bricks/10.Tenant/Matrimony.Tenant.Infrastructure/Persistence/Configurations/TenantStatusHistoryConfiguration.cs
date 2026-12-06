using Matrimony.DataLayer.Conventions;
using Matrimony.Tenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public sealed class TenantStatusHistoryConfiguration : IEntityTypeConfiguration<TenantStatusHistory>
{
    public void Configure(EntityTypeBuilder<TenantStatusHistory> builder)
    {
        builder.ToTable("TenantStatusHistory");
        builder.Property(entry => entry.FromStatus).StoreAsString();
        builder.Property(entry => entry.ToStatus).StoreAsRequiredString();
        builder.Property(entry => entry.Action).HasMaxLength(40).IsRequired();
        builder.Property(entry => entry.Reason).HasMaxLength(500);
        builder.HasIndex(entry => new { entry.TenantId, entry.ChangedOn });
    }
}
