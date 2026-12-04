namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchConfigurationRevisionResponse(int RevisionNumber, Guid ChangedByUserId, int OverrideCount, DateTimeOffset PublishedOn);
