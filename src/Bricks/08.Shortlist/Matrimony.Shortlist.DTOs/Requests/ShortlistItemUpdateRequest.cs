namespace Matrimony.Shortlist.DTOs.Requests;

public sealed record ShortlistItemUpdateRequest(string? Priority, string? ReviewStatus, int? DisplayOrder);
