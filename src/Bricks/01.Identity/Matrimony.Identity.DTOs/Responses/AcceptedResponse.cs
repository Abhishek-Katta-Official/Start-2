namespace Matrimony.Identity.DTOs.Responses;

public sealed record AcceptedResponse(string Message, ChallengeResponse? Challenge);
