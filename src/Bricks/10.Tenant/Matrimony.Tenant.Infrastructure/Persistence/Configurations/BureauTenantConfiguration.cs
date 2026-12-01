using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Infrastructure.Persistence.Seeds;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public sealed class BureauTenantConfiguration : IEntityTypeConfiguration<BureauTenant>
{
    public void Configure(EntityTypeBuilder<BureauTenant> builder)
    {
        builder.ToTable("BureauTenants");
        builder.Property(entity => entity.Status).StoreAsRequiredString();
        builder.HasIndex(entity => entity.Status);
        builder.Ignore(entity => entity.IsActive);
        builder.MapBureauTenantColumns();
        builder.HasData(BureauTenantSeed.Create());
    }
}
