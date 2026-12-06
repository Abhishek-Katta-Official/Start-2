namespace Matrimony.Tenant.DTOs.Responses;

public sealed record TenantUserResponse(Guid Id, Guid UserId, string Status, string RoleAssignmentReference, DateTimeOffset? JoinedOn, DateTimeOffset? LastAccessOn);
