namespace Matrimony.Identity.DTOs.Responses;

public sealed record OtpChallengeResponse(Guid ChallengeId, string PhoneNumber, DateTimeOffset ExpiresOn, string? DevelopmentCode);
