namespace Matrimony.Identity.DTOs.Responses;

public sealed record UserDetailsResponse(UserSummaryResponse Summary, string? StatusReason, DateTimeOffset? LockedUntil, int FailedLoginCount, bool HasPassword, IReadOnlyList<ContactResponse> Contacts, IReadOnlyList<RoleAssignmentResponse> Roles, IReadOnlyList<PermissionOverrideResponse> Overrides, IReadOnlyList<TenantAccessResponse> TenantAccess, IReadOnlyList<SessionInfoResponse> Sessions, IReadOnlyList<LoginAttemptResponse> LoginAttempts);
