using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberAccessGrantConfiguration : IEntityTypeConfiguration<MemberAccessGrant>
{
    public void Configure(EntityTypeBuilder<MemberAccessGrant> builder)
    {
        builder.ToTable("MemberAccessGrants");
        builder.Property(grant => grant.AccessScope).StoreAsRequiredString(30);
        builder.Property(grant => grant.Reason).HasMaxLength(300);
        builder.HasIndex(grant => new { grant.MemberId, grant.IdentityUserId });
        builder.HasIndex(grant => grant.IdentityUserId);
    }
}
