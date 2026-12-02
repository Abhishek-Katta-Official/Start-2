using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberTenantConfiguration : IEntityTypeConfiguration<MemberTenant>
{
    public void Configure(EntityTypeBuilder<MemberTenant> builder)
    {
        builder.ToTable("MemberTenants");
        builder.Property(membership => membership.MembershipStatus).StoreAsRequiredString(30);
        builder.Property(membership => membership.ExternalMemberReference).HasMaxLength(100);
        builder.HasIndex(membership => new { membership.TenantId, membership.MembershipStatus });
        builder.HasIndex(membership => new { membership.TenantId, membership.ExternalMemberReference }).IsUnique().HasFilter("[ExternalMemberReference] IS NOT NULL AND [MembershipStatus] = 'Active' AND [IsDeleted] = 0");
        builder.HasIndex(membership => new { membership.MemberId, membership.MembershipStatus });
    }
}
