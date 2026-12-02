namespace Matrimony.MemberOnboarding.DTOs.Responses;

public sealed record OnboardingCaseSummaryResponse(Guid MemberUserId, string Channel, string Status, int ProgressPercent, string? NextStep, Guid? AssignedToUserId, Guid? BranchId, DateTimeOffset StartedOn, DateTimeOffset? LastEvaluatedOn);
