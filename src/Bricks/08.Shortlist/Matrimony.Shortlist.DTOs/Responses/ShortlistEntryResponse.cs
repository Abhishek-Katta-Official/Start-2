namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistEntryResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
