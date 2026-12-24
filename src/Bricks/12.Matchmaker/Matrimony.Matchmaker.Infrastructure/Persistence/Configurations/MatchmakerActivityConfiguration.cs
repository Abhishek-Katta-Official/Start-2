using Matrimony.Matchmaker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Configurations;

public sealed class MatchmakerActivityConfiguration : IEntityTypeConfiguration<MatchmakerActivity>
{
    public void Configure(EntityTypeBuilder<MatchmakerActivity> builder)
    {
        builder.ToTable("MatchmakerActivities");
        builder.Property(activity => activity.Action).HasMaxLength(60).IsRequired();
        builder.Property(activity => activity.Detail).HasMaxLength(500);
        MapIndexes(builder);
    }

    private static void MapIndexes(EntityTypeBuilder<MatchmakerActivity> builder)
    {
        builder.HasIndex(activity => new { activity.MemberUserId, activity.OccurredOn });
        builder.HasIndex(activity => activity.TargetUserId);
        builder.HasIndex(activity => activity.MatchmakerId);
        builder.HasIndex(activity => new { activity.SourceEventId, activity.MemberUserId }).IsUnique().HasFilter("[SourceEventId] IS NOT NULL");
    }
}
