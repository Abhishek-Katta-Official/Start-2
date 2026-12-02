namespace Matrimony.MemberOnboarding.DTOs.Requests;

public sealed record OverrideStepRequest(string StepCode, string? Reason);
