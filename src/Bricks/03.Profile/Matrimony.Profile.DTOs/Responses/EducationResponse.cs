namespace Matrimony.Profile.DTOs.Responses;

public sealed record EducationResponse(
    Guid Id,
    string Level,
    string? Qualification,
    string? Specialization,
    string? Institution,
    string? University,
    string? Country,
    int? CompletionYear,
    bool IsCurrentlyStudying,
    bool IsPrimary,
    int DisplayOrder);
