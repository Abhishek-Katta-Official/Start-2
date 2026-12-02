using Matrimony.Profile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public sealed class ProfileEducationConfiguration : IEntityTypeConfiguration<ProfileEducation>
{
    public void Configure(EntityTypeBuilder<ProfileEducation> builder)
    {
        builder.ToTable("ProfileEducations");
        builder.Property(education => education.Level).HasMaxLength(60).IsRequired();
        builder.Property(education => education.Qualification).HasMaxLength(150);
        builder.Property(education => education.Specialization).HasMaxLength(100);
        builder.MapInstitutionColumns();
    }
}
