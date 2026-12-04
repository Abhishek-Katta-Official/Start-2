namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchIndexHealthResponse(int DocumentCount, int DiscoverableCount, DateTimeOffset? LastIndexedOn, DateTimeOffset? OldestIndexedOn, int ProjectionVersion);
