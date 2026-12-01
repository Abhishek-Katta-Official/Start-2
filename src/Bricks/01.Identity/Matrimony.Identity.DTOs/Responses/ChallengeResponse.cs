namespace Matrimony.Identity.DTOs.Responses;

public sealed record ChallengeResponse(Guid ChallengeId, string Destination, DateTimeOffset ExpiresOn, string? DevelopmentCode);
