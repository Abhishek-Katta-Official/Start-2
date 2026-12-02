using Matrimony.DataLayer.Conventions;
using Matrimony.MemberOnboarding.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.MemberOnboarding.Infrastructure.Persistence.Configurations;

public sealed class OnboardingCaseConfiguration : IEntityTypeConfiguration<OnboardingCase>
{
    public void Configure(EntityTypeBuilder<OnboardingCase> builder)
    {
        builder.ToTable("OnboardingCases").HasIndex(onboarding => onboarding.MemberUserId).IsUnique();
        builder.Property(onboarding => onboarding.Channel).StoreAsRequiredString(20);
        builder.Property(onboarding => onboarding.Status).StoreAsRequiredString(30);
        builder.Property(onboarding => onboarding.WorkflowVersion).HasMaxLength(20);
        builder.HasIndex(onboarding => new { onboarding.Status, onboarding.TenantId });
        builder.MapChildren();
    }
}
