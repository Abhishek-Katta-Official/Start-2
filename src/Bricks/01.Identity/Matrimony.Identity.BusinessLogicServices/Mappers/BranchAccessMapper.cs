using Matrimony.Identity.Domain.Values;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Identity.BusinessLogicServices.Mappers;

public static class BranchAccessMapper
{
    public static BranchStaffMember MapToStaffMember(this BranchAccess access, string displayName) =>
        new(access.UserId, displayName, access.RoleCode, access.RoleName, access.BranchId);
}
