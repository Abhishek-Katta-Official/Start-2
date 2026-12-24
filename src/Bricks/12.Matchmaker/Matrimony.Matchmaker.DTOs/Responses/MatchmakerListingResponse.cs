namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerListingResponse(Guid Id, Guid BranchId, string DisplayName, string Languages, int YearsOfExperience, bool HasRoom);
