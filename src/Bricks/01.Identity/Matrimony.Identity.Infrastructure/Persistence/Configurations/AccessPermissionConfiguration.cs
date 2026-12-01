using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class AccessPermissionConfiguration : IEntityTypeConfiguration<AccessPermission>
{
    public void Configure(EntityTypeBuilder<AccessPermission> builder)
    {
        builder.ToTable("Permissions");
        MapColumns(builder);
        builder.HasIndex(permission => permission.Code).IsUnique();
        builder.HasData(AccessControlSeed.Permissions());
    }

    private static void MapColumns(EntityTypeBuilder<AccessPermission> builder)
    {
        builder.Property(permission => permission.Code).HasMaxLength(150).IsRequired();
        builder.Property(permission => permission.Name).HasMaxLength(150).IsRequired();
        builder.Property(permission => permission.ModuleCode).HasMaxLength(80).IsRequired();
        builder.Property(permission => permission.Resource).HasMaxLength(100).IsRequired();
        builder.Property(permission => permission.Action).HasMaxLength(50).IsRequired();
        builder.Property(permission => permission.Description).HasMaxLength(500);
    }
}
