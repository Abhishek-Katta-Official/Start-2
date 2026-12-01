using Matrimony.Tenant.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public static class BureauTenantMappingExtensions
{
    public static void MapBureauTenantColumns(this EntityTypeBuilder<BureauTenant> builder)
    {
        builder.Property(entity => entity.Name).HasMaxLength(150).IsRequired();
        builder.Property(entity => entity.Code).HasMaxLength(16).IsRequired();
        builder.Property(entity => entity.City).HasMaxLength(100).IsRequired();

    }
}
