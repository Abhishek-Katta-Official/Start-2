namespace Matrimony.Branch.DTOs.Responses;

public sealed record BureauBranchResponse(
    Guid Id,
    Guid TenantId,
    string Name,
    string City,
    string Address,
    string PhoneNumber,
    string Status,
    DateTimeOffset CreatedOn,
    string? Email,
    string Kind,
    string TimeZoneId,
    BranchOpeningResponse Opening);
