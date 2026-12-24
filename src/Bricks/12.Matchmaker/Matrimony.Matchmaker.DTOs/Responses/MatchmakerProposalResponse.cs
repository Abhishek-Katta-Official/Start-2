namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerProposalResponse(
    Guid Id,
    Guid CandidateUserId,
    Guid? ProfileId,
    string DisplayName,
    int? Age,
    string? City,
    string? HighestEducation,
    string? Occupation,
    bool IsAvailable,
    string Reason,
    string Status,
    DateTimeOffset PresentedOn,
    DateTimeOffset ExpiresOn,
    DateTimeOffset? AnsweredOn,
    string? AnswerReason,
    string? AnswerNote);
