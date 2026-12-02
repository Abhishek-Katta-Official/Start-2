using Matrimony.MemberOnboarding.Domain.Entities;

namespace Matrimony.MemberOnboarding.Domain.Rules;

public static class OnboardingProgress
{
    public static int Calculate(IReadOnlyList<OnboardingStep> steps) =>
        steps.Count(step => step.IsRequired) is var required and > 0
            ? (int)Math.Round(steps.Count(step => step.IsRequired && step.IsDone) * 100.0 / required)
            : 100;
}
