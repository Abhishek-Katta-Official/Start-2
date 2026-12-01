namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistEntryResponse(
    Guid Id,
    Guid CandidateUserId,
    string DisplayName,
    string Initials,
    int? Age,
    string? City,
    string? Religion,
    string? HighestEducation,
    string? Occupation,
    string? Note,
    DateTimeOffset AddedOn,
    bool IsAddedOnBehalf);
