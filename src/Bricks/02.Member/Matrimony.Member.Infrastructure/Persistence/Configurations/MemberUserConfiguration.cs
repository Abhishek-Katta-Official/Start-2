using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberUserConfiguration : IEntityTypeConfiguration<MemberUser>
{
    public void Configure(EntityTypeBuilder<MemberUser> builder)
    {
        builder.ToTable("MemberUsers");
        builder.Property(link => link.RelationshipType).StoreAsRequiredString(30);
        builder.Property(link => link.Status).StoreAsRequiredString(20);
        builder.Property(link => link.RevocationReason).HasMaxLength(300);
        builder.Property(link => link.LinkReason).HasMaxLength(300);
        builder.MapIndexes();
    }
}
