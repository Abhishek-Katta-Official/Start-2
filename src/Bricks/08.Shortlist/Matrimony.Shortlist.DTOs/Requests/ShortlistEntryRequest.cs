namespace Matrimony.Shortlist.DTOs.Requests;

public sealed record ShortlistEntryRequest(Guid CandidateUserId, string? Note);
