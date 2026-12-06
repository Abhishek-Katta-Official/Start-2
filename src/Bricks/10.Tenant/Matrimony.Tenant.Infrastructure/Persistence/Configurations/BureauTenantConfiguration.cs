using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public sealed class BureauTenantConfiguration : IEntityTypeConfiguration<BureauTenant>
{
    public void Configure(EntityTypeBuilder<BureauTenant> builder)
    {
        builder.ToTable("BureauTenants");
        builder.MapBureauTenantColumns();
        builder.MapBureauTenantIndexes();
        builder.HasData(BureauTenantSeed.Create());
    }
}
