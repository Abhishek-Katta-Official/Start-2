namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerRecordHistoryResponse(Guid Id, string Title, string? Detail, string? ActorName, DateTimeOffset OccurredOn);
