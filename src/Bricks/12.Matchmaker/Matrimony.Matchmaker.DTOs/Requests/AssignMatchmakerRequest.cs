namespace Matrimony.Matchmaker.DTOs.Requests;

public sealed record AssignMatchmakerRequest(Guid MatchmakerId, string? Reason);
