using Matrimony.DataLayer.Conventions;
using Matrimony.Matching.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matching.Infrastructure.Persistence.Configurations;

public sealed class MatchOverrideConfiguration : IEntityTypeConfiguration<MatchOverride>
{
    public void Configure(EntityTypeBuilder<MatchOverride> builder)
    {
        builder.ToTable("MatchOverrides");
        builder.Property(matchOverride => matchOverride.Kind).StoreAsRequiredString(16);
        builder.Property(matchOverride => matchOverride.Note).HasMaxLength(1000).IsRequired();
        builder.Ignore(matchOverride => matchOverride.IsInclusion);
        builder.HasIndex(matchOverride => new { matchOverride.MemberUserId, matchOverride.CandidateUserId });
    }
}
