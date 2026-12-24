namespace Matrimony.Matchmaker.DTOs.Requests;

public sealed record CreateMatchmakerRequest(Guid BranchId, Guid UserId, string? DisplayName, string? Languages, int YearsOfExperience, int CapacityLimit);
