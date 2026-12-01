namespace Matrimony.Matching.DTOs.Requests;

public sealed record MatchOverrideRequest(Guid MemberUserId, Guid CandidateUserId, string Kind, string? Note);
