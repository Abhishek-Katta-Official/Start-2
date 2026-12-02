using Matrimony.DataLayer.Conventions;
using Matrimony.Profile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public sealed class ProfileMediaConfiguration : IEntityTypeConfiguration<ProfileMedia>
{
    public void Configure(EntityTypeBuilder<ProfileMedia> builder)
    {
        builder.ToTable("ProfileMedia");
        builder.Property(media => media.MediaType).StoreAsRequiredString(20);
        builder.Property(media => media.ApprovalStatus).StoreAsRequiredString(20);
        builder.Property(media => media.Visibility).StoreAsRequiredString(20);
        builder.MapStoredFile();
        builder.HasIndex(media => new { media.ProfileId, media.DisplayOrder });
    }
}
