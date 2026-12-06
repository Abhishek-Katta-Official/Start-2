using Matrimony.DataLayer.Conventions;
using Matrimony.Tenant.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public static class BureauTenantMappingExtensions
{
    public static void MapBureauTenantColumns(this EntityTypeBuilder<BureauTenant> builder)
    {
        builder.Property(entity => entity.Code).HasMaxLength(16).IsRequired();
        builder.Property(entity => entity.LegalName).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.DisplayName).HasMaxLength(150).IsRequired();
        builder.Property(entity => entity.City).HasMaxLength(100).IsRequired();
        builder.MapLocaleColumns();
        builder.MapContactColumns();
    }

    public static void MapBureauTenantIndexes(this EntityTypeBuilder<BureauTenant> builder)
    {
        builder.Property(entity => entity.Status).StoreAsRequiredString();
        builder.Property(entity => entity.TenantType).StoreAsRequiredString();
        builder.HasIndex(entity => entity.Status);
        builder.HasIndex(entity => entity.Code).IsUnique();
        builder.Ignore(entity => entity.IsActive);
        builder.Ignore(entity => entity.IsOperational);
    }

    private static void MapLocaleColumns(this EntityTypeBuilder<BureauTenant> builder)
    {
        builder.Property(entity => entity.CountryCode).HasMaxLength(2).IsRequired();
        builder.Property(entity => entity.DefaultCurrency).HasMaxLength(3).IsRequired();
        builder.Property(entity => entity.DefaultTimeZone).HasMaxLength(64).IsRequired();
        builder.Property(entity => entity.DefaultCulture).HasMaxLength(16).IsRequired();
    }

    private static void MapContactColumns(this EntityTypeBuilder<BureauTenant> builder)
    {
        builder.Property(entity => entity.PrimaryContactName).HasMaxLength(150);
        builder.Property(entity => entity.PrimaryContactEmail).HasMaxLength(254);
        builder.Property(entity => entity.PrimaryContactPhone).HasMaxLength(20);
        builder.Property(entity => entity.RegistrationReference).HasMaxLength(100);
    }
}
