namespace Matrimony.Branch.DTOs.Responses;

public sealed record BranchStaffResponse(Guid UserId, string DisplayName, string RoleCode, string RoleName);
