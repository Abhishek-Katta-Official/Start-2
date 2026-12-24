namespace Matrimony.Branch.DTOs.Requests;

public sealed record CreateBranchRequest(Guid? TenantId, string? Code, string? Name, string? Kind, string? City, string? Address, string? PhoneNumber, string? Email, string? TimeZoneId);
