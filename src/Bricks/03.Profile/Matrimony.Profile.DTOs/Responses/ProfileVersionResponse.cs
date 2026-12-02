namespace Matrimony.Profile.DTOs.Responses;

public sealed record ProfileVersionResponse(
    int VersionNumber,
    string ChangeType,
    string? ChangedSection,
    string? ChangeSummary,
    Guid ChangedByUserId,
    DateTimeOffset ChangedOn,
    bool IsPublished,
    bool IsCurrent);
