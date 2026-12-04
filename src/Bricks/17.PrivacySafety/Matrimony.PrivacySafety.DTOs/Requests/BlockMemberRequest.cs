namespace Matrimony.PrivacySafety.DTOs.Requests;

public sealed record BlockMemberRequest(Guid BlockedUserId, string? Reason);
