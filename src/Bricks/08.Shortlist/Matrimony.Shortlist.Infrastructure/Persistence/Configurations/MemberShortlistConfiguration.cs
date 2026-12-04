using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Shortlist.Infrastructure.Persistence.Configurations;

public sealed class MemberShortlistConfiguration : IEntityTypeConfiguration<MemberShortlist>
{
    public void Configure(EntityTypeBuilder<MemberShortlist> builder)
    {
        builder.ToTable("MemberShortlists");
        builder.Property(shortlist => shortlist.Name).HasMaxLength(ShortlistListRules.NameMaxLength);
        builder.Property(shortlist => shortlist.Description).HasMaxLength(ShortlistListRules.DescriptionMaxLength);
        builder.Property(shortlist => shortlist.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(shortlist => new { shortlist.OwnerUserId, shortlist.Status });
        builder.HasIndex(shortlist => shortlist.OwnerUserId).IsUnique().HasFilter($"[IsDefault] = 1 AND [IsDeleted] = 0 AND [Status] = '{nameof(ShortlistStatus.Active)}'");
    }
}
