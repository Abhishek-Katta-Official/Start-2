using Matrimony.DataLayer.Conventions;
using Matrimony.Matching.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matching.Infrastructure.Persistence.Configurations;

public sealed class MatchRecommendationConfiguration : IEntityTypeConfiguration<MatchRecommendation>
{
    public void Configure(EntityTypeBuilder<MatchRecommendation> builder)
    {
        builder.ToTable("MatchRecommendations");
        builder.Property(recommendation => recommendation.Source).StoreAsRequiredString(16);
        builder.Property(recommendation => recommendation.Status).StoreAsRequiredString(16);
        builder.Property(recommendation => recommendation.MatchmakerNote).HasMaxLength(1000);
        builder.HasIndex(recommendation => new { recommendation.MemberUserId, recommendation.RecommendedOn });
        builder.HasIndex(recommendation => new { recommendation.MemberUserId, recommendation.CandidateUserId });
    }
}
