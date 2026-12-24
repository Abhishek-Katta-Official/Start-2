namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerAssignmentResponse(
    Guid Id,
    Guid MatchmakerId,
    string DisplayName,
    string Languages,
    int YearsOfExperience,
    DateTimeOffset AssignedOn,
    DateTimeOffset? EndedOn,
    string? EndReason,
    DateTimeOffset? ChangeRequestedOn);
