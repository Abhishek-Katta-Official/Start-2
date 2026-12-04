namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistCandidateResponse(
    string DisplayName,
    string Initials,
    int? Age,
    string? City,
    string? HighestEducation,
    string? Occupation);
