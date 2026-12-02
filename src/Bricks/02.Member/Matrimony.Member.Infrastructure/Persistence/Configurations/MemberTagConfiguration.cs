using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Infrastructure.Persistence.Seeds;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberTagConfiguration : IEntityTypeConfiguration<MemberTag>
{
    public void Configure(EntityTypeBuilder<MemberTag> builder)
    {
        builder.ToTable("MemberTags").HasData(MemberReferenceSeed.Tags());
        builder.Property(tag => tag.Code).HasMaxLength(50).IsRequired();
        builder.Property(tag => tag.Name).HasMaxLength(100).IsRequired();
        builder.Property(tag => tag.Description).HasMaxLength(300);
        builder.Property(tag => tag.Category).StoreAsRequiredString(40);
        builder.HasIndex(tag => tag.Code).IsUnique().HasDatabaseName("IX_MemberTags_Code");
    }
}
