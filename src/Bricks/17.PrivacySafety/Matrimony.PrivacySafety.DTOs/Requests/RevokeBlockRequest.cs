namespace Matrimony.PrivacySafety.DTOs.Requests;

public sealed record RevokeBlockRequest(Guid BlockerUserId, Guid BlockedUserId, string ReasonCode);
