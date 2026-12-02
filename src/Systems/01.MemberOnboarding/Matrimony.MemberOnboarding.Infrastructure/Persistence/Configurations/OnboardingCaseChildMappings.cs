using Matrimony.MemberOnboarding.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.MemberOnboarding.Infrastructure.Persistence.Configurations;

public static class OnboardingCaseChildMappings
{
    public static void MapChildren(this EntityTypeBuilder<OnboardingCase> builder)
    {
        builder.HasMany(onboarding => onboarding.Steps).WithOne().HasForeignKey(step => step.CaseId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(onboarding => onboarding.Issues).WithOne().HasForeignKey(issue => issue.CaseId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(onboarding => onboarding.Transitions).WithOne().HasForeignKey(transition => transition.CaseId).OnDelete(DeleteBehavior.Cascade);
        builder.Ignore(onboarding => onboarding.OverriddenSteps);
        builder.Metadata.GetNavigations().ToList().ForEach(navigation => navigation.SetPropertyAccessMode(PropertyAccessMode.Field));
    }
}
