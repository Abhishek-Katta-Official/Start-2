namespace Matrimony.Search.DTOs.Responses;

public sealed record SavedSearchResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
