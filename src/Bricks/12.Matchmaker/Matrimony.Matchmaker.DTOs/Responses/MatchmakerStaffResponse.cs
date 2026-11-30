namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerStaffResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
