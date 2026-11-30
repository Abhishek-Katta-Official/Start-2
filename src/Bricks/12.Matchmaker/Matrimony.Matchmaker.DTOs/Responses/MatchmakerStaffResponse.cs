namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerStaffResponse(
    Guid Id,
    Guid TenantId,
    Guid BranchId,
    Guid UserId,
    string DisplayName,
    string Languages,
    int YearsOfExperience,
    string Status,
    DateTimeOffset CreatedOn);
