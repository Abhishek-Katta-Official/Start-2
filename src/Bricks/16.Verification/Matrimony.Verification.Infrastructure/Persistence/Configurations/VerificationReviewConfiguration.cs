using Matrimony.Verification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Verification.Infrastructure.Persistence.Configurations;

public sealed class VerificationReviewConfiguration : IEntityTypeConfiguration<VerificationReview>
{
    public void Configure(EntityTypeBuilder<VerificationReview> builder)
    {
        builder.ToTable("VerificationReviews");
        builder.HasOne<VerificationCase>().WithMany().HasForeignKey(review => review.VerificationCaseId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(review => review.Stage).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(review => review.Decision).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(review => review.ReasonCode).HasMaxLength(40);
        builder.Property(review => review.RestrictedNotes).HasMaxLength(1000);
    }
}
