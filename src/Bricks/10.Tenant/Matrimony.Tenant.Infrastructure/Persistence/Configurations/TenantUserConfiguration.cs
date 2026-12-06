using Matrimony.DataLayer.Conventions;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public sealed class TenantUserConfiguration : IEntityTypeConfiguration<TenantUser>
{
    public void Configure(EntityTypeBuilder<TenantUser> builder)
    {
        builder.ToTable("TenantUsers");
        builder.Property(user => user.Status).StoreAsRequiredString();
        builder.Property(user => user.RoleAssignmentReference).HasMaxLength(100).IsRequired();
        builder.Ignore(user => user.IsCurrent);
        builder.HasIndex(user => new { user.TenantId, user.UserId }).IsUnique().HasFilter($"[Status] IN ('{TenantUserStatus.Invited}', '{TenantUserStatus.Active}') AND [IsDeleted] = 0");
    }
}
