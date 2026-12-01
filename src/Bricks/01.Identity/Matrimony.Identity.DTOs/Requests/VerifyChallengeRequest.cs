namespace Matrimony.Identity.DTOs.Requests;

public sealed record VerifyChallengeRequest(Guid ChallengeId, string Code);
