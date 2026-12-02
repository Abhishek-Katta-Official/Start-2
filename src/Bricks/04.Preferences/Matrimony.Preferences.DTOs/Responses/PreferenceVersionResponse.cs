namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceVersionResponse(int VersionNumber, string ChangeType, string? ChangeSummary, string Status, DateTimeOffset PublishedOn, Guid PublishedByUserId, int CriteriaCount, bool IsCurrent);
