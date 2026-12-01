using Matrimony.DataLayer.Conventions;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class UserTenantAccessConfiguration : IEntityTypeConfiguration<UserTenantAccess>
{
    public void Configure(EntityTypeBuilder<UserTenantAccess> builder)
    {
        builder.ToTable("UserTenantAccess");
        builder.Property(access => access.AccessType).StoreAsRequiredString(16);
        builder.Property(access => access.Status).StoreAsRequiredString(16);
        builder.HasIndex(access => access.UserId);
        builder.HasData(AccessControlSeed.StaffTenantAccess());
    }
}
