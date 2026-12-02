using Matrimony.DataLayer.Conventions;
using Matrimony.MemberOnboarding.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.MemberOnboarding.Infrastructure.Persistence.Configurations;

public sealed class OnboardingStepConfiguration : IEntityTypeConfiguration<OnboardingStep>
{
    public void Configure(EntityTypeBuilder<OnboardingStep> builder)
    {
        builder.ToTable("OnboardingSteps").HasIndex(step => new { step.CaseId, step.Code }).IsUnique();
        builder.Property(step => step.Code).HasMaxLength(40).IsRequired();
        builder.Property(step => step.Status).StoreAsRequiredString(20);
        builder.Property(step => step.OverrideReason).HasMaxLength(500);
    }
}
