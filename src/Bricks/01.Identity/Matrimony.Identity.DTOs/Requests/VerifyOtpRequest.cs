namespace Matrimony.Identity.DTOs.Requests;

public sealed record VerifyOtpRequest(Guid ChallengeId, string Code);
