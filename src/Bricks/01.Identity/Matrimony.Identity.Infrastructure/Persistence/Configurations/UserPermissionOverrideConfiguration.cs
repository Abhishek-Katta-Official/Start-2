using Matrimony.DataLayer.Conventions;
using Matrimony.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class UserPermissionOverrideConfiguration : IEntityTypeConfiguration<UserPermissionOverride>
{
    public void Configure(EntityTypeBuilder<UserPermissionOverride> builder)
    {
        builder.ToTable("UserPermissions");
        builder.Property(permissionOverride => permissionOverride.Effect).StoreAsRequiredString(8);
        builder.Property(permissionOverride => permissionOverride.ScopeType).StoreAsRequiredString(16);
        builder.Property(permissionOverride => permissionOverride.Reason).HasMaxLength(500).IsRequired();
        builder.HasIndex(permissionOverride => permissionOverride.UserId);
    }
}
