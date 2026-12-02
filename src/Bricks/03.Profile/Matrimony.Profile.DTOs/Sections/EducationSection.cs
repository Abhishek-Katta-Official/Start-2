namespace Matrimony.Profile.DTOs.Sections;

public sealed record EducationSection(
    string? Level,
    string? Qualification,
    string? Specialization,
    string? Institution,
    string? University,
    string? Country,
    int? CompletionYear,
    bool IsCurrentlyStudying,
    bool IsPrimary,
    int DisplayOrder);
