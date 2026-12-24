namespace Matrimony.SharedKernel.Branches;

public sealed record BranchStaffMember(Guid UserId, string DisplayName, string RoleCode, string RoleName, Guid BranchId);
