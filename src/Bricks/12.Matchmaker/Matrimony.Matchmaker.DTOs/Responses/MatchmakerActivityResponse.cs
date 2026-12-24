namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerActivityResponse(
    Guid Id,
    string Action,
    string Title,
    string? ActorName,
    Guid? TargetUserId,
    string? TargetName,
    DateTimeOffset OccurredOn);
