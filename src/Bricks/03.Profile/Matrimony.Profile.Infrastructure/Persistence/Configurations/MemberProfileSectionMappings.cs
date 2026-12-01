using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Sections;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public static class MemberProfileSectionMappings
{
    public static void MapSections(this EntityTypeBuilder<MemberProfile> builder)
    {
        builder.ComplexProperty(profile => profile.Basic, MapBasic);
        builder.ComplexProperty(profile => profile.Personal, section => section.UsePlainColumnNames());
        builder.ComplexProperty(profile => profile.Family, section => section.UsePlainColumnNames());
        builder.ComplexProperty(profile => profile.Career, section => section.UsePlainColumnNames());
        builder.ComplexProperty(profile => profile.Lifestyle, section => section.UsePlainColumnNames().Property(lifestyle => lifestyle.AboutMe).HasMaxLength(2000));
        builder.ComplexProperty(profile => profile.Contact, section => section.UsePlainColumnNames().Property(contact => contact.ContactEmail).HasMaxLength(256));
    }

    private static void MapBasic(ComplexPropertyBuilder<BasicDetails> section)
    {
        section.UsePlainColumnNames();
        section.Property(basic => basic.Gender).StoreAsString(16);
        section.Property(basic => basic.MaritalStatus).StoreAsString();
    }
}
