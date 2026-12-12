namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record MemberBlockResponse(Guid BlockedUserId, string BlockedDisplayName, string? ReasonCode, string? Reason, DateTimeOffset BlockedOn);
