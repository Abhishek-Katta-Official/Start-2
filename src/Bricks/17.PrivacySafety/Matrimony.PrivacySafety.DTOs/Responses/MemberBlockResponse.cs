namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record MemberBlockResponse(Guid BlockedUserId, string? ReasonCode, string? Reason, DateTimeOffset BlockedOn);
