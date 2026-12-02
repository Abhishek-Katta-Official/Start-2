namespace Matrimony.MemberOnboarding.Domain.Values;

public sealed record StepEvaluation(string Code, bool IsComplete, string? Issue);
