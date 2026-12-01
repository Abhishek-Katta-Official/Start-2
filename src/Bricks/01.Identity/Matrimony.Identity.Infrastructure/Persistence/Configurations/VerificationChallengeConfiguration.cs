using Matrimony.DataLayer.Conventions;
using Matrimony.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class VerificationChallengeConfiguration : IEntityTypeConfiguration<VerificationChallenge>
{
    public void Configure(EntityTypeBuilder<VerificationChallenge> builder)
    {
        builder.ToTable("VerificationChallenges");
        builder.Property(challenge => challenge.Purpose).StoreAsRequiredString(24);
        builder.Property(challenge => challenge.Destination).HasMaxLength(255).IsRequired();
        builder.Property(challenge => challenge.CodeHash).HasMaxLength(128).IsRequired();
        builder.HasIndex(challenge => new { challenge.UserId, challenge.Purpose });
    }
}
