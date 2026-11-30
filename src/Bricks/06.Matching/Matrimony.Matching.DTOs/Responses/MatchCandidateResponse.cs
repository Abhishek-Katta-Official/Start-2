namespace Matrimony.Matching.DTOs.Responses;

public sealed record MatchCandidateResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
