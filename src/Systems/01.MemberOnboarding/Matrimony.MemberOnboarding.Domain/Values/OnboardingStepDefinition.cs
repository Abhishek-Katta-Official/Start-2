namespace Matrimony.MemberOnboarding.Domain.Values;

public sealed record OnboardingStepDefinition(string Code, string Label, int Sequence, bool IsRequired, bool CanBeOverridden, string Guidance);
