namespace Matrimony.Search.Domain.Values;

public sealed record CandidateIndexHealth(int DocumentCount, int DiscoverableCount, DateTimeOffset? LastIndexedOn, DateTimeOffset? OldestIndexedOn, int ProjectionVersion);
