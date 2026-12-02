using Matrimony.Profile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public static class ProfileEducationMappings
{
    public static void MapInstitutionColumns(this EntityTypeBuilder<ProfileEducation> builder)
    {
        builder.Property(education => education.Institution).HasMaxLength(200);
        builder.Property(education => education.University).HasMaxLength(200);
        builder.Property(education => education.Country).HasMaxLength(60);
    }
}
