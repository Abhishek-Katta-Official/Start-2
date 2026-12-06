namespace Matrimony.Tenant.DTOs.Responses;

public sealed record TenantProvisioningResponse(
    Guid Id,
    string JobType,
    string Status,
    string CurrentStep,
    IReadOnlyList<string> CompletedSteps,
    IReadOnlyList<string> RemainingSteps,
    int RetryCount,
    string? LastErrorCode,
    Guid? DefaultBranchId,
    Guid? OwnerInvitationId,
    DateTimeOffset StartedOn,
    DateTimeOffset? CompletedOn);
