using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Shortlist.Infrastructure.Persistence.Configurations;

public sealed class ShortlistTagConfiguration : IEntityTypeConfiguration<ShortlistTag>
{
    public void Configure(EntityTypeBuilder<ShortlistTag> builder)
    {
        builder.ToTable("ShortlistTags");
        builder.Property(tag => tag.Name).HasMaxLength(ShortlistTagRules.NameMaxLength).IsRequired();
        builder.Property(tag => tag.Color).HasMaxLength(ShortlistTagRules.ColorMaxLength);
        builder.HasIndex(tag => new { tag.OwnerUserId, tag.Name }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}
