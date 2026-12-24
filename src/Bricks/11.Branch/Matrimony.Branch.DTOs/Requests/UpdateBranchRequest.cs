namespace Matrimony.Branch.DTOs.Requests;

public sealed record UpdateBranchRequest(string? Name, string? Kind, string? City, string? Address, string? PhoneNumber, string? Email, string? TimeZoneId, int? ExpectedRevision);
