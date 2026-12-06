using Matrimony.DataLayer.Conventions;
using Matrimony.Tenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public sealed class TenantInvitationConfiguration : IEntityTypeConfiguration<TenantInvitation>
{
    public void Configure(EntityTypeBuilder<TenantInvitation> builder)
    {
        builder.ToTable("TenantInvitations");
        builder.Property(invitation => invitation.Email).HasMaxLength(254).IsRequired();
        builder.Property(invitation => invitation.RoleCode).HasMaxLength(64).IsRequired();
        builder.Property(invitation => invitation.TokenHash).HasMaxLength(64).IsRequired();
        builder.Property(invitation => invitation.Status).StoreAsRequiredString();
        builder.HasIndex(invitation => invitation.TokenHash).IsUnique();
    }
}
