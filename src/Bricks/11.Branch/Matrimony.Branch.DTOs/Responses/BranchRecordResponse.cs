namespace Matrimony.Branch.DTOs.Responses;

public sealed record BranchRecordResponse(
    Guid Id,
    Guid TenantId,
    string Code,
    string Name,
    string Kind,
    string City,
    string Address,
    string PhoneNumber,
    string? Email,
    string TimeZoneId,
    string Status,
    DateTimeOffset? OpenedOn,
    DateTimeOffset? ClosedOn,
    int Revision);
