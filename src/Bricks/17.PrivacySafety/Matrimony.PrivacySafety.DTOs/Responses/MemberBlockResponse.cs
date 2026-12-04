namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record MemberBlockResponse(Guid BlockedUserId, string? Reason, DateTimeOffset BlockedOn);
