namespace Matrimony.Matching.DTOs.Responses;

public sealed record MatchOverrideResponse(
    Guid Id,
    Guid MemberUserId,
    Guid CandidateUserId,
    string CandidateDisplayName,
    string Kind,
    string Note,
    Guid MatchmakerUserId,
    DateTimeOffset CreatedOn);
