namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerRecordResponse(
    Guid Id,
    Guid BranchId,
    Guid UserId,
    string DisplayName,
    string Languages,
    int YearsOfExperience,
    string Status,
    int ActiveCount,
    int CapacityLimit,
    int Revision,
    IReadOnlyList<string> AvailableActions);
