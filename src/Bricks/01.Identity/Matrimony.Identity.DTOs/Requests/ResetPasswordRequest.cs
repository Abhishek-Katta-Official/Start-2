namespace Matrimony.Identity.DTOs.Requests;

public sealed record ResetPasswordRequest(Guid ChallengeId, string Code, string NewPassword);
