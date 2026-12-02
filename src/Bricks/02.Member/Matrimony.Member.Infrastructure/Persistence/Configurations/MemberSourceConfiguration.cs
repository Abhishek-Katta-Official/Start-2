using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberSourceConfiguration : IEntityTypeConfiguration<MemberSource>
{
    public void Configure(EntityTypeBuilder<MemberSource> builder)
    {
        builder.ToTable("MemberSources");
        builder.Property(source => source.Code).HasMaxLength(50).IsRequired();
        builder.Property(source => source.Name).HasMaxLength(100).IsRequired();
        builder.Property(source => source.Description).HasMaxLength(300);
        builder.HasIndex(source => source.Code).IsUnique();
        builder.HasData(MemberReferenceSeed.Sources());
    }
}
