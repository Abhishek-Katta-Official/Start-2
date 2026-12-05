namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistComparisonCandidateResponse(Guid ShortlistItemId, Guid CandidateUserId, string DisplayName, string Initials, bool IsAvailable);
