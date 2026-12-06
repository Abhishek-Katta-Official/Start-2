namespace Matrimony.Tenant.DTOs.Responses;

public sealed record TenantInvitationResponse(
    Guid Id,
    Guid TenantId,
    string Email,
    string RoleCode,
    string Status,
    DateTimeOffset ExpiresOn,
    int SentCount,
    DateTimeOffset LastSentOn,
    Guid? InvitedByUserId,
    Guid? AcceptedByUserId,
    DateTimeOffset? AcceptedOn);
