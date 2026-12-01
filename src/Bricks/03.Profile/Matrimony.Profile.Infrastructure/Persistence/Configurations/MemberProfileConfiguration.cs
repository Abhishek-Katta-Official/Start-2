using Matrimony.Profile.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public sealed class MemberProfileConfiguration : IEntityTypeConfiguration<MemberProfile>
{
    public void Configure(EntityTypeBuilder<MemberProfile> builder)
    {
        builder.ToTable("MemberProfiles");
        builder.HasIndex(profile => profile.OwnerUserId).IsUnique();
        builder.Property(profile => profile.Status).StoreAsRequiredString();
        builder.HasIndex(profile => profile.Status);
        builder.Property(profile => profile.RejectionReason).HasMaxLength(500);
        builder.MapSections();
    }
}
