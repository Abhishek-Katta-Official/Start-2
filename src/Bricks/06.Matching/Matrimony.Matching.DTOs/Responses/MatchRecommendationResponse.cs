namespace Matrimony.Matching.DTOs.Responses;

public sealed record MatchRecommendationResponse(
    Guid Id,
    Guid CandidateUserId,
    string DisplayName,
    string Initials,
    int? Age,
    string? City,
    string? Religion,
    string? MotherTongue,
    string? HighestEducation,
    string? Occupation,
    string? MaritalStatus,
    int Score,
    int MaxScore,
    string Source,
    string? MatchmakerNote,
    IReadOnlyList<string> MatchedCriteria,
    IReadOnlyList<string> MissedCriteria,
    DateOnly RecommendedOn,
    IReadOnlyList<string> VerifiedTypes);
