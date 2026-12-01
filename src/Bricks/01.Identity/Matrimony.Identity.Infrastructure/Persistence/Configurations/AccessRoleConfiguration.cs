using Matrimony.DataLayer.Conventions;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class AccessRoleConfiguration : IEntityTypeConfiguration<AccessRole>
{
    public void Configure(EntityTypeBuilder<AccessRole> builder)
    {
        builder.ToTable("Roles");
        MapColumns(builder);
        builder.HasIndex(role => role.Code).IsUnique();
        builder.HasData(AccessControlSeed.Roles());
    }

    private static void MapColumns(EntityTypeBuilder<AccessRole> builder)
    {
        builder.Property(role => role.Code).HasMaxLength(80).IsRequired();
        builder.Property(role => role.Name).HasMaxLength(120).IsRequired();
        builder.Property(role => role.Description).HasMaxLength(500);
        builder.Property(role => role.ScopeType).StoreAsRequiredString(16);
    }
}
