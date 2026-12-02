using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberRegistrationConfiguration : IEntityTypeConfiguration<MemberRegistration>
{
    public void Configure(EntityTypeBuilder<MemberRegistration> builder)
    {
        builder.ToTable("MemberRegistrations");
        builder.Property(registration => registration.RegistrationKind).StoreAsRequiredString(30);
        builder.Property(registration => registration.RegistrationChannel).StoreAsRequiredString(30);
        builder.Property(registration => registration.RegistrationStatus).StoreAsRequiredString(30);
        builder.Property(registration => registration.RegistrationReference).HasMaxLength(100);
        builder.MapRelations();
    }
}
