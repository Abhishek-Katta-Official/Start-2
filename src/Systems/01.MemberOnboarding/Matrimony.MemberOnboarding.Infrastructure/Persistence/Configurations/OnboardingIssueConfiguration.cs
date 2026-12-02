using Matrimony.MemberOnboarding.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.MemberOnboarding.Infrastructure.Persistence.Configurations;

public sealed class OnboardingIssueConfiguration : IEntityTypeConfiguration<OnboardingIssue>
{
    public void Configure(EntityTypeBuilder<OnboardingIssue> builder)
    {
        builder.ToTable("OnboardingIssues");
        builder.Property(issue => issue.StepCode).HasMaxLength(40).IsRequired();
        builder.Property(issue => issue.Message).HasMaxLength(500).IsRequired();
    }
}
