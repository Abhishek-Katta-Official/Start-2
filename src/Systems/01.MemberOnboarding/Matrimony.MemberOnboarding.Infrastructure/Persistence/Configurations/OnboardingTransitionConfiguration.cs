using Matrimony.DataLayer.Conventions;
using Matrimony.MemberOnboarding.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.MemberOnboarding.Infrastructure.Persistence.Configurations;

public sealed class OnboardingTransitionConfiguration : IEntityTypeConfiguration<OnboardingTransition>
{
    public void Configure(EntityTypeBuilder<OnboardingTransition> builder)
    {
        builder.ToTable("OnboardingTransitions");
        builder.Property(transition => transition.FromStatus).StoreAsRequiredString(30);
        builder.Property(transition => transition.ToStatus).StoreAsRequiredString(30);
        builder.Property(transition => transition.Reason).HasMaxLength(500);
    }
}
