namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerWorkloadResponse(Guid MatchmakerId, Guid BranchId, string DisplayName, int ActiveCount, int CapacityLimit, int ChangeRequestCount);
