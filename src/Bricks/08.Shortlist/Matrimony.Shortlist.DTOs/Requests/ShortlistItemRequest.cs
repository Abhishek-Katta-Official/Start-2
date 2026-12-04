namespace Matrimony.Shortlist.DTOs.Requests;

public sealed record ShortlistItemRequest(Guid CandidateUserId, string? Source, string? Priority, string? ReviewStatus, string? Note);
