using Matrimony.Shortlist.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Shortlist.Infrastructure.Persistence.Configurations;

public sealed class ShortlistActivityConfiguration : IEntityTypeConfiguration<ShortlistActivity>
{
    public void Configure(EntityTypeBuilder<ShortlistActivity> builder)
    {
        builder.ToTable("ShortlistActivities");
        builder.Property(activity => activity.Action).HasConversion<string>().HasMaxLength(40);
        builder.Property(activity => activity.Detail).HasMaxLength(ShortlistActivity.DetailMaxLength);
        builder.HasIndex(activity => new { activity.ShortlistId, activity.OccurredOn });
        builder.HasIndex(activity => new { activity.ShortlistEntryId, activity.OccurredOn });
    }
}
