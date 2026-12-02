using Matrimony.DataLayer.Conventions;
using Matrimony.Profile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public sealed class ProfileVersionConfiguration : IEntityTypeConfiguration<ProfileVersion>
{
    public void Configure(EntityTypeBuilder<ProfileVersion> builder)
    {
        builder.ToTable("ProfileVersions");
        builder.Property(version => version.ChangeType).StoreAsRequiredString(20);
        builder.Property(version => version.ChangedSection).HasMaxLength(30);
        builder.Property(version => version.ChangeSummary).HasMaxLength(500);
        builder.Property(version => version.Snapshot).IsRequired();
        builder.HasIndex(version => new { version.ProfileId, version.VersionNumber }).IsUnique();
    }
}
