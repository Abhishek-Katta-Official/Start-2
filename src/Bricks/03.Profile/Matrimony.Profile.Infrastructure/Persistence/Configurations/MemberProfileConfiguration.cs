using Matrimony.Profile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public sealed class MemberProfileConfiguration : IEntityTypeConfiguration<MemberProfile>
{
    public void Configure(EntityTypeBuilder<MemberProfile> builder)
    {
        builder.ToTable("MemberProfiles");

        builder.HasIndex(profile => profile.OwnerUserId).IsUnique();
        builder.Property(profile => profile.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(profile => profile.Gender).HasConversion<string>().HasMaxLength(16);
        builder.Property(profile => profile.MaritalStatus).HasConversion<string>().HasMaxLength(32);

        foreach (var name in new[]
        {
            nameof(MemberProfile.FirstName), nameof(MemberProfile.LastName), nameof(MemberProfile.MotherTongue),
            nameof(MemberProfile.Country), nameof(MemberProfile.State), nameof(MemberProfile.City),
            nameof(MemberProfile.FatherName), nameof(MemberProfile.FatherOccupation), nameof(MemberProfile.MotherName),
            nameof(MemberProfile.MotherOccupation), nameof(MemberProfile.FamilyType), nameof(MemberProfile.FamilyValues),
            nameof(MemberProfile.HighestEducation), nameof(MemberProfile.EducationField), nameof(MemberProfile.Occupation),
            nameof(MemberProfile.Employer), nameof(MemberProfile.AnnualIncomeRange), nameof(MemberProfile.Religion),
            nameof(MemberProfile.Community), nameof(MemberProfile.Caste), nameof(MemberProfile.Diet),
            nameof(MemberProfile.Smoking), nameof(MemberProfile.Drinking), nameof(MemberProfile.AlternatePhone),
            nameof(MemberProfile.IncomeVisibility),
        })
        {
            builder.Property<string?>(name).HasMaxLength(100);
        }

        builder.Property(profile => profile.ContactEmail).HasMaxLength(256);
        builder.Property(profile => profile.AboutMe).HasMaxLength(2000);
        builder.Property(profile => profile.RejectionReason).HasMaxLength(500);

        builder.HasIndex(profile => new { profile.Status, profile.Gender, profile.DateOfBirth });
        builder.HasIndex(profile => profile.City);
        builder.HasIndex(profile => profile.Religion);
    }
}
