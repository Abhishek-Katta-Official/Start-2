using Matrimony.Tenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public sealed class BureauTenantConfiguration : IEntityTypeConfiguration<BureauTenant>
{
    public void Configure(EntityTypeBuilder<BureauTenant> builder)
    {
        builder.ToTable("BureauTenants");

        builder.Property(entity => entity.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(entity => entity.Status);
    }
}
