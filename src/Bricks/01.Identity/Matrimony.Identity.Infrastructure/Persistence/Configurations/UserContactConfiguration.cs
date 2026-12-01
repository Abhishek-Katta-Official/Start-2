using Matrimony.DataLayer.Conventions;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class UserContactConfiguration : IEntityTypeConfiguration<UserContact>
{
    public void Configure(EntityTypeBuilder<UserContact> builder)
    {
        builder.ToTable("UserContacts");
        MapColumns(builder);
        builder.HasIndex(contact => new { contact.ContactType, contact.NormalizedValue }).IsUnique().HasFilter("[IsActive] = 1 AND [IsDeleted] = 0");
        builder.HasIndex(contact => contact.UserId);
        builder.HasData(AccessControlSeed.StaffContacts());
    }

    private static void MapColumns(EntityTypeBuilder<UserContact> builder)
    {
        builder.Property(contact => contact.ContactType).StoreAsRequiredString(16);
        builder.Property(contact => contact.CountryCode).HasMaxLength(5);
        builder.Property(contact => contact.ContactValue).HasMaxLength(255).IsRequired();
        builder.Property(contact => contact.NormalizedValue).HasMaxLength(255).IsRequired();
    }
}
