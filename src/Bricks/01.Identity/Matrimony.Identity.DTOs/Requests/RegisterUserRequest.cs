namespace Matrimony.Identity.DTOs.Requests;

public sealed record RegisterUserRequest(string? PhoneNumber, string? Email = null, string? DisplayName = null, string? RoleCode = null, Guid? TenantId = null, Guid? BranchId = null);
