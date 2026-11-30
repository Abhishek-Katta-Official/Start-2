namespace Matrimony.Profile.DTOs.Responses;

public sealed record ProfileCardResponse(
    Guid Id,
    Guid OwnerUserId,
    string DisplayName,
    string Initials,
    int? Age,
    string? Gender,
    int? HeightCm,
    string? City,
    string? State,
    string? Religion,
    string? Community,
    string? MotherTongue,
    string? HighestEducation,
    string? Occupation,
    string? MaritalStatus,
    string Status,
    int CompletionPercent,
    DateTimeOffset? SubmittedOn,
    int? MatchScore,
    IReadOnlyList<string> MatchedCriteria);
