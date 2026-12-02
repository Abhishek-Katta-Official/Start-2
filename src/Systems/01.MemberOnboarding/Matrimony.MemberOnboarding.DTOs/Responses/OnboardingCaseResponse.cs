namespace Matrimony.MemberOnboarding.DTOs.Responses;

public sealed record OnboardingCaseResponse(
    Guid Id,
    Guid MemberUserId,
    string Channel,
    string Status,
    string WorkflowVersion,
    int ProgressPercent,
    int CompletedRequiredSteps,
    int RequiredSteps,
    Guid? AssignedToUserId,
    Guid? TenantId,
    Guid? BranchId,
    DateTimeOffset StartedOn,
    DateTimeOffset? LastEvaluatedOn,
    DateTimeOffset? PublishedOn,
    IReadOnlyList<OnboardingStepResponse> Steps,
    IReadOnlyList<OnboardingIssueResponse> OpenIssues,
    IReadOnlyList<OnboardingTransitionResponse> Transitions);
