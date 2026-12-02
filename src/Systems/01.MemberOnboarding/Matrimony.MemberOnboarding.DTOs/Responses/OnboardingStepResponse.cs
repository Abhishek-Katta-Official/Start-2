namespace Matrimony.MemberOnboarding.DTOs.Responses;

public sealed record OnboardingStepResponse(string Code, string Label, string Guidance, int Sequence, bool IsRequired, bool CanBeOverridden, string Status, DateTimeOffset? CompletedOn, string? OverrideReason);
