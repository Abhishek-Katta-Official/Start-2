using Matrimony.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class OtpChallengeConfiguration : IEntityTypeConfiguration<OtpChallenge>
{
    public void Configure(EntityTypeBuilder<OtpChallenge> builder)
    {
        builder.ToTable("OtpChallenges");

        builder.Property(challenge => challenge.PhoneNumber).HasMaxLength(16).IsRequired();
        builder.Property(challenge => challenge.CodeHash).HasMaxLength(64).IsRequired();
        builder.HasIndex(challenge => challenge.PhoneNumber);
        builder.Ignore(challenge => challenge.RemainingAttempts);
    }
}
