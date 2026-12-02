using Matrimony.DataLayer.Conventions;
using Matrimony.Profile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public static class MemberProfileCoreMappings
{
    public static void MapCoreColumns(this EntityTypeBuilder<MemberProfile> builder)
    {
        builder.Property(profile => profile.ProfileNumber).HasMaxLength(30).IsRequired();
        builder.HasIndex(profile => profile.ProfileNumber).IsUnique();
        builder.Property(profile => profile.ProfileFor).StoreAsRequiredString(20);
        builder.Property(profile => profile.ManagedBy).StoreAsRequiredString(20);
        builder.Property(profile => profile.QualityScore).HasPrecision(5, 2);
        builder.MapReviewColumns();
    }

    private static void MapReviewColumns(this EntityTypeBuilder<MemberProfile> builder)
    {
        builder.Property(profile => profile.RejectionReason).HasMaxLength(500);
        builder.Property(profile => profile.UnpublishReason).HasMaxLength(500);
        builder.HasMany(profile => profile.Educations).WithOne().HasForeignKey(education => education.ProfileId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(profile => profile.Educations).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
