using Matrimony.DataLayer.Conventions;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Sections;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public static class MemberProfileSectionMappings
{
    public static void MapSections(this EntityTypeBuilder<MemberProfile> builder)
    {
        builder.ComplexProperty(profile => profile.Basic, MapBasic);
        builder.ComplexProperty(profile => profile.Personal, section => section.UsePlainColumnNames().Property(personal => personal.Headline).HasMaxLength(160));
        builder.ComplexProperty(profile => profile.Family, section => section.UsePlainColumnNames().Property(family => family.Description).HasMaxLength(2000));
        builder.ComplexProperty(profile => profile.Career, MapCareer);
        builder.ComplexProperty(profile => profile.Lifestyle, MapLifestyle);
        builder.MapOptionalSections();
    }

    private static void MapOptionalSections(this EntityTypeBuilder<MemberProfile> builder)
    {
        builder.ComplexProperty(profile => profile.Horoscope, MapHoroscope);
        builder.ComplexProperty(profile => profile.Contact, section => section.UsePlainColumnNames().Property(contact => contact.ContactEmail).HasMaxLength(256));
    }

    private static void MapBasic(ComplexPropertyBuilder<BasicDetails> section)
    {
        section.UsePlainColumnNames();
        section.Property(basic => basic.Gender).StoreAsString(16);
        section.Property(basic => basic.MaritalStatus).StoreAsString();
        section.Property(basic => basic.ChildrenLivingWith).StoreAsString(20);
        section.Property(basic => basic.DisplayName).HasMaxLength(150);
    }

    private static void MapCareer(ComplexPropertyBuilder<CareerDetails> section)
    {
        section.UsePlainColumnNames();
        section.Property(career => career.Employer).HasMaxLength(200);
        section.Property(career => career.IncomeDisclosure).StoreAsString(20);
        section.Property(career => career.IncomeCurrency).HasMaxLength(3);
        section.Property(career => career.IncomeMinimum).HasPrecision(14, 2);
        section.Property(career => career.IncomeMaximum).HasPrecision(14, 2);
    }

    private static void MapLifestyle(ComplexPropertyBuilder<LifestyleDetails> section)
    {
        section.UsePlainColumnNames();
        section.Property(lifestyle => lifestyle.AboutMe).HasMaxLength(3000);
        section.Property(lifestyle => lifestyle.Hobbies).HasMaxLength(1000);
        section.Property(lifestyle => lifestyle.Interests).HasMaxLength(1000);
    }

    private static void MapHoroscope(ComplexPropertyBuilder<HoroscopeDetails> section)
    {
        section.UsePlainColumnNames();
        section.Property(horoscope => horoscope.IsAvailable).HasColumnName("IsHoroscopeAvailable");
        section.Property(horoscope => horoscope.BirthTimeAccuracy).StoreAsString(20);
        section.Property(horoscope => horoscope.ManglikStatus).StoreAsString(20);
        section.Property(horoscope => horoscope.Notes).HasColumnName("HoroscopeNotes").HasMaxLength(1000);
    }
}
